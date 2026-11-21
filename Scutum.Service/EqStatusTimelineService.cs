using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    /// <summary>
    /// 按优先级生成设备状态段：故障 &gt; 计划内停机 &gt; 调试 &gt; 采集点（3010/3020/3040 同一层）。
    /// 故障、计划内停机、调试在同一设备上时间重叠时，只保留开始时间最新的一条。
    /// </summary>
    public class EqStatusTimelineService : IEqStatusTimelineService
    {
        private static readonly int Standby = (int)EqStatus.Standby;
        private static readonly int Productive = (int)EqStatus.Productive;
        private static readonly int Unscheduled = (int)EqStatus.NonScheduledTime;
        private static readonly int Fault = (int)EqStatus.UnscheduledDowntime;
        private static readonly int Scheduled = (int)EqStatus.ScheduledDowntime;
        private static readonly int Engineering = (int)EqStatus.Engineering;

        private readonly ScutumContext _DbContext;

        public EqStatusTimelineService(ScutumContext context)
        {
            _DbContext = context;
        }

        public static T PickByHostThenId<T>(IReadOnlyList<T> rows, Func<T, int> id, Func<T, bool> isHost) where T : class
        {
            if (rows == null || rows.Count == 0)
                return null;
            var ordered = rows.OrderBy(id).ToList();
            foreach (var row in ordered)
            {
                if (isHost(row))
                    return row;
            }
            return ordered[0];
        }

        public void RebuildRange(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
                throw new BusinessException("结束日期不能早于开始日期。");

            var from = AsLocal(fromDate.ToDateTime(TimeOnly.MinValue));
            var to = AsLocal(toDate.AddDays(1).ToDateTime(TimeOnly.MinValue));
            var now = AsLocal(DateTime.Now);
            if (from >= now)
                throw new BusinessException("开始日期必须早于当前时间。");

            var updateCurrent = to >= now;
            if (to > now)
                to = now;

            RebuildCore(from, to, updateCurrent);
        }

        public void ApplyLiveTagValues(IReadOnlyList<(int EqId, string RawValue)> ordered)
        {
            if (ordered == null || ordered.Count == 0)
                return;

            var eqIds = ordered.Select(a => a.EqId).Distinct().ToList();
            var now = AsLocal(DateTime.Now);
            var overlays = LoadOverlays(eqIds, now, now.AddTicks(1));
            var eqs = _DbContext.Eq.Where(e => eqIds.Contains(e.EqId)).ToList()
                .ToDictionary(e => e.EqId);

            foreach (var item in ordered)
            {
                if (!eqs.TryGetValue(item.EqId, out var eq))
                    continue;
                if (overlays.TryGetValue(item.EqId, out var overlay) && overlay.Count > 0 && Covers(overlay, now))
                {
                    eq.EqStatus = ResolveOverlay(overlay, now);
                    continue;
                }

                if (TryParseTagStatus(item.RawValue, out var parsed) && IsCollectedStatus(parsed))
                    eq.EqStatus = parsed;
            }
        }

        private void RebuildCore(DateTime from, DateTime to, bool updateCurrent)
        {
            var previousTimeout = _DbContext.Database.GetCommandTimeout();
            _DbContext.Database.SetCommandTimeout(600);
            try
            {
                var eqs = _DbContext.Eq.AsNoTracking()
                    .Select(e => new EqRef { EqId = e.EqId, DigitalEntityId = e.DigitalEntityId })
                    .ToList();
                if (eqs.Count == 0)
                    return;

                var picks = LoadPicks();
                var tagByEq = LoadTagByEq(eqs);
                var tagIds = tagByEq.Values.Distinct().ToList();
                var samplesByTag = LoadSamples(tagIds, from, to);

                var eqIdSet = eqs.Select(e => e.EqId).ToHashSet();
                var faults = LoadFaults(eqIdSet, from, to);
                var scheduled = LoadScheduled(picks.CenterEq, eqIdSet, from, to);
                var engineering = LoadEngineering(picks.UnitEq, eqIdSet, from, to);

                var piecesByEq = new Dictionary<int, List<Piece>>();
                foreach (var eq in eqs)
                {
                    tagByEq.TryGetValue(eq.EqId, out var tagId);
                    samplesByTag.TryGetValue(tagId, out var samples);
                    piecesByEq[eq.EqId] = BuildPieces(
                        from,
                        to,
                        faults.TryGetValue(eq.EqId, out var faultRows) ? faultRows : null,
                        scheduled.TryGetValue(eq.EqId, out var schedRows) ? schedRows : null,
                        engineering.TryGetValue(eq.EqId, out var engRows) ? engRows : null,
                        samples);
                }

                var ownTx = _DbContext.Database.CurrentTransaction == null;
                using var tx = ownTx ? _DbContext.Database.BeginTransaction() : null;
                try
                {
                    // 只在写入时互斥，避免读原始点期间占住锁，把定时任务和采集写入拖超时。
                    _DbContext.Database.ExecuteSqlRaw("SELECT pg_advisory_xact_lock(740021::bigint)");

                    var old = _DbContext.EqStatusConcat.AsNoTracking()
                        .Where(s => s.PeriodBeginDt < to && s.PeriodEndDt > from)
                        .Select(s => new { s.EqId, s.EqStatus, s.PeriodBeginDt, s.PeriodEndDt })
                        .ToList();

                    var prefix = new Dictionary<int, Piece>();
                    var suffix = new Dictionary<int, Piece>();
                    foreach (var seg in old)
                    {
                        if (seg.PeriodBeginDt < from && seg.PeriodEndDt > from)
                        {
                            if (!prefix.TryGetValue(seg.EqId, out var exist) || seg.PeriodBeginDt > exist.Begin)
                                prefix[seg.EqId] = new Piece(seg.EqStatus, seg.PeriodBeginDt, from);
                        }
                        if (!updateCurrent && seg.PeriodBeginDt < to && seg.PeriodEndDt > to)
                        {
                            if (!suffix.TryGetValue(seg.EqId, out var exist) || seg.PeriodBeginDt > exist.Begin)
                                suffix[seg.EqId] = new Piece(seg.EqStatus, to, seg.PeriodEndDt);
                        }
                    }

                    _DbContext.EqStatusConcat.Where(s => s.PeriodBeginDt < to && s.PeriodEndDt > from).ExecuteDelete();
                    if (updateCurrent)
                        _DbContext.EqStatusConcat.Where(s => s.PeriodBeginDt >= to).ExecuteDelete();

                    var rows = new List<EqStatusConcat>();
                    var currentStatus = new Dictionary<int, int>();
                    foreach (var eq in eqs)
                    {
                        var pieces = piecesByEq[eq.EqId];
                        if (prefix.TryGetValue(eq.EqId, out var pre))
                            MergeEdge(pieces, pre, isPrefix: true, from);
                        if (suffix.TryGetValue(eq.EqId, out var suf))
                            MergeEdge(pieces, suf, isPrefix: false, to);

                        foreach (var piece in pieces)
                            Emit(eq.EqId, piece, rows);

                        if (updateCurrent)
                        {
                            var hit = pieces.LastOrDefault(p => p.Begin <= to && p.End >= to);
                            currentStatus[eq.EqId] = hit?.Status ?? 0;
                        }
                    }

                    if (rows.Count > 0)
                        _DbContext.EqStatusConcat.AddRange(rows);

                    if (updateCurrent)
                    {
                        foreach (var eq in eqs)
                        {
                            var status = currentStatus.TryGetValue(eq.EqId, out var value) ? value : 0;
                            _DbContext.Eq.Where(e => e.EqId == eq.EqId)
                                .ExecuteUpdate(s => s.SetProperty(e => e.EqStatus, status));
                        }
                    }

                    _DbContext.SaveChanges();
                    if (ownTx)
                        tx!.Commit();
                }
                catch
                {
                    if (ownTx)
                        tx!.Rollback();
                    throw;
                }
            }
            finally
            {
                _DbContext.Database.SetCommandTimeout(previousTimeout);
            }
        }

        private static List<Piece> BuildPieces(
            DateTime from,
            DateTime to,
            List<Interval> faults,
            List<Interval> scheduled,
            List<Interval> engineering,
            List<TagPoint> samples)
        {
            var tagPieces = BuildTagPieces(from, to, samples);
            var times = new SortedSet<DateTime> { from, to };
            AddBounds(times, from, to, faults);
            AddBounds(times, from, to, scheduled);
            AddBounds(times, from, to, engineering);
            AddBounds(times, from, to, tagPieces);

            var points = times.ToList();
            var pieces = new List<Piece>();
            int? current = null;
            var segStart = from;
            for (var i = 0; i < points.Count - 1; i++)
            {
                var t = points[i];
                var status = Resolve(t, faults, scheduled, engineering, tagPieces);
                if (current == status)
                    continue;
                if (current.HasValue && t > segStart)
                    pieces.Add(new Piece(current.Value, segStart, t));
                current = status;
                segStart = t;
            }
            if (current.HasValue && to > segStart)
                pieces.Add(new Piece(current.Value, segStart, to));
            return pieces;
        }

        private static int? Resolve(DateTime t, List<Interval> faults, List<Interval> scheduled, List<Interval> engineering, List<Piece> tags)
        {
            if (Covers(faults, t))
                return Fault;
            if (Covers(scheduled, t))
                return Scheduled;
            if (Covers(engineering, t))
                return Engineering;
            var tag = tags?.LastOrDefault(p => p.Begin <= t && p.End > t);
            return tag?.Status;
        }

        private static List<Piece> BuildTagPieces(DateTime from, DateTime to, List<TagPoint> samples)
        {
            var pieces = new List<Piece>();
            if (samples == null || samples.Count == 0 || to <= from)
                return pieces;

            int? status = null;
            var start = from;
            var started = false;
            foreach (var sample in samples)
            {
                if (!sample.Recognized)
                    continue;
                var at = sample.At < from ? from : sample.At;
                if (at >= to)
                    break;
                if (!started || at <= start)
                {
                    status = sample.Status;
                    start = at;
                    started = true;
                    continue;
                }
                if (sample.Status == status)
                    continue;
                pieces.Add(new Piece(status.Value, start, at));
                status = sample.Status;
                start = at;
            }
            if (started && to > start)
                pieces.Add(new Piece(status.Value, start, to));
            return pieces;
        }

        private Dictionary<int, List<Interval>> LoadFaults(HashSet<int> eqIds, DateTime from, DateTime to)
        {
            var now = AsLocal(DateTime.Now);
            var rangeFrom = from;
            var rangeTo = to;
            var rows = (
                from order in _DbContext.EqRepairOrder.AsNoTracking()
                join req in _DbContext.EqRepairReq.AsNoTracking() on order.EqRepairReqId equals req.EqRepairReqId
                where order.StartedAt != null
                      && order.StartedAt < rangeTo
                      && (order.CompletedAt == null || order.CompletedAt > rangeFrom)
                      && eqIds.Contains(req.EqId)
                select new { req.EqId, Start = order.StartedAt.Value, order.CompletedAt }
            ).ToList();

            var map = new Dictionary<int, List<Interval>>();
            foreach (var row in rows)
            {
                var end = row.CompletedAt.HasValue ? AsLocal(row.CompletedAt.Value) : now;
                var start = AsLocal(row.Start);
                if (end <= start)
                    continue;
                AddInterval(map, row.EqId, start, end);
            }
            KeepLatestByStart(map);
            return map;
        }

        private Dictionary<int, List<Interval>> LoadScheduled(Dictionary<int, int> centerEq, HashSet<int> eqIds, DateTime from, DateTime to)
        {
            var now = AsLocal(DateTime.Now);
            var rows = _DbContext.WorkCenterDowntimeRcd.AsNoTracking()
                .Where(d => d.IsScheduled && d.BeginAt < to && (d.EndAt == null || d.EndAt > from))
                .Select(d => new { d.WorkCenterId, d.BeginAt, d.EndAt })
                .ToList();

            var map = new Dictionary<int, List<Interval>>();
            foreach (var row in rows)
            {
                if (!centerEq.TryGetValue(row.WorkCenterId, out var eqId) || !eqIds.Contains(eqId))
                    continue;
                var end = row.EndAt.HasValue ? AsLocal(row.EndAt.Value) : now;
                var start = AsLocal(row.BeginAt);
                if (end <= start)
                    continue;
                AddInterval(map, eqId, start, end);
            }
            KeepLatestByStart(map);
            return map;
        }

        private Dictionary<int, List<Interval>> LoadEngineering(Dictionary<int, int> unitEq, HashSet<int> eqIds, DateTime from, DateTime to)
        {
            var now = AsLocal(DateTime.Now);
            var setup = (int)ToolingSetupType.Setup;
            var rows = _DbContext.ToolingSetupRecord.AsNoTracking()
                .Where(a => a.ToolingSetupType == setup && a.BeginAt < to && (a.EndAt == null || a.EndAt > from))
                .Select(a => new { a.WorkUnitId, a.BeginAt, a.EndAt })
                .ToList();

            var map = new Dictionary<int, List<Interval>>();
            foreach (var row in rows)
            {
                if (!unitEq.TryGetValue(row.WorkUnitId, out var eqId) || !eqIds.Contains(eqId))
                    continue;
                var end = row.EndAt.HasValue ? AsLocal(row.EndAt.Value) : now;
                var start = AsLocal(row.BeginAt);
                if (end <= start)
                    continue;
                AddInterval(map, eqId, start, end);
            }
            KeepLatestByStart(map);
            return map;
        }

        private Dictionary<int, List<Interval>> LoadOverlays(List<int> eqIds, DateTime from, DateTime to)
        {
            var picks = LoadPicks();
            var set = eqIds.ToHashSet();
            var map = new Dictionary<int, List<Interval>>();
            Merge(map, LoadFaults(set, from, to), Fault);
            Merge(map, LoadScheduled(picks.CenterEq, set, from, to), Scheduled);
            Merge(map, LoadEngineering(picks.UnitEq, set, from, to), Engineering);
            return map;
        }

        private (Dictionary<int, int> UnitEq, Dictionary<int, int> CenterEq) LoadPicks()
        {
            var rows = (
                from asgmt in _DbContext.EqUnitAsgmt.AsNoTracking()
                join unit in _DbContext.WorkUnit.AsNoTracking() on asgmt.WorkUnitId equals unit.WorkUnitId
                select new AsgmtRow
                {
                    Id = asgmt.Id,
                    EqId = asgmt.EqId,
                    WorkUnitId = asgmt.WorkUnitId,
                    WorkCenterId = unit.WorkCenterId,
                    IsHost = asgmt.IsHost
                }).ToList();

            var unitEq = rows.GroupBy(a => a.WorkUnitId)
                .Select(g => PickByHostThenId(g.ToList(), a => a.Id, a => a.IsHost))
                .Where(a => a != null)
                .ToDictionary(a => a.WorkUnitId, a => a.EqId);
            var centerEq = rows.GroupBy(a => a.WorkCenterId)
                .Select(g => PickByHostThenId(g.ToList(), a => a.Id, a => a.IsHost))
                .Where(a => a != null)
                .ToDictionary(a => a.WorkCenterId, a => a.EqId);
            return (unitEq, centerEq);
        }

        private Dictionary<int, int> LoadTagByEq(List<EqRef> eqs)
        {
            var entityIds = eqs.Select(e => e.DigitalEntityId).Distinct().ToList();
            var items = _DbContext.DigitalEntityParamItem.AsNoTracking()
                .Include(a => a.Param)
                .Where(a => entityIds.Contains(a.DigitalEntityId) && a.Param.ParamCode == "EquipmentStatus")
                .ToList();
            var tagByEntity = items
                .GroupBy(a => a.DigitalEntityId)
                .ToDictionary(g => g.Key, g => g.OrderBy(a => a.DigitalEntityParamItemId).First().TagId);

            var map = new Dictionary<int, int>();
            foreach (var eq in eqs)
            {
                if (tagByEntity.TryGetValue(eq.DigitalEntityId, out var tagId))
                    map[eq.EqId] = tagId;
            }
            return map;
        }

        private Dictionary<int, List<TagPoint>> LoadSamples(List<int> tagIds, DateTime from, DateTime to)
        {
            var map = tagIds.ToDictionary(id => id, _ => new List<TagPoint>());
            if (tagIds.Count == 0)
                return map;

            var fromUtc = ToUtcInstant(from);
            var toUtc = ToUtcInstant(to);
            // 连续相同的采集值对状态段没有影响，只取变化点，避免整段原始点拉回内存把请求拖过网关超时。
            var inWindow = _DbContext.Database.SqlQueryRaw<EqStatusTagSample>(
                """
                SELECT s.tagid AS "TagId", s."timestamp" AS "Ts", s.tagvalue AS "TagValue"
                FROM (
                    SELECT tagid, "timestamp", tagvalue,
                           lag(tagvalue) OVER (PARTITION BY tagid ORDER BY "timestamp") AS prev
                    FROM ts_tag_orig
                    WHERE tagid = ANY({0})
                      AND "timestamp" >= {1}
                      AND "timestamp" < {2}
                ) s
                WHERE s.prev IS DISTINCT FROM s.tagvalue
                """,
                tagIds.ToArray(),
                fromUtc,
                toUtc).ToList();
            foreach (var row in inWindow)
            {
                if (!map.TryGetValue(row.TagId, out var list))
                    continue;
                list.Add(ToPoint(row.Ts, row.TagValue));
            }

            var prior = _DbContext.Database.SqlQueryRaw<EqStatusTagSample>(
                """
                SELECT t.tagid AS "TagId", t."timestamp" AS "Ts", t.tagvalue AS "TagValue"
                FROM unnest({0}) AS id
                JOIN LATERAL (
                    SELECT tagid, "timestamp", tagvalue
                    FROM ts_tag_orig
                    WHERE tagid = id AND "timestamp" < {1}
                    ORDER BY "timestamp" DESC
                    LIMIT 80
                ) t ON TRUE
                """,
                tagIds.ToArray(),
                fromUtc).ToList();
            foreach (var group in prior.GroupBy(a => a.TagId))
            {
                if (!map.TryGetValue(group.Key, out var list))
                    continue;
                var hold = group
                    .Select(a => ToPoint(a.Ts, a.TagValue))
                    .OrderByDescending(a => a.At)
                    .FirstOrDefault(a => a.Recognized);
                if (hold != null)
                    list.Add(new TagPoint(from.AddTicks(-1), hold.Status, true));
            }

            foreach (var list in map.Values)
                list.Sort((a, b) => a.At.CompareTo(b.At));
            return map;
        }

        private static void Merge(Dictionary<int, List<Interval>> target, Dictionary<int, List<Interval>> source, int status)
        {
            foreach (var pair in source)
            {
                if (!target.TryGetValue(pair.Key, out var list))
                {
                    list = new List<Interval>();
                    target[pair.Key] = list;
                }
                foreach (var interval in pair.Value)
                    list.Add(new Interval(interval.Start, interval.End, status));
            }
        }

        private static int ResolveOverlay(List<Interval> intervals, DateTime at)
        {
            var hit = intervals.Where(a => a.Start <= at && a.End > at).ToList();
            if (hit.Any(a => a.Status == Fault))
                return Fault;
            if (hit.Any(a => a.Status == Scheduled))
                return Scheduled;
            return Engineering;
        }

        private static bool Covers(List<Interval> intervals, DateTime t)
        {
            if (intervals == null)
                return false;
            foreach (var interval in intervals)
            {
                if (interval.Start <= t && interval.End > t)
                    return true;
            }
            return false;
        }

        /// <summary>
        /// 同一设备上，时间重叠的记录只留开始时间最新的一条，并使用该条自己的起止时间。
        /// 彼此不重叠的记录都保留。
        /// </summary>
        private static void KeepLatestByStart(Dictionary<int, List<Interval>> map)
        {
            foreach (var pair in map.ToList())
                map[pair.Key] = KeepLatestByStart(pair.Value);
        }

        private static List<Interval> KeepLatestByStart(List<Interval> intervals)
        {
            if (intervals == null || intervals.Count <= 1)
                return intervals ?? new List<Interval>();

            var ordered = intervals.OrderBy(a => a.Start).ThenBy(a => a.End).ToList();
            var result = new List<Interval>();
            var cluster = new List<Interval>();
            var clusterEnd = DateTime.MinValue;

            void Flush()
            {
                if (cluster.Count == 0)
                    return;
                var latest = cluster
                    .OrderByDescending(a => a.Start)
                    .ThenByDescending(a => a.End)
                    .First();
                result.Add(latest);
                cluster.Clear();
            }

            foreach (var interval in ordered)
            {
                if (cluster.Count == 0)
                {
                    cluster.Add(interval);
                    clusterEnd = interval.End;
                    continue;
                }

                if (interval.Start < clusterEnd)
                {
                    cluster.Add(interval);
                    if (interval.End > clusterEnd)
                        clusterEnd = interval.End;
                }
                else
                {
                    Flush();
                    cluster.Add(interval);
                    clusterEnd = interval.End;
                }
            }

            Flush();
            return result;
        }

        private static void AddInterval(Dictionary<int, List<Interval>> map, int eqId, DateTime start, DateTime end)
        {
            if (!map.TryGetValue(eqId, out var list))
            {
                list = new List<Interval>();
                map[eqId] = list;
            }
            list.Add(new Interval(start, end, 0));
        }

        private static void AddBounds(SortedSet<DateTime> times, DateTime from, DateTime to, List<Interval> intervals)
        {
            if (intervals == null)
                return;
            foreach (var interval in intervals)
            {
                if (interval.Start > from && interval.Start < to)
                    times.Add(interval.Start);
                if (interval.End > from && interval.End < to)
                    times.Add(interval.End);
            }
        }

        private static void AddBounds(SortedSet<DateTime> times, DateTime from, DateTime to, List<Piece> pieces)
        {
            if (pieces == null)
                return;
            foreach (var piece in pieces)
            {
                if (piece.Begin > from && piece.Begin < to)
                    times.Add(piece.Begin);
                if (piece.End > from && piece.End < to)
                    times.Add(piece.End);
            }
        }

        private static void MergeEdge(List<Piece> pieces, Piece edge, bool isPrefix, DateTime boundary)
        {
            if (isPrefix)
            {
                if (pieces.Count > 0 && pieces[0].Status == edge.Status && pieces[0].Begin == boundary)
                    pieces[0].Begin = edge.Begin;
                else
                    pieces.Insert(0, edge);
                return;
            }

            if (pieces.Count > 0 && pieces[^1].Status == edge.Status && pieces[^1].End == boundary)
                pieces[^1].End = edge.End;
            else
                pieces.Add(edge);
        }

        private static void Emit(int eqId, Piece piece, List<EqStatusConcat> rows)
        {
            var cursor = piece.Begin;
            while (cursor < piece.End)
            {
                var nextMidnight = AsLocal(cursor.Date.AddDays(1));
                var pieceEnd = piece.End <= nextMidnight ? piece.End : nextMidnight;
                if (pieceEnd > cursor)
                {
                    rows.Add(new EqStatusConcat
                    {
                        Id = 0,
                        EqId = eqId,
                        StatsDate = DateOnly.FromDateTime(cursor),
                        EqStatus = piece.Status,
                        PeriodBeginDt = cursor,
                        PeriodEndDt = pieceEnd
                    });
                }
                cursor = pieceEnd;
            }
        }

        private static TagPoint ToPoint(DateTime timestamp, string raw)
        {
            var at = ToTagLocal(timestamp);
            var recognized = TryParseTagStatus(raw, out var status) && IsCollectedStatus(status);
            return new TagPoint(at, recognized ? status : 0, recognized);
        }

        private static bool TryParseTagStatus(string raw, out int status)
        {
            status = 0;
            if (string.IsNullOrWhiteSpace(raw))
                return false;
            var text = raw.Trim();
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value)
                || decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
            {
                status = (int)value;
                return true;
            }
            return false;
        }

        private static bool IsCollectedStatus(int status) =>
            status == Standby || status == Productive || status == Unscheduled;

        private static DateTime ToTagLocal(DateTime ts)
        {
            return ts.Kind switch
            {
                DateTimeKind.Utc => ts.ToLocalTime(),
                DateTimeKind.Local => ts,
                _ => DateTime.SpecifyKind(ts, DateTimeKind.Local)
            };
        }

        private static DateTime AsLocal(DateTime dt)
        {
            return dt.Kind switch
            {
                DateTimeKind.Local => dt,
                DateTimeKind.Utc => dt.ToLocalTime(),
                _ => DateTime.SpecifyKind(dt, DateTimeKind.Local)
            };
        }

        private static DateTime ToUtcInstant(DateTime dt)
        {
            var local = AsLocal(dt);
            return DateTime.SpecifyKind(local.ToUniversalTime(), DateTimeKind.Utc);
        }

        private sealed class AsgmtRow
        {
            public int Id { get; set; }
            public int EqId { get; set; }
            public int WorkUnitId { get; set; }
            public int WorkCenterId { get; set; }
            public bool IsHost { get; set; }
        }

        private sealed class Interval
        {
            public Interval(DateTime start, DateTime end, int status)
            {
                Start = start;
                End = end;
                Status = status;
            }

            public DateTime Start { get; }
            public DateTime End { get; }
            public int Status { get; }
        }

        private sealed class EqRef
        {
            public int EqId { get; set; }
            public int DigitalEntityId { get; set; }
        }

        private sealed class Piece
        {
            public Piece(int status, DateTime begin, DateTime end)
            {
                Status = status;
                Begin = begin;
                End = end;
            }

            public int Status { get; set; }
            public DateTime Begin { get; set; }
            public DateTime End { get; set; }
        }

        private sealed class TagPoint
        {
            public TagPoint(DateTime at, int status, bool recognized)
            {
                At = at;
                Status = status;
                Recognized = recognized;
            }

            public DateTime At { get; }
            public int Status { get; }
            public bool Recognized { get; }
        }
    }

    /// <summary>
    /// SqlQueryRaw 的结果类型。上下文启用了 LazyLoadingProxies，EF 会为它生成代理，因此必须 public、非 sealed，属性为 virtual。
    /// </summary>
    public class EqStatusTagSample
    {
        public virtual int TagId { get; set; }
        public virtual DateTime Ts { get; set; }
        public virtual string TagValue { get; set; }
    }
}
