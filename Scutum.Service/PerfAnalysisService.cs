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
                CreatedBy = entity.CreatedBy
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
                       CreatedByName = user != null ? user.UserName : string.Empty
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
            if (query.DimLabor.HasValue)
                q = q.Where(a => a.DimLabor == query.DimLabor.Value);
            if (query.DimInventory.HasValue)
                q = q.Where(a => a.DimInventory == query.DimInventory.Value);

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
                       DimLabor = a.DimLabor,
                       DimMachine = a.DimMachine,
                       DimInventory = a.DimInventory,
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

        public void AggregateFacts(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
                throw new BusinessException("结束日期不能早于开始日期。");

            AggregateFactEq(fromDate, toDate);
            AggregateFactProd(fromDate, toDate);
            AggregateFactLabor(fromDate, toDate);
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

                foreach (var timeGran in timeGrans)
                {
                    foreach (var spaceGran in spaceGrans)
                    {
                        // Labor 事实无 WorkUnit/WorkCenter 细粒度，跳过更细空间维
                        if (needLabor && !needEq && !needProd
                            && (spaceGran == SpaceGranularity.WorkUnit || spaceGran == SpaceGranularity.WorkCenter))
                            continue;

                        var groups = BuildFactGroups(
                            factProds, factEqs, factLabors,
                            needProd, needEq, needLabor,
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
                                DimLabor = g.DimLabor,
                                DimMachine = g.DimMachine,
                                DimInventory = g.DimInventory,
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
                            switch ((EqStatus)seg.EqRunningStatus)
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
                            RunHours = Round6(run),
                            FailureHours = Round6(fail),
                            IdleHours = Round6(idle),
                            SetupHours = Round6(setup),
                            PlanDowntimeHours = Round6(planDt),
                            OtherDowntimeHours = Round6(other),
                            TotalHours = Round6(planHours)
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
                                eq.DigitalEntityId,
                                wu.WorkUnitId,
                                wu.WorkCenterId,
                                area.AreaId,
                                area.SiteId
                            }).ToList();
            if (eqSpaces.Count == 0)
                return;

            var digitalIds = eqSpaces.Select(a => a.DigitalEntityId).Distinct().ToList();
            var cycleTags = _DbContext.DigitalEntityParamItem.AsNoTracking()
                .Include(a => a.Param)
                .Where(a => digitalIds.Contains(a.DigitalEntityId) && a.Param.ParamCode == "CycleCount")
                .ToList();

            var tagByDigital = cycleTags
                .GroupBy(a => a.DigitalEntityId)
                .ToDictionary(g => g.Key, g => g.First().TagId);

            var outputs = LoadCycleCountDeltas(
                tagByDigital.Values.Distinct().ToList(),
                fromDate.ToDateTime(TimeOnly.MinValue).AddDays(-1),
                toDate.ToDateTime(TimeOnly.MaxValue).AddDays(1));

            var activeStatus = (int)RcdStatus.Active;
            var inProcess = (int)WorkOrderStatus.InProcess;
            var workOrders = (from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                              where asgmt.RcdStatus == activeStatus
                              join wo in _DbContext.WorkOrder.AsNoTracking() on asgmt.WorkOrderId equals wo.WorkOrderId
                              where wo.WorkOrderStatus == inProcess
                                    || (wo.WorkOrderDate >= fromDate && wo.WorkOrderDate <= toDate)
                              select new
                              {
                                  asgmt.WorkCenterId,
                                  wo.ProductId,
                                  wo.Qty,
                                  wo.WorkOrderDate,
                                  wo.WorkOrderStatus,
                                  asgmt.RcdTimestamp
                              }).ToList();

            var factEqLookup = _DbContext.FactEq.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats)
                .ToList()
                .ToDictionary(
                    a => (a.StatsDate, a.WorkShiftId, a.EqId),
                    a => a.RunHours);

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
                        if (tagByDigital.TryGetValue(space.DigitalEntityId, out var tagId)
                            && outputs.TryGetValue(tagId, out var deltas))
                        {
                            foreach (var d in deltas)
                            {
                                if (d.LocalTime >= ws && d.LocalTime < we)
                                    outputQty += d.Delta;
                            }
                        }

                        var wo = workOrders
                            .Where(a => a.WorkCenterId == space.WorkCenterId)
                            .OrderByDescending(a => a.WorkOrderStatus == inProcess)
                            .ThenByDescending(a => a.RcdTimestamp)
                            .FirstOrDefault();

                        factEqLookup.TryGetValue((statsDate, shift.WorkShiftId, space.EqId), out var runHours);

                        rows.Add(new FactProd
                        {
                            StatsDate = statsDate,
                            WorkShiftId = shift.WorkShiftId,
                            SiteId = space.SiteId,
                            AreaId = space.AreaId,
                            WorkCenterId = space.WorkCenterId,
                            WorkUnitId = space.WorkUnitId,
                            EqId = space.EqId,
                            ProductId = wo?.ProductId ?? 0,
                            PlanQty = wo?.Qty ?? 0,
                            StdQty = 0,
                            OutputQty = Round6(outputQty),
                            ReworkQty = 0,
                            ScrapQty = 0,
                            QualifiedQty = Round6(outputQty),
                            UnqualifiedQty = 0,
                            PlanHours = Round6(planHours),
                            RunHours = Round6(runHours)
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
                    LaborId = 0,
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

        #endregion

        #region Helpers

        private sealed class TagDelta
        {
            public DateTime LocalTime { get; set; }
            public decimal Delta { get; set; }
        }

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
            public int? DimLabor { get; set; }
            public int? DimMachine { get; set; }
            public int? DimInventory { get; set; }
            public Dictionary<string, decimal> Measures { get; set; } = new(StringComparer.OrdinalIgnoreCase);
        }

        private static List<CubeGroup> BuildFactGroups(
            List<FactProd> factProds,
            List<FactEq> factEqs,
            List<FactLabor> factLabors,
            bool needProd,
            bool needEq,
            bool needLabor,
            TimeGranularity timeGran,
            SpaceGranularity spaceGran,
            int indicatorType)
        {
            // 统一展平为中间行，再按维度分组 SUM
            var rows = new List<(
                int StatsDate, int WorkShiftId,
                int SiteId, int AreaId, int WorkCenterId, int WorkUnitId,
                int EqId, int ProductId, int LaborId,
                Dictionary<string, decimal> Measures)>();

            if (needProd)
            {
                foreach (var a in factProds)
                {
                    rows.Add((a.StatsDate, a.WorkShiftId, a.SiteId, a.AreaId, a.WorkCenterId, a.WorkUnitId,
                        a.EqId, a.ProductId, 0, new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["FactProd.PlanQty"] = a.PlanQty,
                            ["FactProd.StdQty"] = a.StdQty,
                            ["FactProd.OutputQty"] = a.OutputQty,
                            ["FactProd.ReworkQty"] = a.ReworkQty,
                            ["FactProd.ScrapQty"] = a.ScrapQty,
                            ["FactProd.QualifiedQty"] = a.QualifiedQty,
                            ["FactProd.UnqualifiedQty"] = a.UnqualifiedQty,
                            ["FactProd.PlanHours"] = a.PlanHours,
                            ["FactProd.RunHours"] = a.RunHours
                        }));
                }
            }

            if (needEq)
            {
                foreach (var a in factEqs)
                {
                    rows.Add((a.StatsDate, a.WorkShiftId, a.SiteId, a.AreaId, a.WorkCenterId, a.WorkUnitId,
                        a.EqId, 0, 0, new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["FactEq.RunHours"] = a.RunHours,
                            ["FactEq.FailureHours"] = a.FailureHours,
                            ["FactEq.IdleHours"] = a.IdleHours,
                            ["FactEq.SetupHours"] = a.SetupHours,
                            ["FactEq.PlanDowntimeHours"] = a.PlanDowntimeHours,
                            ["FactEq.OtherDowntimeHours"] = a.OtherDowntimeHours,
                            ["FactEq.TotalHours"] = a.TotalHours
                        }));
                }
            }

            if (needLabor)
            {
                foreach (var a in factLabors)
                {
                    rows.Add((a.StatsDate, a.WorkShiftId, a.SiteId, a.AreaId, a.WorkCenterId, a.WorkUnitId,
                        0, 0, a.LaborId, new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["FactLabor.PlanHeadCount"] = a.PlanHeadCount,
                            ["FactLabor.ActualHeadCount"] = a.ActualHeadCount,
                            ["FactLabor.PlanManHours"] = a.PlanManHours,
                            ["FactLabor.ActualManHours"] = a.ActualManHours,
                            ["FactLabor.OvertimeHours"] = a.OvertimeHours
                        }));
                }
            }

            if (rows.Count == 0)
                return new List<CubeGroup>();

            var keepMachine = indicatorType == (int)IndicatorType.Machine && spaceGran == SpaceGranularity.WorkUnit;
            var keepInventory = indicatorType == (int)IndicatorType.Inventory && spaceGran == SpaceGranularity.WorkUnit;
            var keepLabor = indicatorType == (int)IndicatorType.Labor && spaceGran == SpaceGranularity.Area;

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
                    int? dimInventory = keepInventory ? r.ProductId : null;
                    int? dimLaborDim = keepLabor && r.LaborId != 0 ? r.LaborId : null;

                    return (dimYear, dimMonth, dimWeek, dimDay, dimWorkShift,
                        dimSite, dimArea, dimWorkCenter, dimWorkUnit,
                        dimMachine, dimInventory, dimLaborDim);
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
                        DimInventory = g.Key.dimInventory,
                        DimLabor = g.Key.dimLaborDim,
                        Measures = measures
                    };
                })
                .ToList();
        }

        private Dictionary<int, List<TagDelta>> LoadCycleCountDeltas(List<int> tagIds, DateTime localFrom, DateTime localTo)
        {
            var result = new Dictionary<int, List<TagDelta>>();
            if (tagIds == null || tagIds.Count == 0)
                return result;

            var start = localFrom.ToUniversalTime();
            var end = localTo.ToUniversalTime();
            var condition = "(" + string.Join(", ", tagIds) + ")";
            var sql = @"select
                            ""timestamp"",
                            tagid,
                            tagvalue,
                            lag(tagvalue) over (partition by tagid order by ""timestamp"") as pretagvalue
                        from ts_tag_orig
                        where tagid in " + condition + @"
                        and tagvalue <> '0'
                        and ""timestamp"" > {0}
                        and ""timestamp"" < {1}
                        order by ""timestamp""";

            List<TagValueDto> dataResults;
            try
            {
                dataResults = _DbContext.Database.SqlQueryRaw<TagValueDto>(sql, start, end).ToList();
            }
            catch
            {
                return result;
            }

            foreach (var row in dataResults)
            {
                if (row.pretagvalue == null)
                    continue;
                if (!int.TryParse(row.tagvalue, out var cur) || !int.TryParse(row.pretagvalue, out var prev))
                    continue;
                if (cur - prev <= 0)
                    continue;

                if (!result.TryGetValue(row.tagid, out var list))
                {
                    list = new List<TagDelta>();
                    result[row.tagid] = list;
                }

                list.Add(new TagDelta
                {
                    LocalTime = row.timestamp.ToLocalTime(),
                    Delta = cur - prev
                });
            }

            return result;
        }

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

        private class TagValueDto
        {
            public DateTime timestamp { get; set; }
            public int tagid { get; set; }
            public string tagvalue { get; set; }
            public string pretagvalue { get; set; }
        }

        #endregion
    }
}
