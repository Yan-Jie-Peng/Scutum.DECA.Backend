using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class PerfAnalysisService : IPerfAnalysisService
    {
        private readonly ScutumContext _DbContext;
        private readonly IHttpContextAccessor _HttpContext;

        public PerfAnalysisService(ScutumContext context, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _HttpContext = httpContext;
        }

        #region Indicator

        public void CreateIndicator(IndicatorDto entity)
        {
            if (string.IsNullOrWhiteSpace(entity.IndicatorCode))
                throw new BusinessException("指标编码不能为空。");
            if (string.IsNullOrWhiteSpace(entity.IndicatorName))
                throw new BusinessException("指标名称不能为空。");
            if (!Enum.IsDefined(typeof(IndicatorType), entity.IndicatorType))
                throw new BusinessException("指标类别不正确。");
            if (_DbContext.Indicator.Any(a => a.IndicatorCode == entity.IndicatorCode))
                throw new BusinessException("指标编码已存在，请检查。");

            _DbContext.Indicator.Add(new Indicator
            {
                IndicatorType = entity.IndicatorType,
                IndicatorCode = entity.IndicatorCode.Trim(),
                IndicatorName = entity.IndicatorName.Trim(),
                IsKpi = entity.IsKpi,
                Memo = entity.Memo ?? string.Empty
            });
            _DbContext.SaveChanges();
        }

        public void UpdateIndicator(IndicatorDto entity)
        {
            var model = _DbContext.Indicator.Find(entity.IndicatorId)
                ?? throw new BusinessException("当前指标不存在，请检查。");

            if (string.IsNullOrWhiteSpace(entity.IndicatorCode))
                throw new BusinessException("指标编码不能为空。");
            if (string.IsNullOrWhiteSpace(entity.IndicatorName))
                throw new BusinessException("指标名称不能为空。");
            if (!Enum.IsDefined(typeof(IndicatorType), entity.IndicatorType))
                throw new BusinessException("指标类别不正确。");
            if (_DbContext.Indicator.Any(a => a.IndicatorCode == entity.IndicatorCode && a.IndicatorId != entity.IndicatorId))
                throw new BusinessException("指标编码已存在，请检查。");

            model.IndicatorType = entity.IndicatorType;
            model.IndicatorCode = entity.IndicatorCode.Trim();
            model.IndicatorName = entity.IndicatorName.Trim();
            model.IsKpi = entity.IsKpi;
            model.Memo = entity.Memo ?? string.Empty;
            _DbContext.SaveChanges();
        }

        public void DeleteIndicatorByID(int id)
        {
            var model = _DbContext.Indicator.Find(id)
                ?? throw new BusinessException("当前指标不存在，请检查。");
            if (_DbContext.IndicatorDef.Any(a => a.IndicatorId == id))
                throw new BusinessException("当前指标已存在定义版本，无法删除。");
            if (_DbContext.IndicatorCube.Any(a => a.IndicatorId == id))
                throw new BusinessException("当前指标已存在立方数据，无法删除。");

            _DbContext.Indicator.Remove(model);
            _DbContext.SaveChanges();
        }

        public IndicatorDto GetIndicatorByID(int id)
        {
            var dto = QueryIndicator().Where(a => a.IndicatorId == id).FirstOrDefault()
                ?? throw new BusinessException("当前指标不存在，请检查。");
            FillIndicatorTypeNames(new[] { dto });
            return dto;
        }

        public QueryResult<IndicatorDto> GetIndicatorList(QueryCondition queryCondition)
        {
            var result = QueryIndicator().ToQueryResultByCondition(queryCondition);
            FillIndicatorTypeNames(result?.Collection);
            return result;
        }

        public List<EnumEntry<IndicatorType, int>> GetIndicatorTypeList()
            => EnumHelper.ConvertEnumToEntryList<IndicatorType, int>();

        public List<EnumEntry<TimeGranularity, int>> GetTimeGranularityList()
            => EnumHelper.ConvertEnumToEntryList<TimeGranularity, int>();

        public List<EnumEntry<SpaceGranularity, int>> GetSpaceGranularityList()
            => EnumHelper.ConvertEnumToEntryList<SpaceGranularity, int>();

        private IQueryable<IndicatorDto> QueryIndicator()
        {
            return from a in _DbContext.Indicator.AsNoTracking()
                   select new IndicatorDto
                   {
                       IndicatorId = a.IndicatorId,
                       IndicatorType = a.IndicatorType,
                       IndicatorCode = a.IndicatorCode,
                       IndicatorName = a.IndicatorName,
                       IsKpi = a.IsKpi,
                       Memo = a.Memo
                   };
        }

        private static void FillIndicatorTypeNames(IEnumerable<IndicatorDto> list)
        {
            if (list == null)
                return;
            foreach (var item in list)
            {
                if (Enum.IsDefined(typeof(IndicatorType), item.IndicatorType))
                    item.IndicatorTypeName = ((IndicatorType)item.IndicatorType).ToString();
            }
        }

        #endregion

        #region IndicatorDef

        public void CreateIndicatorDef(IndicatorDefDto entity)
        {
            ValidateIndicatorDef(entity, null);

            _DbContext.IndicatorDef.Add(new IndicatorDef
            {
                IndicatorId = entity.IndicatorId,
                IndicatorExpr = entity.IndicatorExpr.Trim(),
                IndicatorCaliber = entity.IndicatorCaliber ?? string.Empty,
                EffectiveFrom = entity.EffectiveFrom,
                EffectiveTo = entity.EffectiveTo,
                IndicatorVersion = entity.IndicatorVersion.Trim(),
                TargetValue = entity.TargetValue,
                WarringValue = entity.WarringValue,
                CriticalValue = entity.CriticalValue,
                NormalizeRule = entity.NormalizeRule ?? string.Empty,
                CreatedAt = entity.CreatedAt == default ? DateTime.Now : entity.CreatedAt,
                CreatedBy = entity.CreatedBy,
                Memo = entity.Memo ?? ""
            });
            _DbContext.SaveChanges();
        }

        public void UpdateIndicatorDef(IndicatorDefDto entity)
        {
            var model = _DbContext.IndicatorDef.Find(entity.Id)
                ?? throw new BusinessException("当前指标定义不存在，请检查。");

            ValidateIndicatorDef(entity, entity.Id);

            model.IndicatorId = entity.IndicatorId;
            model.IndicatorExpr = entity.IndicatorExpr.Trim();
            model.IndicatorCaliber = entity.IndicatorCaliber ?? string.Empty;
            model.EffectiveFrom = entity.EffectiveFrom;
            model.EffectiveTo = entity.EffectiveTo;
            model.IndicatorVersion = entity.IndicatorVersion.Trim();
            model.TargetValue = entity.TargetValue;
            model.WarringValue = entity.WarringValue;
            model.CriticalValue = entity.CriticalValue;
            model.NormalizeRule = entity.NormalizeRule ?? string.Empty;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteIndicatorDefByID(int id)
        {
            var model = _DbContext.IndicatorDef.Find(id)
                ?? throw new BusinessException("当前指标定义不存在，请检查。");
            _DbContext.IndicatorDef.Remove(model);
            _DbContext.SaveChanges();
        }

        public IndicatorDefDto GetIndicatorDefByID(int id)
        {
            return QueryIndicatorDef().Where(a => a.Id == id).FirstOrDefault()
                ?? throw new BusinessException("当前指标定义不存在，请检查。");
        }

        public QueryResult<IndicatorDefDto> GetIndicatorDefList(QueryCondition queryCondition)
        {
            return QueryIndicatorDef().ToQueryResultByCondition(queryCondition);
        }

        private void ValidateIndicatorDef(IndicatorDefDto entity, int? excludeId)
        {
            if (!_DbContext.Indicator.Any(a => a.IndicatorId == entity.IndicatorId))
                throw new BusinessException("所属指标不存在，请检查。");
            if (string.IsNullOrWhiteSpace(entity.IndicatorVersion))
                throw new BusinessException("指标版本不能为空。");
            if (string.IsNullOrWhiteSpace(entity.IndicatorExpr))
                throw new BusinessException("指标表达式不能为空。");
            if (entity.EffectiveTo <= entity.EffectiveFrom)
                throw new BusinessException("生效结束时间必须大于开始时间。");

            try
            {
                IndicatorExprEngine.Validate(entity.IndicatorExpr);
            }
            catch (ArgumentException ex)
            {
                throw new BusinessException(ex.Message);
            }

            if (_DbContext.IndicatorDef.Any(a =>
                    a.IndicatorId == entity.IndicatorId &&
                    a.IndicatorVersion == entity.IndicatorVersion.Trim() &&
                    (!excludeId.HasValue || a.Id != excludeId.Value)))
            {
                throw new BusinessException("同一指标下版本号已存在，请检查。");
            }

            var overlap = _DbContext.IndicatorDef.Any(a =>
                a.IndicatorId == entity.IndicatorId &&
                (!excludeId.HasValue || a.Id != excludeId.Value) &&
                a.EffectiveFrom < entity.EffectiveTo &&
                entity.EffectiveFrom < a.EffectiveTo);
            if (overlap)
                throw new BusinessException("同一指标的生效区间不可重叠，请检查。");
        }

        private IQueryable<IndicatorDefDto> QueryIndicatorDef()
        {
            return from a in _DbContext.IndicatorDef.AsNoTracking()
                   join ind in _DbContext.Indicator.AsNoTracking() on a.IndicatorId equals ind.IndicatorId
                   join user in _DbContext.User.AsNoTracking() on a.CreatedBy equals user.UserId into userGroup
                   from user in userGroup.DefaultIfEmpty()
                   select new IndicatorDefDto
                   {
                       Id = a.Id,
                       IndicatorId = a.IndicatorId,
                       IndicatorType = ind.IndicatorType,
                       IsKpi = ind.IsKpi,
                       IndicatorCode = ind.IndicatorCode,
                       IndicatorName = ind.IndicatorName,
                       IndicatorExpr = a.IndicatorExpr,
                       IndicatorCaliber = a.IndicatorCaliber,
                       EffectiveFrom = a.EffectiveFrom,
                       EffectiveTo = a.EffectiveTo,
                       IndicatorVersion = a.IndicatorVersion,
                       TargetValue = a.TargetValue,
                       WarringValue = a.WarringValue,
                       CriticalValue = a.CriticalValue,
                       NormalizeRule = a.NormalizeRule,
                       CreatedAt = a.CreatedAt,
                       CreatedBy = a.CreatedBy,
                       CreatedByName = user != null ? user.UserName : string.Empty,
                       Memo = a.Memo
                   };
        }

        #endregion

        #region IndicatorCube Query

        public QueryResult<IndicatorCubeDto> GetIndicatorCubeList(QueryCondition queryCondition)
        {
            var result = QueryIndicatorCubeBase().ToQueryResultByCondition(queryCondition);
            FillGranularityNames(result?.Collection);
            AttachDefThresholds(result?.Collection);
            return result;
        }

        public List<IndicatorCubeDto> QueryIndicatorCube(IndicatorCubeQueryDto query)
        {
            query ??= new IndicatorCubeQueryDto();
            var q = QueryIndicatorCubeBase();

            if (query.IndicatorId.HasValue)
                q = q.Where(a => a.IndicatorId == query.IndicatorId.Value);
            if (!string.IsNullOrWhiteSpace(query.IndicatorCode))
                q = q.Where(a => a.IndicatorCode == query.IndicatorCode);
            if (query.TimeGranularity.HasValue)
                q = q.Where(a => a.TimeGranularity == query.TimeGranularity.Value);
            if (query.SpaceGranularity.HasValue)
                q = q.Where(a => a.SpaceGranularity == query.SpaceGranularity.Value);
            if (query.DimSite.HasValue)
                q = q.Where(a => a.DimSite == query.DimSite.Value);
            if (query.DimArea.HasValue)
                q = q.Where(a => a.DimArea == query.DimArea.Value);
            if (query.DimWorkCenter.HasValue)
                q = q.Where(a => a.DimWorkCenter == query.DimWorkCenter.Value);
            if (query.DimWorkUnit.HasValue)
                q = q.Where(a => a.DimWorkUnit == query.DimWorkUnit.Value);
            if (query.DimMachine.HasValue)
                q = q.Where(a => a.DimMachine == query.DimMachine.Value);
            if (query.DimWorkGroup.HasValue)
                q = q.Where(a => a.DimWorkGroup == query.DimWorkGroup.Value);

            if (query.BeginDate.HasValue || query.EndDate.HasValue)
            {
                var begin = query.BeginDate.HasValue ? DateOnly.FromDateTime(query.BeginDate.Value) : DateOnly.MinValue;
                var end = query.EndDate.HasValue ? DateOnly.FromDateTime(query.EndDate.Value) : DateOnly.MaxValue;
                q = q.Where(a =>
                    (a.DimDay != null && a.DimDay >= begin && a.DimDay <= end) ||
                    (a.DimDay == null && a.DimYear >= begin.Year && a.DimYear <= end.Year));
            }

            var list = q.OrderBy(a => a.IndicatorId)
                .ThenBy(a => a.TimeGranularity)
                .ThenBy(a => a.SpaceGranularity)
                .ThenBy(a => a.DimYear)
                .ThenBy(a => a.DimMonth)
                .ThenBy(a => a.DimDay)
                .ToList();

            FillGranularityNames(list);
            AttachDefThresholds(list);
            return list;
        }

        private IQueryable<IndicatorCubeDto> QueryIndicatorCubeBase()
        {
            return from a in _DbContext.IndicatorCube.AsNoTracking()
                   join ind in _DbContext.Indicator.AsNoTracking() on a.IndicatorId equals ind.IndicatorId
                   select new IndicatorCubeDto
                   {
                       Id = a.Id,
                       IndicatorId = a.IndicatorId,
                       IndicatorCode = ind.IndicatorCode,
                       IndicatorName = ind.IndicatorName,
                       IndicatorVersion = a.IndicatorVersion,
                       TimeGranularity = a.TimeGranularity,
                       DimYear = a.DimYear,
                       DimMonth = a.DimMonth,
                       DimWeek = a.DimWeek,
                       DimDay = a.DimDay,
                       DimWorkShift = a.DimWorkShift,
                       SpaceGranularity = a.SpaceGranularity,
                       DimSite = a.DimSite,
                       DimArea = a.DimArea,
                       DimWorkCenter = a.DimWorkCenter,
                       DimWorkUnit = a.DimWorkUnit,
                       DimWorkGroup = a.DimWorkGroup,
                       DimMachine = a.DimMachine,
                       IndicatorValue = a.IndicatorValue,
                       CalcAt = a.CalcAt
                   };
        }

        private static void FillGranularityNames(IEnumerable<IndicatorCubeDto> list)
        {
            if (list == null)
                return;
            foreach (var item in list)
            {
                if (Enum.IsDefined(typeof(TimeGranularity), item.TimeGranularity))
                    item.TimeGranularityName = ((TimeGranularity)item.TimeGranularity).ToString();
                if (Enum.IsDefined(typeof(SpaceGranularity), item.SpaceGranularity))
                    item.SpaceGranularityName = ((SpaceGranularity)item.SpaceGranularity).ToString();
            }
        }

        private void AttachDefThresholds(List<IndicatorCubeDto> list)
        {
            if (list == null || list.Count == 0)
                return;

            var keys = list.Select(a => (a.IndicatorId, a.IndicatorVersion)).Distinct().ToList();
            var indicatorIds = keys.Select(a => a.IndicatorId).Distinct().ToList();
            var defs = _DbContext.IndicatorDef.AsNoTracking()
                .Where(a => indicatorIds.Contains(a.IndicatorId))
                .ToList();

            foreach (var item in list)
            {
                var def = defs.FirstOrDefault(a =>
                    a.IndicatorId == item.IndicatorId &&
                    a.IndicatorVersion == item.IndicatorVersion);
                if (def == null)
                    continue;
                item.TargetValue = def.TargetValue;
                item.WarringValue = def.WarringValue;
                item.CriticalValue = def.CriticalValue;
            }
        }

        #endregion

        #region Aggregate / Rebuild

        public void RebuildFact(DateOnly fromDate, DateOnly toDate) => AggregateFacts(fromDate, toDate);

        public void RebuildCube(DateOnly fromDate, DateOnly toDate) => AggregateIndicatorCube(fromDate, toDate);

        public void RebuildWorkCenterAgg(DateOnly fromDate, DateOnly toDate) => AggregateWorkCenterAgg(fromDate, toDate);

        public void AggregateFacts(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
                throw new BusinessException("结束日期不能早于开始日期。");

            AggregateFactEq(fromDate, toDate);
            AggregateFactProd(fromDate, toDate);
            AggregateFactLabor(fromDate, toDate);
            AggregateFactQuality(fromDate, toDate);
            AggregateWorkCenterAgg(fromDate, toDate);
        }

        public void AggregateIndicatorCube(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
                throw new BusinessException("结束日期不能早于开始日期。");

            var fromStats = ToStatsDate(fromDate);
            var toStats = ToStatsDate(toDate);
            var now = DateTime.Now;

            var defs = (from d in _DbContext.IndicatorDef.AsNoTracking()
                        join ind in _DbContext.Indicator.AsNoTracking() on d.IndicatorId equals ind.IndicatorId
                        where d.EffectiveFrom <= now && now < d.EffectiveTo
                        select new { Def = d, Ind = ind }).ToList();

            var factProds = _DbContext.FactProd.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats).ToList();
            var factEqs = _DbContext.FactEq.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats).ToList();
            var factLabors = _DbContext.FactLabor.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats).ToList();
            var factQualities = _DbContext.FactQuality.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats).ToList();

            var timeGrans = new[]
            {
                TimeGranularity.WorkShift,
                TimeGranularity.Day,
                TimeGranularity.Week,
                TimeGranularity.Month,
                TimeGranularity.Year
            };
            var spaceGrans = new[]
            {
                SpaceGranularity.WorkUnit,
                SpaceGranularity.WorkCenter,
                SpaceGranularity.Area,
                SpaceGranularity.Site
            };

            var indicatorIds = defs.Select(a => a.Def.IndicatorId).Distinct().ToList();
            var oldCubes = _DbContext.IndicatorCube
                .Where(a => indicatorIds.Contains(a.IndicatorId)
                            && a.DimDay != null
                            && a.DimDay >= fromDate
                            && a.DimDay <= toDate)
                .ToList();
            // 也清理无 DimDay 但落在年月范围内的粗粒度（Month/Year/Week）
            var oldCoarse = _DbContext.IndicatorCube
                .Where(a => indicatorIds.Contains(a.IndicatorId)
                            && a.DimDay == null
                            && a.DimYear >= fromDate.Year
                            && a.DimYear <= toDate.Year)
                .ToList();
            _DbContext.IndicatorCube.RemoveRange(oldCubes);
            _DbContext.IndicatorCube.RemoveRange(oldCoarse);
            _DbContext.SaveChanges();

            var calcAt = DateTime.Now;
            var toInsert = new List<IndicatorCube>();

            foreach (var item in defs)
            {
                HashSet<string> fields;
                try
                {
                    fields = IndicatorExprEngine.ExtractFields(item.Def.IndicatorExpr);
                }
                catch
                {
                    continue;
                }

                var needProd = fields.Any(f => f.StartsWith("FactProd.", StringComparison.OrdinalIgnoreCase));
                var needEq = fields.Any(f => f.StartsWith("FactEq.", StringComparison.OrdinalIgnoreCase));
                var needLabor = fields.Any(f => f.StartsWith("FactLabor.", StringComparison.OrdinalIgnoreCase));
                var needQuality = fields.Any(f => f.StartsWith("FactQuality.", StringComparison.OrdinalIgnoreCase));

                foreach (var timeGran in timeGrans)
                {
                    foreach (var spaceGran in spaceGrans)
                    {
                        // Labor 事实无 WorkUnit/WorkCenter 细粒度，跳过更细空间维
                        if (needLabor && !needEq && !needProd && !needQuality
                            && (spaceGran == SpaceGranularity.WorkUnit || spaceGran == SpaceGranularity.WorkCenter))
                            continue;
                        // 质量事实无 WorkUnit
                        if (needQuality && spaceGran == SpaceGranularity.WorkUnit)
                            continue;

                        var groups = BuildFactGroups(
                            factProds, factEqs, factLabors, factQualities,
                            needProd, needEq, needLabor, needQuality,
                            timeGran, spaceGran,
                            item.Ind.IndicatorType);

                        foreach (var g in groups)
                        {
                            var values = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                            foreach (var field in fields)
                                values[field] = g.Measures.TryGetValue(field, out var v) ? v : 0m;

                            var value = IndicatorExprEngine.Evaluate(item.Def.IndicatorExpr, values);
                            toInsert.Add(new IndicatorCube
                            {
                                IndicatorId = item.Def.IndicatorId,
                                IndicatorVersion = item.Def.IndicatorVersion,
                                TimeGranularity = (int)timeGran,
                                DimYear = g.DimYear,
                                DimMonth = g.DimMonth,
                                DimWeek = g.DimWeek,
                                DimDay = g.DimDay,
                                DimWorkShift = g.DimWorkShift,
                                SpaceGranularity = (int)spaceGran,
                                DimSite = g.DimSite,
                                DimArea = g.DimArea,
                                DimWorkCenter = g.DimWorkCenter,
                                DimWorkUnit = g.DimWorkUnit,
                                DimWorkGroup = g.DimWorkGroup,
                                DimMachine = g.DimMachine,
                                IndicatorValue = value,
                                CalcAt = calcAt
                            });
                        }
                    }
                }
            }

            if (toInsert.Count > 0)
            {
                _DbContext.IndicatorCube.AddRange(toInsert);
                _DbContext.SaveChanges();
            }
        }

        #endregion

        #region FactEq / FactProd / FactLabor

        private void AggregateFactEq(DateOnly fromDate, DateOnly toDate)
        {
            var fromStats = ToStatsDate(fromDate);
            var toStats = ToStatsDate(toDate);
            var existing = _DbContext.FactEq.Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats);
            _DbContext.FactEq.RemoveRange(existing);
            _DbContext.SaveChanges();

            var shifts = _DbContext.WorkShift.AsNoTracking().ToList();
            if (shifts.Count == 0)
                return;

            var eqSpaces = (from asgmt in _DbContext.EqUnitAsgmt.AsNoTracking()
                            join wu in _DbContext.WorkUnit.AsNoTracking() on asgmt.WorkUnitId equals wu.WorkUnitId
                            join wc in _DbContext.WorkCenter.AsNoTracking() on wu.WorkCenterId equals wc.WorkCenterId
                            join area in _DbContext.Area.AsNoTracking() on wc.AreaId equals area.AreaId
                            select new
                            {
                                asgmt.EqId,
                                wu.WorkUnitId,
                                wu.WorkCenterId,
                                area.AreaId,
                                area.SiteId
                            }).ToList();
            if (eqSpaces.Count == 0)
                return;

            var eqIds = eqSpaces.Select(a => a.EqId).Distinct().ToList();
            var statusFrom = fromDate.ToDateTime(TimeOnly.MinValue).AddDays(-1);
            var statusTo = toDate.ToDateTime(TimeOnly.MaxValue).AddDays(1);
            var statusRows = _DbContext.EqStatusConcat.AsNoTracking()
                .Where(a => eqIds.Contains(a.EqId)
                            && a.PeriodBeginDt <= statusTo
                            && a.PeriodEndDt >= statusFrom)
                .ToList();

            var repairReqs = _DbContext.EqRepairReq.AsNoTracking()
                .Where(a => eqIds.Contains(a.EqId)
                            && a.CreatedAt >= statusFrom
                            && a.CreatedAt <= statusTo)
                .Select(a => new { a.EqId, a.CreatedAt })
                .ToList();
            var repairOrders = (
                from o in _DbContext.EqRepairOrder.AsNoTracking()
                join r in _DbContext.EqRepairReq.AsNoTracking() on o.EqRepairReqId equals r.EqRepairReqId
                where eqIds.Contains(r.EqId)
                      && o.CompletedAt != null
                      && o.CompletedAt >= statusFrom
                      && o.CompletedAt <= statusTo
                select new { r.EqId, CompletedAt = o.CompletedAt.Value }
            ).ToList();

            var rows = new List<FactEq>();
            for (var day = fromDate; day <= toDate; day = day.AddDays(1))
            {
                foreach (var shift in shifts)
                {
                    var (ws, we) = GetShiftWindowLocal(day, shift);
                    var planHours = (decimal)(we - ws).TotalHours;
                    var statsDate = ToStatsDate(day);

                    foreach (var space in eqSpaces)
                    {
                        var segments = statusRows.Where(a =>
                            a.EqId == space.EqId &&
                            a.PeriodBeginDt < we &&
                            a.PeriodEndDt > ws).ToList();

                        decimal run = 0, fail = 0, idle = 0, setup = 0, planDt = 0, other = 0;
                        foreach (var seg in segments)
                        {
                            var begin = seg.PeriodBeginDt < ws ? ws : seg.PeriodBeginDt;
                            var end = seg.PeriodEndDt > we ? we : seg.PeriodEndDt;
                            if (end <= begin)
                                continue;
                            var hours = (decimal)(end - begin).TotalHours;
                            switch ((EqStatus)seg.EqStatus)
                            {
                                case EqStatus.Productive:
                                    run += hours;
                                    break;
                                case EqStatus.Standby:
                                    idle += hours;
                                    break;
                                case EqStatus.Engineering:
                                    setup += hours;
                                    break;
                                case EqStatus.ScheduledDowntime:
                                    planDt += hours;
                                    break;
                                case EqStatus.UnscheduledDowntime:
                                    fail += hours;
                                    break;
                                case EqStatus.NonScheduledTime:
                                default:
                                    other += hours;
                                    break;
                            }
                        }

                        rows.Add(new FactEq
                        {
                            StatsDate = statsDate,
                            WorkShiftId = shift.WorkShiftId,
                            SiteId = space.SiteId,
                            AreaId = space.AreaId,
                            WorkCenterId = space.WorkCenterId,
                            WorkUnitId = space.WorkUnitId,
                            EqId = space.EqId,
                            ProductiveHours = Round6(run),
                            UnscheduledDowntimeHours = Round6(fail),
                            StandbyHours = Round6(idle),
                            EngineeringHours = Round6(setup),
                            ScheduledDowntimeHours = Round6(planDt),
                            NonScheduledTimeHours = Round6(other),
                            TotalHours = Round6(planHours),
                            FailureCount = repairReqs.Count(a => a.EqId == space.EqId && a.CreatedAt >= ws && a.CreatedAt < we),
                            RepairCount = repairOrders.Count(a => a.EqId == space.EqId && a.CompletedAt >= ws && a.CompletedAt < we)
                        });
                    }
                }
            }

            if (rows.Count > 0)
            {
                _DbContext.FactEq.AddRange(rows);
                _DbContext.SaveChanges();
            }
        }

        private void AggregateFactProd(DateOnly fromDate, DateOnly toDate)
        {
            var fromStats = ToStatsDate(fromDate);
            var toStats = ToStatsDate(toDate);
            _DbContext.FactProd.RemoveRange(
                _DbContext.FactProd.Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats));
            _DbContext.SaveChanges();

            var shifts = _DbContext.WorkShift.AsNoTracking().ToList();
            if (shifts.Count == 0)
                return;

            var eqSpaces = (from asgmt in _DbContext.EqUnitAsgmt.AsNoTracking()
                            where asgmt.IsHost
                            join wu in _DbContext.WorkUnit.AsNoTracking() on asgmt.WorkUnitId equals wu.WorkUnitId
                            join wc in _DbContext.WorkCenter.AsNoTracking() on wu.WorkCenterId equals wc.WorkCenterId
                            join area in _DbContext.Area.AsNoTracking() on wc.AreaId equals area.AreaId
                            join eq in _DbContext.Eq.AsNoTracking() on asgmt.EqId equals eq.EqId
                            where eq.IsEnable
                            select new
                            {
                                asgmt.EqId,
                                wu.WorkUnitId,
                                wu.WorkCenterId,
                                area.AreaId,
                                area.SiteId
                            }).ToList();
            if (eqSpaces.Count == 0)
                return;

            // 同一 WorkCenter 多主设备时，报工只挂到 EqId 最小的一台，避免上卷重复
            var primaryHostByWc = eqSpaces
                .GroupBy(a => a.WorkCenterId)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.EqId).First().EqId);

            var activeStatus = (int)RcdStatus.Active;
            var inProcess = (int)WorkOrderStatus.InProcess;
            var closedStatus = (int)WorkOrderStatus.Closed;
            var rangeStart = fromDate.ToDateTime(TimeOnly.MinValue).AddDays(-1);
            var rangeEnd = toDate.ToDateTime(TimeOnly.MaxValue).AddDays(1);
            var workOrders = (from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                              where asgmt.RcdStatus == activeStatus
                              join wo in _DbContext.WorkOrder.AsNoTracking() on asgmt.WorkOrderId equals wo.WorkOrderId
                              where wo.WorkOrderStatus == inProcess
                                    || (wo.WorkOrderDate >= fromDate && wo.WorkOrderDate <= toDate)
                                    || (wo.ClosedAt != null && wo.ClosedAt >= rangeStart && wo.ClosedAt <= rangeEnd)
                                    || (wo.PlanStartAt <= rangeEnd && wo.PlanEndAt >= rangeStart)
                              select new
                              {
                                  asgmt.WorkCenterId,
                                  wo.WorkOrderId,
                                  wo.Qty,
                                  wo.WorkOrderDate,
                                  wo.WorkOrderStatus,
                                  wo.PlanStartAt,
                                  wo.PlanEndAt,
                                  wo.ClosedAt,
                                  wo.OperationId,
                                  asgmt.RcdTimestamp
                              }).ToList();

            var woIds = workOrders.Select(a => a.WorkOrderId).Distinct().ToList();
            var standardTimeByOp = _DbContext.RoutingOperation.AsNoTracking()
                .Select(a => new { a.OperationId, a.StandardTime })
                .ToList()
                .ToDictionary(a => a.OperationId, a => a.StandardTime);

            var cpltOrders = (from c in _DbContext.WorkCpltOrder.AsNoTracking()
                              where c.WorkCpltOrderDate >= fromDate && c.WorkCpltOrderDate <= toDate
                              join wo in _DbContext.WorkOrder.AsNoTracking() on c.WorkOrderId equals wo.WorkOrderId into woGrp
                              from wo in woGrp.DefaultIfEmpty()
                              select new
                              {
                                  c.WorkCenterId,
                                  c.WorkOrderId,
                                  c.Qty,
                                  c.BadQty,
                                  c.CreatedAt,
                                  OperationId = wo != null ? wo.OperationId : null
                              }).ToList();

            var opRcdByWo = woIds.Count == 0
                ? new Dictionary<int, List<(int OpType, DateTime OpDateTime)>>()
                : _DbContext.WorkOrderOpRcd.AsNoTracking()
                    .Where(a => woIds.Contains(a.WorkOrderId))
                    .OrderBy(a => a.OpDateTime)
                    .Select(a => new { a.WorkOrderId, a.OpType, a.OpDateTime })
                    .ToList()
                    .GroupBy(a => a.WorkOrderId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(x => (x.OpType, x.OpDateTime)).ToList());

            var firstShiftId = shifts.OrderBy(a => a.IsCrossDay).ThenBy(a => a.StartTime).First().WorkShiftId;

            var factEqLookup = _DbContext.FactEq.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats)
                .ToList()
                .ToDictionary(
                    a => (a.StatsDate, a.WorkShiftId, a.EqId),
                    a => a.ProductiveHours);

            var rows = new List<FactProd>();
            for (var day = fromDate; day <= toDate; day = day.AddDays(1))
            {
                foreach (var shift in shifts)
                {
                    var (ws, we) = GetShiftWindowLocal(day, shift);
                    var planHours = (decimal)(we - ws).TotalHours;
                    var statsDate = ToStatsDate(day);

                    foreach (var space in eqSpaces)
                    {
                        decimal outputQty = 0;
                        decimal badQty = 0;
                        decimal stdWorkHours = 0;
                        decimal closedOrderCount = 0;
                        decimal orderCount = 0;
                        decimal planWindowHours = 0;
                        decimal onTimeRunHours = 0;
                        var isPrimary = primaryHostByWc.TryGetValue(space.WorkCenterId, out var primaryEqId)
                                        && primaryEqId == space.EqId;
                        if (isPrimary)
                        {
                            foreach (var c in cpltOrders)
                            {
                                if (c.WorkCenterId != space.WorkCenterId)
                                    continue;
                                if (c.CreatedAt < ws || c.CreatedAt >= we)
                                    continue;
                                outputQty += c.Qty;
                                badQty += c.BadQty;
                                if (c.OperationId.HasValue
                                    && standardTimeByOp.TryGetValue(c.OperationId.Value, out var stdSec)
                                    && stdSec > 0)
                                    stdWorkHours += c.Qty * stdSec / 3600m;
                            }

                            var wcOrders = workOrders.Where(a => a.WorkCenterId == space.WorkCenterId).ToList();
                            var hasOpRcd = false;
                            foreach (var order in wcOrders)
                            {
                                planWindowHours += IntersectHours(ws, we, order.PlanStartAt, order.PlanEndAt);
                                if (order.WorkOrderDate == day && shift.WorkShiftId == firstShiftId)
                                    orderCount += 1;
                                if (order.WorkOrderStatus == closedStatus
                                    && order.ClosedAt.HasValue
                                    && order.ClosedAt.Value >= ws
                                    && order.ClosedAt.Value < we)
                                    closedOrderCount += 1;

                                if (opRcdByWo.TryGetValue(order.WorkOrderId, out var ops) && ops.Count > 0)
                                {
                                    hasOpRcd = true;
                                    foreach (var (runStart, runEnd) in BuildRunIntervals(ops, we))
                                    {
                                        var start = runStart > order.PlanStartAt ? runStart : order.PlanStartAt;
                                        var end = runEnd < order.PlanEndAt ? runEnd : order.PlanEndAt;
                                        onTimeRunHours += IntersectHours(ws, we, start, end);
                                    }
                                }
                            }

                            if (!hasOpRcd)
                                onTimeRunHours = 0m;
                        }

                        var wo = workOrders
                            .Where(a => a.WorkCenterId == space.WorkCenterId)
                            .OrderByDescending(a => a.WorkOrderStatus == inProcess)
                            .ThenByDescending(a => a.RcdTimestamp)
                            .FirstOrDefault();

                        factEqLookup.TryGetValue((statsDate, shift.WorkShiftId, space.EqId), out var runHours);

                        if (isPrimary && onTimeRunHours == 0 && planWindowHours > 0 && runHours > 0
                            && !workOrders.Any(a => a.WorkCenterId == space.WorkCenterId && opRcdByWo.ContainsKey(a.WorkOrderId)))
                            onTimeRunHours = Math.Min(runHours, planWindowHours);

                        decimal stdQty = 0;
                        if (runHours > 0 && wo?.OperationId != null
                            && standardTimeByOp.TryGetValue(wo.OperationId.Value, out var woStd) && woStd > 0)
                            stdQty = runHours * 3600m / woStd;

                        rows.Add(new FactProd
                        {
                            StatsDate = statsDate,
                            WorkShiftId = shift.WorkShiftId,
                            SiteId = space.SiteId,
                            AreaId = space.AreaId,
                            WorkCenterId = space.WorkCenterId,
                            WorkUnitId = space.WorkUnitId,
                            WorkOrderId = wo?.WorkOrderId ?? 0,
                            EqId = space.EqId,
                            PlanQty = wo?.Qty ?? 0,
                            StdQty = Round6(stdQty),
                            RealQty = Round6(outputQty + badQty),
                            OutputQty = Round6(outputQty),
                            ReworkQty = 0,
                            ScrapQty = 0,
                            QualifiedQty = Round6(outputQty),
                            UnqualifiedQty = Round6(badQty),
                            PlanHours = Round6(planHours),
                            RunHours = Round6(runHours),
                            StdWorkHours = Round6(stdWorkHours),
                            ClosedOrderCount = closedOrderCount,
                            OrderCount = orderCount,
                            PlanWindowHours = Round6(planWindowHours),
                            OnTimeRunHours = Round6(onTimeRunHours)
                        });
                    }
                }
            }

            if (rows.Count > 0)
            {
                _DbContext.FactProd.AddRange(rows);
                _DbContext.SaveChanges();
            }
        }

        private void AggregateFactLabor(DateOnly fromDate, DateOnly toDate)
        {
            var fromStats = ToStatsDate(fromDate);
            var toStats = ToStatsDate(toDate);
            _DbContext.FactLabor.RemoveRange(
                _DbContext.FactLabor.Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats));
            _DbContext.SaveChanges();

            var shifts = _DbContext.WorkShift.AsNoTracking()
                .ToDictionary(a => a.WorkShiftId, a => a);
            if (shifts.Count == 0)
                return;

            var schedules = (from s in _DbContext.LineShiftSchedule.AsNoTracking()
                             where s.ScheduleDate >= fromDate && s.ScheduleDate <= toDate
                             join area in _DbContext.Area.AsNoTracking() on s.AreaId equals area.AreaId
                             select new
                             {
                                 s.Id,
                                 s.AreaId,
                                 s.WorkShiftId,
                                 s.WorkGroupId,
                                 s.LaborCount,
                                 s.ScheduleDate,
                                 area.SiteId
                             }).ToList();

            var scheduleIds = schedules.Select(s => s.Id).ToList();
            var startRecords = scheduleIds.Count == 0
                ? new List<LineStartRecord>()
                : _DbContext.LineStartRecord.AsNoTracking()
                    .Where(a => scheduleIds.Contains(a.ScheduleId))
                    .ToList();
            var startIds = startRecords.Select(s => s.Id).ToList();
            var endRecords = startIds.Count == 0
                ? new List<LineEndRecord>()
                : _DbContext.LineEndRecord.AsNoTracking()
                    .Where(a => startIds.Contains(a.StartRecordId))
                    .ToList();

            var rows = new List<FactLabor>();
            foreach (var sch in schedules)
            {
                if (!shifts.TryGetValue(sch.WorkShiftId, out var shift))
                    continue;

                var (ws, we) = GetShiftWindowLocal(sch.ScheduleDate, shift);
                var planHours = (decimal)(we - ws).TotalHours;

                var start = startRecords
                    .Where(a => a.ScheduleId == sch.Id)
                    .OrderByDescending(a => a.StartAt)
                    .FirstOrDefault();
                var end = start == null
                    ? null
                    : endRecords.FirstOrDefault(a => a.StartRecordId == start.Id);

                decimal actualHours;
                if (start != null && end != null && end.EndAt > start.StartAt)
                    actualHours = (decimal)(end.EndAt - start.StartAt).TotalHours * sch.LaborCount;
                else
                    actualHours = planHours * sch.LaborCount;

                rows.Add(new FactLabor
                {
                    StatsDate = ToStatsDate(sch.ScheduleDate),
                    WorkShiftId = sch.WorkShiftId,
                    SiteId = sch.SiteId,
                    AreaId = sch.AreaId,
                    WorkCenterId = 0,
                    WorkUnitId = 0,
                    WorkGroupId = sch.WorkGroupId,
                    PlanHeadCount = sch.LaborCount,
                    ActualHeadCount = sch.LaborCount,
                    PlanManHours = Round6(planHours * sch.LaborCount),
                    ActualManHours = Round6(actualHours),
                    OvertimeHours = 0
                });
            }

            if (rows.Count > 0)
            {
                _DbContext.FactLabor.AddRange(rows);
                _DbContext.SaveChanges();
            }
        }

        private void AggregateFactQuality(DateOnly fromDate, DateOnly toDate)
        {
            var fromStats = ToStatsDate(fromDate);
            var toStats = ToStatsDate(toDate);
            _DbContext.FactQuality.RemoveRange(
                _DbContext.FactQuality.Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats));
            _DbContext.SaveChanges();

            var shifts = _DbContext.WorkShift.AsNoTracking().ToList();
            if (shifts.Count == 0)
                return;

            var wcSpaces = (from wc in _DbContext.WorkCenter.AsNoTracking()
                            join area in _DbContext.Area.AsNoTracking() on wc.AreaId equals area.AreaId
                            select new
                            {
                                wc.WorkCenterId,
                                area.AreaId,
                                area.SiteId
                            }).ToList();
            if (wcSpaces.Count == 0)
                return;

            var reviewStatus = (int)InspOrderStatus.Review;
            var ipqc = (int)SipType.IPQC;
            var firstArticle = (int)InspType.FirstArticleInspection;
            var qualified = (int)InspItemResult.Qualified;
            var inspectionFrom = fromDate.ToDateTime(TimeOnly.MinValue).AddDays(-1);
            var inspectionTo = toDate.ToDateTime(TimeOnly.MaxValue).AddDays(1);

            var orders = (from o in _DbContext.InspOrder.AsNoTracking()
                          join sip in _DbContext.Sip.AsNoTracking() on o.SipId equals sip.SipId
                          where o.InspOrderStatus == reviewStatus
                                && sip.SipType == ipqc
                                && o.ReviewedAt != null
                                && o.ReviewedAt >= inspectionFrom
                                && o.ReviewedAt <= inspectionTo
                          select new
                          {
                              o.InspOrderId,
                              o.SourceType,
                              o.SourceId,
                              o.Qty,
                              o.QualifiedQty,
                              ReviewedAt = o.ReviewedAt.Value,
                              sip.InspType
                          }).ToList();

            var orderIds = orders.Select(a => a.InspOrderId).ToList();
            var details = orderIds.Count == 0
                ? new List<InspOrderDetail>()
                : _DbContext.InspOrderDetail.AsNoTracking()
                    .Where(a => orderIds.Contains(a.InspOrderId))
                    .ToList();
            var detailsByOrder = details
                .GroupBy(a => a.InspOrderId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var woIds = orders.Where(a => a.SourceType == "WorkOrder").Select(a => a.SourceId).Distinct().ToList();
            var mfgIds = orders.Where(a => a.SourceType == "MfgOrder").Select(a => a.SourceId).Distinct().ToList();
            var activeStatus = (int)RcdStatus.Active;
            var woWc = woIds.Count == 0
                ? new Dictionary<int, int>()
                : (from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                   where asgmt.RcdStatus == activeStatus && woIds.Contains(asgmt.WorkOrderId)
                   select asgmt)
                    .ToList()
                    .GroupBy(a => a.WorkOrderId)
                    .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.RcdTimestamp).First().WorkCenterId);
            var mfgWc = new Dictionary<int, int>();
            if (mfgIds.Count > 0)
            {
                var child = (from wo in _DbContext.WorkOrder.AsNoTracking()
                             where mfgIds.Contains(wo.MfgOrderId)
                             join asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                                 on wo.WorkOrderId equals asgmt.WorkOrderId
                             where asgmt.RcdStatus == activeStatus
                             select new { wo.MfgOrderId, asgmt.WorkCenterId, asgmt.RcdTimestamp })
                    .ToList();
                mfgWc = child
                    .GroupBy(a => a.MfgOrderId)
                    .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.RcdTimestamp).First().WorkCenterId);
            }

            var acc = new Dictionary<(int StatsDate, int WorkShiftId, int WorkCenterId), FactQuality>();
            foreach (var order in orders)
            {
                int workCenterId;
                if (order.SourceType == "WorkOrder")
                {
                    if (!woWc.TryGetValue(order.SourceId, out workCenterId))
                        continue;
                }
                else if (order.SourceType == "MfgOrder")
                {
                    if (!mfgWc.TryGetValue(order.SourceId, out workCenterId))
                        continue;
                }
                else
                    continue;

                var space = wcSpaces.FirstOrDefault(a => a.WorkCenterId == workCenterId);
                if (space == null)
                    continue;

                WorkShift hitShift = null;
                DateOnly hitDay = default;
                foreach (var day in EachDay(fromDate, toDate))
                {
                    foreach (var shift in shifts)
                    {
                        var (ws, we) = GetShiftWindowLocal(day, shift);
                        if (order.ReviewedAt >= ws && order.ReviewedAt < we)
                        {
                            hitShift = shift;
                            hitDay = day;
                            break;
                        }
                    }
                    if (hitShift != null)
                        break;
                }
                if (hitShift == null)
                    continue;

                decimal total;
                decimal pass;
                if (detailsByOrder.TryGetValue(order.InspOrderId, out var itemDetails) && itemDetails.Count > 0)
                {
                    var groups = itemDetails.GroupBy(a => a.InspSn).ToList();
                    total = groups.Count;
                    pass = groups.Count(g => g.All(x => x.InspResult == qualified));
                }
                else
                {
                    total = 1;
                    pass = order.Qty > 0 && order.QualifiedQty >= order.Qty ? 1 : 0;
                }

                var key = (ToStatsDate(hitDay), hitShift.WorkShiftId, workCenterId);
                if (!acc.TryGetValue(key, out var row))
                {
                    row = new FactQuality
                    {
                        StatsDate = key.Item1,
                        WorkShiftId = hitShift.WorkShiftId,
                        SiteId = space.SiteId,
                        AreaId = space.AreaId,
                        WorkCenterId = workCenterId
                    };
                    acc[key] = row;
                }

                if (order.InspType == firstArticle)
                {
                    row.FaiTotalCount += total;
                    row.FaiQualifiedCount += pass;
                }
                else
                {
                    row.ProcessTotalCount += total;
                    row.ProcessQualifiedCount += pass;
                }
            }

            if (acc.Count > 0)
            {
                _DbContext.FactQuality.AddRange(acc.Values.Select(a =>
                {
                    a.FaiTotalCount = Round6(a.FaiTotalCount);
                    a.FaiQualifiedCount = Round6(a.FaiQualifiedCount);
                    a.ProcessTotalCount = Round6(a.ProcessTotalCount);
                    a.ProcessQualifiedCount = Round6(a.ProcessQualifiedCount);
                    return a;
                }));
                _DbContext.SaveChanges();
            }
        }

        public void AggregateWorkCenterAgg(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
                throw new BusinessException("结束日期不能早于开始日期。");

            var fromStats = ToStatsDate(fromDate);
            var toStats = ToStatsDate(toDate);
            _DbContext.WorkCenterAgg.RemoveRange(
                _DbContext.WorkCenterAgg.Where(a => a.StatsDate >= fromDate && a.StatsDate <= toDate));
            _DbContext.SaveChanges();

            var prodByWc = _DbContext.FactProd.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats)
                .ToList()
                .GroupBy(a => (a.WorkCenterId, a.StatsDate))
                .ToDictionary(g => g.Key, g => new
                {
                    PlanQty = g.Sum(x => x.PlanQty),
                    StandardQty = g.Sum(x => x.StdQty),
                    RealQty = g.Sum(x => x.RealQty),
                    GoodQty = g.Sum(x => x.QualifiedQty),
                    PlanHours = g.Sum(x => x.PlanHours),
                    RunHours = g.Sum(x => x.RunHours),
                    StdWorkHours = g.Sum(x => x.StdWorkHours),
                    OrderCount = g.Sum(x => x.OrderCount),
                    ClosedOrderCount = g.Sum(x => x.ClosedOrderCount)
                });
            var eqByWc = _DbContext.FactEq.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats)
                .ToList()
                .GroupBy(a => (a.WorkCenterId, a.StatsDate))
                .ToDictionary(g => g.Key, g => new
                {
                    TotalHours = g.Sum(x => x.TotalHours),
                    FailureHours = g.Sum(x => x.UnscheduledDowntimeHours),
                    ProductiveHours = g.Sum(x => x.ProductiveHours),
                    FailureCount = g.Sum(x => x.FailureCount),
                    RepairCount = g.Sum(x => x.RepairCount)
                });

            var keys = prodByWc.Keys.Union(eqByWc.Keys).ToList();
            var rows = new List<WorkCenterAgg>();
            foreach (var key in keys)
            {
                prodByWc.TryGetValue(key, out var prod);
                eqByWc.TryGetValue(key, out var eq);
                var planHours = prod?.PlanHours ?? eq?.TotalHours ?? 0m;
                var failureHours = eq?.FailureHours ?? 0m;
                var realQty = prod?.RealQty ?? 0m;
                var goodQty = prod?.GoodQty ?? 0m;
                var stdWorkHours = prod?.StdWorkHours ?? 0m;
                var runHours = prod?.RunHours ?? eq?.ProductiveHours ?? 0m;
                var availableHours = planHours - failureHours;
                var realCtHours = SafeDiv(availableHours, realQty);
                var targetCtMin = SafeDiv(stdWorkHours * 60m, realQty);
                var availability = SafeDiv(availableHours, planHours);
                var performance = SafeDiv(realCtHours * 60m, targetCtMin);
                var quality = SafeDiv(goodQty, realQty);
                rows.Add(new WorkCenterAgg
                {
                    WorkCenterId = key.WorkCenterId,
                    StatsDate = FromStatsDate(key.StatsDate),
                    PlanQty = Round6(prod?.PlanQty ?? 0m),
                    StandardQty = Round6(prod?.StandardQty ?? 0m),
                    RealQty = Round6(realQty),
                    GoodQty = Round6(goodQty),
                    PlanHours = Round6(planHours),
                    FailureHours = Round6(failureHours),
                    TargetCt = Round6(targetCtMin),
                    RealCt = Round6(realCtHours),
                    AvailabilityRate = Round6(availability),
                    PerformanceRate = Round6(performance),
                    QualityRate = Round6(quality),
                    OEE = Round6(availability * performance * quality),
                    OPE = Round6(SafeDiv(stdWorkHours, runHours)),
                    AttainmentRate = Round6(SafeDiv(prod?.ClosedOrderCount ?? 0m, prod?.OrderCount ?? 0m)),
                    Uph = Round6(SafeDiv(realQty, planHours)),
                    Mtbf = Round6(SafeDiv(eq?.ProductiveHours ?? 0m, eq?.FailureCount ?? 0)),
                    Mttr = Round6(SafeDiv(failureHours, eq?.RepairCount ?? 0) * 60m)
                });
            }

            if (rows.Count > 0)
            {
                _DbContext.WorkCenterAgg.AddRange(rows);
                _DbContext.SaveChanges();
            }
        }

        #endregion

        #region Helpers

        private sealed class CubeGroup
        {
            public int DimYear { get; set; }
            public int? DimMonth { get; set; }
            public int? DimWeek { get; set; }
            public DateOnly? DimDay { get; set; }
            public int? DimWorkShift { get; set; }
            public int DimSite { get; set; }
            public int? DimArea { get; set; }
            public int? DimWorkCenter { get; set; }
            public int? DimWorkUnit { get; set; }
            public int? DimWorkGroup { get; set; }
            public int? DimMachine { get; set; }
            public Dictionary<string, decimal> Measures { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        }

        private static List<CubeGroup> BuildFactGroups(
            List<FactProd> factProds,
            List<FactEq> factEqs,
            List<FactLabor> factLabors,
            List<FactQuality> factQualities,
            bool needProd,
            bool needEq,
            bool needLabor,
            bool needQuality,
            TimeGranularity timeGran,
            SpaceGranularity spaceGran,
            int indicatorType)
        {
            // 统一展平为中间行，再按维度分组 SUM
            var rows = new List<(
                int StatsDate, int WorkShiftId,
                int SiteId, int AreaId, int WorkCenterId, int WorkUnitId,
                int EqId, int WorkGroupId,
                Dictionary<string, decimal> Measures)>();

            if (needProd)
            {
                foreach (var a in factProds)
                {
                    rows.Add((a.StatsDate, a.WorkShiftId, a.SiteId, a.AreaId, a.WorkCenterId, a.WorkUnitId,
                        a.EqId, 0, new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["FactProd.PlanQty"] = a.PlanQty,
                            ["FactProd.StdQty"] = a.StdQty,
                            ["FactProd.OutputQty"] = a.OutputQty,
                            ["FactProd.ReworkQty"] = a.ReworkQty,
                            ["FactProd.ScrapQty"] = a.ScrapQty,
                            ["FactProd.QualifiedQty"] = a.QualifiedQty,
                            ["FactProd.UnqualifiedQty"] = a.UnqualifiedQty,
                            ["FactProd.PlanHours"] = a.PlanHours,
                            ["FactProd.RunHours"] = a.RunHours,
                            ["FactProd.StdWorkHours"] = a.StdWorkHours,
                            ["FactProd.ClosedOrderCount"] = a.ClosedOrderCount,
                            ["FactProd.OrderCount"] = a.OrderCount,
                            ["FactProd.PlanWindowHours"] = a.PlanWindowHours,
                            ["FactProd.OnTimeRunHours"] = a.OnTimeRunHours
                        }));
                }
            }

            if (needEq)
            {
                foreach (var a in factEqs)
                {
                    rows.Add((a.StatsDate, a.WorkShiftId, a.SiteId, a.AreaId, a.WorkCenterId, a.WorkUnitId,
                        a.EqId, 0, new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["FactEq.ProductiveHours"] = a.ProductiveHours,
                            ["FactEq.StandbyHours"] = a.StandbyHours,
                            ["FactEq.UnscheduledDowntimeHours"] = a.UnscheduledDowntimeHours,
                            ["FactEq.EngineeringHours"] = a.EngineeringHours,
                            ["FactEq.ScheduledDowntimeHours"] = a.ScheduledDowntimeHours,
                            ["FactEq.NonScheduledTimeHours"] = a.NonScheduledTimeHours,
                            ["FactEq.TotalHours"] = a.TotalHours,
                            ["FactEq.FailureCount"] = a.FailureCount,
                            ["FactEq.RepairCount"] = a.RepairCount
                        }));
                }
            }

            if (needLabor)
            {
                foreach (var a in factLabors)
                {
                    rows.Add((a.StatsDate, a.WorkShiftId, a.SiteId, a.AreaId, a.WorkCenterId, a.WorkUnitId,
                        0, a.WorkGroupId, new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["FactLabor.PlanHeadCount"] = a.PlanHeadCount,
                            ["FactLabor.ActualHeadCount"] = a.ActualHeadCount,
                            ["FactLabor.PlanManHours"] = a.PlanManHours,
                            ["FactLabor.ActualManHours"] = a.ActualManHours,
                            ["FactLabor.OvertimeHours"] = a.OvertimeHours
                        }));
                }
            }

            if (needQuality)
            {
                foreach (var a in factQualities)
                {
                    rows.Add((a.StatsDate, a.WorkShiftId, a.SiteId, a.AreaId, a.WorkCenterId, 0,
                        0, 0, new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["FactQuality.FaiTotalCount"] = a.FaiTotalCount,
                            ["FactQuality.FaiQualifiedCount"] = a.FaiQualifiedCount,
                            ["FactQuality.ProcessTotalCount"] = a.ProcessTotalCount,
                            ["FactQuality.ProcessQualifiedCount"] = a.ProcessQualifiedCount
                        }));
                }
            }

            if (rows.Count == 0)
                return new List<CubeGroup>();

            var keepMachine = indicatorType == (int)IndicatorType.Machine && spaceGran == SpaceGranularity.WorkUnit;
            var keepWorkGroup = indicatorType == (int)IndicatorType.Labor && spaceGran == SpaceGranularity.Area;

            return rows
                .GroupBy(r =>
                {
                    var day = FromStatsDate(r.StatsDate);
                    int dimYear = day.Year;
                    int? dimMonth = null, dimWeek = null, dimWorkShift = null;
                    DateOnly? dimDay = null;

                    switch (timeGran)
                    {
                        case TimeGranularity.WorkShift:
                            dimMonth = day.Month;
                            dimWeek = ISOWeek.GetWeekOfYear(day.ToDateTime(TimeOnly.MinValue));
                            dimDay = day;
                            dimWorkShift = r.WorkShiftId;
                            break;
                        case TimeGranularity.Day:
                            dimMonth = day.Month;
                            dimWeek = ISOWeek.GetWeekOfYear(day.ToDateTime(TimeOnly.MinValue));
                            dimDay = day;
                            break;
                        case TimeGranularity.Week:
                            dimWeek = ISOWeek.GetWeekOfYear(day.ToDateTime(TimeOnly.MinValue));
                            dimYear = ISOWeek.GetYear(day.ToDateTime(TimeOnly.MinValue));
                            break;
                        case TimeGranularity.Month:
                            dimMonth = day.Month;
                            break;
                        case TimeGranularity.Year:
                            break;
                    }

                    int dimSite = r.SiteId;
                    int? dimArea = null, dimWorkCenter = null, dimWorkUnit = null;
                    switch (spaceGran)
                    {
                        case SpaceGranularity.WorkUnit:
                            dimArea = r.AreaId;
                            dimWorkCenter = r.WorkCenterId;
                            dimWorkUnit = r.WorkUnitId;
                            break;
                        case SpaceGranularity.WorkCenter:
                            dimArea = r.AreaId;
                            dimWorkCenter = r.WorkCenterId;
                            break;
                        case SpaceGranularity.Area:
                            dimArea = r.AreaId;
                            break;
                        case SpaceGranularity.Site:
                            break;
                    }

                    int? dimMachine = keepMachine ? r.EqId : null;
                    int? dimWorkGroup = keepWorkGroup && r.WorkGroupId != 0 ? r.WorkGroupId : null;

                    return (dimYear, dimMonth, dimWeek, dimDay, dimWorkShift,
                        dimSite, dimArea, dimWorkCenter, dimWorkUnit,
                        dimMachine, dimWorkGroup);
                })
                .Select(g =>
                {
                    var measures = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                    foreach (var row in g)
                    {
                        foreach (var kv in row.Measures)
                        {
                            measures.TryGetValue(kv.Key, out var cur);
                            measures[kv.Key] = cur + kv.Value;
                        }
                    }

                    return new CubeGroup
                    {
                        DimYear = g.Key.dimYear,
                        DimMonth = g.Key.dimMonth,
                        DimWeek = g.Key.dimWeek,
                        DimDay = g.Key.dimDay,
                        DimWorkShift = g.Key.dimWorkShift,
                        DimSite = g.Key.dimSite,
                        DimArea = g.Key.dimArea,
                        DimWorkCenter = g.Key.dimWorkCenter,
                        DimWorkUnit = g.Key.dimWorkUnit,
                        DimMachine = g.Key.dimMachine,
                        DimWorkGroup = g.Key.dimWorkGroup,
                        Measures = measures
                    };
                })
                .ToList();
        }

        private static IEnumerable<DateOnly> EachDay(DateOnly fromDate, DateOnly toDate)
        {
            for (var day = fromDate; day <= toDate; day = day.AddDays(1))
                yield return day;
        }

        private static decimal IntersectHours(DateTime start1, DateTime end1, DateTime start2, DateTime end2)
        {
            var start = start1 > start2 ? start1 : start2;
            var end = end1 < end2 ? end1 : end2;
            return end > start ? (decimal)(end - start).TotalHours : 0m;
        }

        private static List<(DateTime Start, DateTime End)> BuildRunIntervals(
            List<(int OpType, DateTime OpDateTime)> ops, DateTime openEnd)
        {
            var result = new List<(DateTime Start, DateTime End)>();
            DateTime? openStart = null;
            foreach (var op in ops)
            {
                if (op.OpType == (int)WorkOrderOpType.Start || op.OpType == (int)WorkOrderOpType.Resume)
                {
                    openStart ??= op.OpDateTime;
                }
                else if (op.OpType == (int)WorkOrderOpType.Suspend
                         || op.OpType == (int)WorkOrderOpType.Complete
                         || op.OpType == (int)WorkOrderOpType.Close)
                {
                    if (openStart.HasValue && op.OpDateTime > openStart.Value)
                    {
                        result.Add((openStart.Value, op.OpDateTime));
                        openStart = null;
                    }
                }
            }

            if (openStart.HasValue && openEnd > openStart.Value)
                result.Add((openStart.Value, openEnd));
            return result;
        }

        private static decimal SafeDiv(decimal numerator, decimal denominator)
            => denominator == 0 ? 0m : numerator / denominator;

        private static (DateTime Start, DateTime End) GetShiftWindowLocal(DateOnly day, WorkShift workShift)
        {
            if (workShift.IsCrossDay == 1)
            {
                return (
                    day.ToDateTime(workShift.StartTime),
                    day.AddDays(1).ToDateTime(workShift.EndTime));
            }

            return (
                day.ToDateTime(workShift.StartTime),
                day.ToDateTime(workShift.EndTime));
        }

        private static int ToStatsDate(DateOnly day) => day.Year * 10000 + day.Month * 100 + day.Day;

        private static DateOnly FromStatsDate(int statsDate)
        {
            var y = statsDate / 10000;
            var m = (statsDate / 100) % 100;
            var d = statsDate % 100;
            return new DateOnly(y, m, d);
        }

        private static decimal Round6(decimal v) => Math.Round(v, 6, MidpointRounding.AwayFromZero);

        #endregion

        #region Fact
        public QueryResult<FactEqDto> GetFactEqList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.FactEq
                            join b in _DbContext.Site on a.SiteId equals b.SiteId
                            join c in _DbContext.Area on a.AreaId equals c.AreaId
                            join d in _DbContext.WorkCenter on a.WorkCenterId equals d.WorkCenterId
                            join e in _DbContext.WorkShift on a.WorkShiftId equals e.WorkShiftId
                            join f in _DbContext.Eq on a.EqId equals f.EqId
                            join g in _DbContext.WorkUnit on a.WorkUnitId equals g.WorkUnitId
                            select new FactEqDto()
                            {
                                Id = a.Id,
                                SiteId = b.SiteId,
                                SiteName = b.SiteName,
                                AreaId = c.AreaId,
                                AreaName = c.AreaName,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterName = d.WorkCenterName,
                                EqId = a.EqId,
                                EqName = f.EqName,
                                WorkShiftId = a.WorkShiftId,
                                WorkShiftName = e.WorkShiftName,
                                WorkUnitId = a.WorkUnitId,
                                WorkUnitName = g.WorkUnitName,
                                EngineeringHours = a.EngineeringHours,
                                FailureCount = a.FailureCount,
                                NonScheduledTimeHours = a.NonScheduledTimeHours,
                                ProductiveHours = a.ProductiveHours,
                                RepairCount = a.RepairCount,
                                ScheduledDowntimeHours = a.ScheduledDowntimeHours,
                                StandbyHours = a.StandbyHours,
                                StatsDate = a.StatsDate,
                                TotalHours = a.TotalHours,
                                UnscheduledDowntimeHours = a.UnscheduledDowntimeHours
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex) { throw ex; }
        }

        public QueryResult<FactLaborDto> GetFactLaborList(QueryCondition queryCondition)
        {
            throw new NotImplementedException();
        }

        public QueryResult<FactProdDto> GetFactProdList(QueryCondition queryCondition)
        {
            throw new NotImplementedException();
        }

        public QueryResult<FactQualityDto> GetFactQualityList(QueryCondition queryCondition)
        {
            throw new NotImplementedException();
        }
        #endregion
    }
}
