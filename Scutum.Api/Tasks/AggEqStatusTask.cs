using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.Data.Models;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 设备状态聚合任务：将 ts_tag_orig(EquipmentStatus) 增量拼成按自然日截断的 EqStatusConcat。
    /// PeriodBeginDt/PeriodEndDt 按本地墙钟存储。
    /// 水位比较必须全程使用同一时钟（本地对本地）；禁止把 Legacy 读出的 Local Tag 与 ToUniversalTime() 的 UTC 墙钟直接比（.NET 忽略 Kind，会误回放约 8 小时）。
    /// </summary>
    [DisallowConcurrentExecution]
    public class AggEqStatusTask : IJob
    {
        private readonly ILogger<AggEqStatusTask> _Logger;
        private readonly ScutumContext _DbContext;

        public AggEqStatusTask(ILogger<AggEqStatusTask> logger, ScutumContext context)
        {
            _Logger = logger;
            _DbContext = context;
        }

        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                AggregateEqStatusDaily();
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError(
                    "AggEqStatusTask Fail Message (" + ex.Message + ") , InnerMessage (" +
                    (ex.InnerException == null ? "" : ex.InnerException.Message) + ")");
                return Task.CompletedTask;
            }
        }

        private void AggregateEqStatusDaily()
        {
            var nowLocal = AsLocal(DateTime.Now);

            var eqs = _DbContext.Eq.AsNoTracking()
                .Where(a => a.IsEnable)
                .Select(a => new { a.EqId, a.DigitalEntityId })
                .ToList();
            if (eqs.Count == 0)
                return;

            var digitalIds = eqs.Select(a => a.DigitalEntityId).Distinct().ToList();
            var eqStatusTags = _DbContext.DigitalEntityParamItem
                .Include(a => a.Param)
                .Where(a => digitalIds.Contains(a.DigitalEntityId) && a.Param.ParamCode == "EquipmentStatus")
                .ToList();
            if (eqStatusTags.Count == 0)
                return;

            var eqIds = eqs.Select(a => a.EqId).ToList();
            var lastByEq = _DbContext.EqStatusConcat
                .Where(a => eqIds.Contains(a.EqId))
                .GroupBy(a => a.EqId)
                .Select(g => g.OrderByDescending(x => x.Id).FirstOrDefault())
                .ToList()
                .Where(a => a != null)
                .ToDictionary(a => a.EqId);

            // SQL 侧用 UTC 瞬间过滤；写入前再统一转成本地墙钟，避免 Kind 混比
            var minWatermarkUtc = ToUtcInstant(nowLocal.AddDays(-1));
            foreach (var last in lastByEq.Values)
            {
                NormalizeSegmentInPlace(last);
                var w = ToUtcInstant(AsLocal(last.PeriodEndDt)).AddSeconds(-1);
                if (w < minWatermarkUtc)
                    minWatermarkUtc = w;
            }

            var endUtc = ToUtcInstant(nowLocal);
            var tagIds = eqStatusTags.Select(a => a.TagId).Distinct().ToList();
            var dataResults = _DbContext.ts_tag_orig.AsNoTracking()
                .Where(a => a.timestamp > minWatermarkUtc
                            && a.timestamp <= endUtc
                            && tagIds.Contains(a.tagid))
                .OrderBy(a => a.timestamp)
                .Select(a => new { a.timestamp, a.tagid, a.tagvalue })
                .ToList();

            var tagsByTagId = dataResults
                .GroupBy(a => a.tagid)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => (AtLocal: ToTagLocal(x.timestamp), Status: ToStatus(x.tagvalue)))
                          .Where(x => x.Status.HasValue)
                          .Select(x => (x.AtLocal, Status: x.Status!.Value))
                          .OrderBy(x => x.AtLocal)
                          .ToList());

            foreach (var eq in eqs)
            {
                var eqStatusTag = eqStatusTags.FirstOrDefault(a => a.DigitalEntityId == eq.DigitalEntityId);
                if (eqStatusTag == null)
                    continue;

                tagsByTagId.TryGetValue(eqStatusTag.TagId, out var tags);
                tags ??= new List<(DateTime AtLocal, int Status)>();

                lastByEq.TryGetValue(eq.EqId, out var last);
                if (last != null)
                {
                    last = _DbContext.EqStatusConcat.FirstOrDefault(a => a.Id == last.Id) ?? last;
                    NormalizeSegmentInPlace(last);
                    if (_DbContext.Entry(last).State == EntityState.Detached)
                        _DbContext.EqStatusConcat.Attach(last);
                }

                // 按设备本地水位裁剪，避免共享拉取窗口里的历史点进入 ApplyTags
                if (last != null)
                {
                    var wm = AsLocal(last.PeriodEndDt);
                    tags = tags.Where(t => t.AtLocal > wm).ToList();
                }

                last = ApplyTags(eq.EqId, last, tags, nowLocal);
                last = ExtendTo(eq.EqId, last, nowLocal);
            }
        }

        /// <summary>
        /// 按 Tag 本地时间推进状态段；同状态只延长到 Tag 时刻。
        /// </summary>
        private EqStatusConcat ApplyTags(
            int eqId,
            EqStatusConcat last,
            List<(DateTime AtLocal, int Status)> tags,
            DateTime nowLocal)
        {
            if (last == null)
            {
                if (tags.Count == 0)
                    return null;

                var first = tags[0];
                last = InsertSegment(eqId, DateOnly.FromDateTime(first.AtLocal), first.Status, first.AtLocal, first.AtLocal);
                tags = tags.Where(t => t.AtLocal > first.AtLocal).ToList();
            }

            var watermark = AsLocal(last.PeriodEndDt);
            foreach (var tag in tags)
            {
                var at = AsLocal(tag.AtLocal);
                if (at <= watermark)
                    continue;
                if (at > nowLocal)
                    continue;

                if (tag.Status == last.EqStatus)
                {
                    last = ExtendTo(eqId, last, at);
                    watermark = AsLocal(last.PeriodEndDt);
                    continue;
                }

                last = ExtendTo(eqId, last, at);
                last = InsertSegment(
                    eqId,
                    DateOnly.FromDateTime(at),
                    tag.Status,
                    at,
                    at);
                watermark = AsLocal(last.PeriodEndDt);
            }

            return last;
        }

        /// <summary>
        /// 将当前打开段延长到 targetLocal，按自然日零点截断补段。禁止 End&lt;Begin，禁止回拨。
        /// </summary>
        private EqStatusConcat ExtendTo(int eqId, EqStatusConcat last, DateTime targetLocal)
        {
            if (last == null)
                return null;

            targetLocal = AsLocal(targetLocal);
            NormalizeSegmentInPlace(last);

            var begin = AsLocal(last.PeriodBeginDt);
            if (targetLocal < begin)
                return last;

            while (DateOnly.FromDateTime(targetLocal) > last.StatsDate)
            {
                last.PeriodEndDt = DayEnd(last.StatsDate);
                if (last.PeriodEndDt < begin)
                    last.PeriodEndDt = begin;
                _DbContext.SaveChanges();

                var nextDay = last.StatsDate.AddDays(1);
                var nextBegin = DayStart(nextDay);
                last = InsertSegment(eqId, nextDay, last.EqStatus, nextBegin, nextBegin);
                begin = nextBegin;
            }

            if (targetLocal > AsLocal(last.PeriodEndDt))
            {
                last.PeriodEndDt = targetLocal;
                _DbContext.SaveChanges();
            }

            return last;
        }

        private EqStatusConcat InsertSegment(
            int eqId,
            DateOnly statsDate,
            int eqStatus,
            DateTime beginLocal,
            DateTime endLocal)
        {
            beginLocal = AsLocal(beginLocal);
            endLocal = AsLocal(endLocal);
            if (endLocal < beginLocal)
                endLocal = beginLocal;

            var row = new EqStatusConcat
            {
                Id = 0,
                EqId = eqId,
                StatsDate = statsDate,
                EqStatus = eqStatus,
                PeriodBeginDt = beginLocal,
                PeriodEndDt = endLocal
            };
            _DbContext.EqStatusConcat.Add(row);
            _DbContext.SaveChanges();
            return row;
        }

        private static void NormalizeSegmentInPlace(EqStatusConcat row)
        {
            if (row == null)
                return;
            var begin = AsLocal(row.PeriodBeginDt);
            var end = AsLocal(row.PeriodEndDt);
            row.PeriodBeginDt = begin;
            row.PeriodEndDt = end < begin ? begin : end;
        }

        /// <summary>
        /// Tag 转本地墙钟。兼容 Npgsql Legacy（timestamptz→Local）与非 Legacy（Utc）。
        /// Unspecified 按本地墙钟处理，避免再当 UTC 转一次造成 +8h 错位。
        /// </summary>
        private static DateTime ToTagLocal(DateTime ts)
        {
            return ts.Kind switch
            {
                DateTimeKind.Utc => ts.ToLocalTime(),
                DateTimeKind.Local => ts,
                _ => DateTime.SpecifyKind(ts, DateTimeKind.Local)
            };
        }

        /// <summary>
        /// EqStatusConcat / 业务时间按本地墙钟对待。
        /// </summary>
        private static DateTime AsLocal(DateTime dt)
        {
            return dt.Kind switch
            {
                DateTimeKind.Local => dt,
                DateTimeKind.Utc => dt.ToLocalTime(),
                _ => DateTime.SpecifyKind(dt, DateTimeKind.Local)
            };
        }

        /// <summary>
        /// 转为 UTC 瞬间（Kind=Utc），供 SQL 与 timestamptz 比较。
        /// </summary>
        private static DateTime ToUtcInstant(DateTime dt)
        {
            var local = AsLocal(dt);
            var utc = local.ToUniversalTime();
            return DateTime.SpecifyKind(utc, DateTimeKind.Utc);
        }

        private static DateTime DayStart(DateOnly d) =>
            d.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local);

        private static DateTime DayEnd(DateOnly d) =>
            DayStart(d.AddDays(1)).AddTicks(-1);

        private static int? ToStatus(object tagvalue)
        {
            if (tagvalue == null)
                return null;
            try
            {
                if (tagvalue is string s)
                    return (int)Convert.ToDecimal(s);
                return Convert.ToInt32(Convert.ToDecimal(tagvalue));
            }
            catch
            {
                return null;
            }
        }
    }
}
