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
        private readonly IEqStatusTimelineService _EqStatusTimeline;

        public PerfAnalysisService(ScutumContext context, IHttpContextAccessor httpContext, IEqStatusTimelineService eqStatusTimeline)
        {
            _DbContext = context;
            _HttpContext = httpContext;
            _EqStatusTimeline = eqStatusTimeline;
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
            FillIndicatorScope(new[] { dto });
            return dto;
        }

        public QueryResult<IndicatorDto> GetIndicatorList(QueryCondition queryCondition)
        {
            var result = QueryIndicator().ToQueryResultByCondition(queryCondition);
            FillIndicatorTypeNames(result?.Collection);
            FillIndicatorScope(result?.Collection);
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

        private void FillIndicatorScope(IEnumerable<IndicatorDto> list)
        {
            if (list == null)
                return;
            var items = list.Where(a => a != null).ToList();
            if (items.Count == 0)
                return;

            var ids = items.Select(a => a.IndicatorId).Distinct().ToList();
            var timeMap = _DbContext.IndicatorTimeGranularity.AsNoTracking()
                .Where(a => ids.Contains(a.IndicatorId))
                .ToList()
                .GroupBy(a => a.IndicatorId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.TimeGranularity).Distinct().OrderBy(x => x).ToList());
            var areaRows = (from ia in _DbContext.IndicatorArea.AsNoTracking()
                            join ar in _DbContext.Area.AsNoTracking() on ia.AreaId equals ar.AreaId
                            where ids.Contains(ia.IndicatorId)
                            select new { ia.IndicatorId, ia.AreaId, ar.AreaName }).ToList();
            var areaMap = areaRows
                .GroupBy(a => a.IndicatorId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.AreaId).Select(x => (x.AreaId, x.AreaName)).ToList());

            foreach (var item in items)
            {
                item.TimeGranularities = timeMap.TryGetValue(item.IndicatorId, out var tgs)
                    ? tgs
                    : new List<int>();
                item.TimeGranularityNames = string.Join(",", item.TimeGranularities
                    .Where(v => Enum.IsDefined(typeof(TimeGranularity), v))
                    .Select(v => ((TimeGranularity)v).ToString()));
                if (areaMap.TryGetValue(item.IndicatorId, out var areas))
                {
                    item.AreaIds = areas.Select(a => a.AreaId).ToList();
                    item.AreaCount = areas.Count;
                    item.AreaNames = string.Join(",", areas.Select(a => a.AreaName));
                }
                else
                {
                    item.AreaIds = new List<int>();
                    item.AreaCount = 0;
                    item.AreaNames = string.Empty;
                }
            }
        }

        private void FillIndicatorDefScope(IEnumerable<IndicatorDefDto> list)
        {
            if (list == null)
                return;
            var items = list.Where(a => a != null).ToList();
            if (items.Count == 0)
                return;

            var ids = items.Select(a => a.IndicatorId).Distinct().ToList();
            var timeMap = _DbContext.IndicatorTimeGranularity.AsNoTracking()
                .Where(a => ids.Contains(a.IndicatorId))
                .ToList()
                .GroupBy(a => a.IndicatorId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.TimeGranularity).Distinct().OrderBy(x => x).ToList());
            var areaRows = (from ia in _DbContext.IndicatorArea.AsNoTracking()
                            join ar in _DbContext.Area.AsNoTracking() on ia.AreaId equals ar.AreaId
                            where ids.Contains(ia.IndicatorId)
                            select new { ia.IndicatorId, ia.AreaId, ar.AreaName }).ToList();
            var areaMap = areaRows
                .GroupBy(a => a.IndicatorId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.AreaId).Select(x => (x.AreaId, x.AreaName)).ToList());

            foreach (var item in items)
            {
                item.TimeGranularities = timeMap.TryGetValue(item.IndicatorId, out var tgs)
                    ? tgs
                    : new List<int>();
                item.TimeGranularityNames = string.Join(",", item.TimeGranularities
                    .Where(v => Enum.IsDefined(typeof(TimeGranularity), v))
                    .Select(v => ((TimeGranularity)v).ToString()));
                if (areaMap.TryGetValue(item.IndicatorId, out var areas))
                {
                    item.AreaIds = areas.Select(a => a.AreaId).ToList();
                    item.AreaCount = areas.Count;
                    item.AreaNames = string.Join(",", areas.Select(a => a.AreaName));
                }
                else
                {
                    item.AreaIds = new List<int>();
                    item.AreaCount = 0;
                    item.AreaNames = string.Empty;
                }
            }
        }

        private void ReplaceIndicatorScope(int indicatorId, List<int> timeGranularities, List<int> areaIds)
        {
            var times = (timeGranularities ?? new List<int>()).Distinct().ToList();
            var areas = (areaIds ?? new List<int>()).Distinct().ToList();

            foreach (var tg in times)
            {
                if (!Enum.IsDefined(typeof(TimeGranularity), tg))
                    throw new BusinessException("时间粒度无效，请检查。");
            }

            if (areas.Count > 0)
            {
                var existCount = _DbContext.Area.Count(a => areas.Contains(a.AreaId));
                if (existCount != areas.Count)
                    throw new BusinessException("适用区域不存在，请检查。");
            }

            var oldTimes = _DbContext.IndicatorTimeGranularity.Where(a => a.IndicatorId == indicatorId).ToList();
            if (oldTimes.Count > 0)
                _DbContext.IndicatorTimeGranularity.RemoveRange(oldTimes);

            var oldAreas = _DbContext.IndicatorArea.Where(a => a.IndicatorId == indicatorId).ToList();
            if (oldAreas.Count > 0)
                _DbContext.IndicatorArea.RemoveRange(oldAreas);

            foreach (var tg in times)
            {
                _DbContext.IndicatorTimeGranularity.Add(new IndicatorTimeGranularity
                {
                    IndicatorId = indicatorId,
                    TimeGranularity = tg
                });
            }

            foreach (var areaId in areas)
            {
                _DbContext.IndicatorArea.Add(new IndicatorArea
                {
                    IndicatorId = indicatorId,
                    AreaId = areaId
                });
            }
        }

        #endregion

        #region IndicatorDef

        public void CreateIndicatorDef(IndicatorDefDto entity)
        {
            ValidateIndicatorDef(entity, null);
            ReplaceIndicatorScope(entity.IndicatorId, entity.TimeGranularities, entity.AreaIds);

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
                Memo = entity.Memo ?? "",
                Description = entity.Description ?? ""
            });
            _DbContext.SaveChanges();
        }

        public void UpdateIndicatorDef(IndicatorDefDto entity)
        {
            var model = _DbContext.IndicatorDef.Find(entity.Id)
                ?? throw new BusinessException("当前指标定义不存在，请检查。");

            ValidateIndicatorDef(entity, entity.Id);
            ReplaceIndicatorScope(entity.IndicatorId, entity.TimeGranularities, entity.AreaIds);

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
            model.Description = entity.Description ?? "";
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
            var dto = QueryIndicatorDef().Where(a => a.Id == id).FirstOrDefault()
                ?? throw new BusinessException("当前指标定义不存在，请检查。");
            FillIndicatorDefScope(new[] { dto });
            return dto;
        }

        public QueryResult<IndicatorDefDto> GetIndicatorDefList(QueryCondition queryCondition)
        {
            var result = QueryIndicatorDef().ToQueryResultByCondition(queryCondition);
            FillIndicatorDefScope(result?.Collection);
            return result;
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
                       Memo = a.Memo,
                       Description = a.Description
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

            List<IndicatorCubeDto> list;
            if (query.BeginDate.HasValue || query.EndDate.HasValue)
            {
                var begin = query.BeginDate.HasValue ? DateOnly.FromDateTime(query.BeginDate.Value) : DateOnly.MinValue;
                var end = query.EndDate.HasValue ? DateOnly.FromDateTime(query.EndDate.Value) : DateOnly.MaxValue;
                var weekKeys = BuildIsoWeekKeys(begin, end);
                var monthKeys = BuildYearMonthKeys(begin, end);
                // SQL 先按日或年粗筛，再按周/月键精筛
                q = q.Where(a =>
                    (a.DimDay != null && a.DimDay >= begin && a.DimDay <= end) ||
                    (a.DimDay == null && a.DimYear >= begin.Year && a.DimYear <= end.Year));
                list = q.OrderBy(a => a.IndicatorId)
                    .ThenBy(a => a.TimeGranularity)
                    .ThenBy(a => a.SpaceGranularity)
                    .ThenBy(a => a.DimYear)
                    .ThenBy(a => a.DimMonth)
                    .ThenBy(a => a.DimDay)
                    .ToList()
                    .Where(a =>
                        (a.DimDay != null && a.DimDay >= begin && a.DimDay <= end)
                        || (a.DimDay == null && a.DimWeek != null && weekKeys.Contains((a.DimYear, a.DimWeek.Value)))
                        || (a.DimDay == null && a.DimWeek == null && a.DimMonth != null && monthKeys.Contains((a.DimYear, a.DimMonth.Value)))
                        || (a.DimDay == null && a.DimWeek == null && a.DimMonth == null && a.DimYear >= begin.Year && a.DimYear <= end.Year))
                    .ToList();
            }
            else
            {
                list = q.OrderBy(a => a.IndicatorId)
                    .ThenBy(a => a.TimeGranularity)
                    .ThenBy(a => a.SpaceGranularity)
                    .ThenBy(a => a.DimYear)
                    .ThenBy(a => a.DimMonth)
                    .ThenBy(a => a.DimDay)
                    .ToList();
            }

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

        public void RebuildEqStatusAndFact(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
                throw new BusinessException("结束日期不能早于开始日期。");

            _EqStatusTimeline.RebuildRange(fromDate, toDate);
            using var tx = _DbContext.Database.BeginTransaction();
            try
            {
                AggregateFactEq(fromDate, toDate);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void AggregateFacts(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
                throw new BusinessException("结束日期不能早于开始日期。");

            // 先删后写必须在同一事务内，避免中途失败导致 Fact* 空窗
            using var tx = _DbContext.Database.BeginTransaction();
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                if (fromDate <= today)
                    _EqStatusTimeline.RebuildRange(fromDate, toDate);
                AggregateFactEq(fromDate, toDate);
                AggregateFactProd(fromDate, toDate);
                AggregateFactLabor(fromDate, toDate);
                AggregateFactQuality(fromDate, toDate);
                AggregateWorkCenterAgg(fromDate, toDate);
                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void AggregateIndicatorCube(DateOnly fromDate, DateOnly toDate)
        {
            if (toDate < fromDate)
                throw new BusinessException("结束日期不能早于开始日期。");

            // 短窗口（定时任务昨天~今天）不重算年：否则会把 Fact/工单事件拖到年初，
            // BuildProdOrderEvents = 天×班次×工单 扫全年，跑不完就永远不落库。
            var spanDays = toDate.DayNumber - fromDate.DayNumber;
            var includeYear = spanDays >= 90 || fromDate <= new DateOnly(fromDate.Year, 1, 1);

            // 周/月按完整周期扩 Fact；仅在显式重算年时才扩到年初
            var factFrom = MinDate(StartOfIsoWeek(fromDate), new DateOnly(fromDate.Year, fromDate.Month, 1));
            if (includeYear)
                factFrom = MinDate(factFrom, new DateOnly(fromDate.Year, 1, 1));
            var factTo = toDate;
            var fromStats = ToStatsDate(factFrom);
            var toStats = ToStatsDate(factTo);
            var now = DateTime.Now;

            var weekKeys = BuildIsoWeekKeys(fromDate, toDate);
            var monthKeys = BuildYearMonthKeys(fromDate, toDate);
            var yearKeys = includeYear
                ? Enumerable.Range(fromDate.Year, toDate.Year - fromDate.Year + 1).ToHashSet()
                : new HashSet<int>();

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

            var timeGranList = new List<TimeGranularity>
            {
                TimeGranularity.WorkShift,
                TimeGranularity.Day,
                TimeGranularity.Week,
                TimeGranularity.Month
            };
            if (includeYear)
                timeGranList.Add(TimeGranularity.Year);
            var timeGrans = timeGranList.ToArray();
            // 空间维最细到 WorkCenter；单机类 KPI 归并到设备所属 WorkCenter
            var spaceGrans = new[]
            {
                SpaceGranularity.WorkCenter,
                SpaceGranularity.Area,
                SpaceGranularity.Site
            };

            var indicatorIds = defs.Select(a => a.Def.IndicatorId).Distinct().ToList();
            var enabledTimeMap = _DbContext.IndicatorTimeGranularity.AsNoTracking()
                .Where(a => indicatorIds.Contains(a.IndicatorId))
                .ToList()
                .GroupBy(a => a.IndicatorId)
                .ToDictionary(g => g.Key, g => g.Select(x => (TimeGranularity)x.TimeGranularity).ToHashSet());
            var enabledAreaMap = _DbContext.IndicatorArea.AsNoTracking()
                .Where(a => indicatorIds.Contains(a.IndicatorId))
                .ToList()
                .GroupBy(a => a.IndicatorId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.AreaId).ToHashSet());

            var oldCubes = _DbContext.IndicatorCube
                .Where(a => indicatorIds.Contains(a.IndicatorId)
                            && a.DimDay != null
                            && a.DimDay >= fromDate
                            && a.DimDay <= toDate)
                .ToList();
            // 粗粒度只删「与请求区间相交」的周/月/年，避免误删同年其它完整周期
            var yearList = includeYear
                ? yearKeys.ToList()
                : monthKeys.Select(a => a.Year).Union(weekKeys.Select(a => a.Year)).Distinct().ToList();
            var oldCoarse = _DbContext.IndicatorCube
                .Where(a => indicatorIds.Contains(a.IndicatorId)
                            && a.DimDay == null
                            && yearList.Contains(a.DimYear))
                .AsEnumerable()
                .Where(a =>
                    (a.DimWeek != null && weekKeys.Contains((a.DimYear, a.DimWeek.Value)))
                    || (a.DimWeek == null && a.DimMonth != null && monthKeys.Contains((a.DimYear, a.DimMonth.Value)))
                    || (includeYear && a.DimWeek == null && a.DimMonth == null && yearKeys.Contains(a.DimYear)))
                .ToList();
            _DbContext.IndicatorCube.RemoveRange(oldCubes);
            _DbContext.IndicatorCube.RemoveRange(oldCoarse);
            _DbContext.SaveChanges();

            var calcAt = DateTime.Now;
            var toInsert = new List<IndicatorCube>();

            // 先解析字段：仅 ProdAchv 等需要工单去重事件时才扫 OpRcd
            var parsedDefs = new List<(
                IndicatorDef Def,
                int IndicatorType,
                HashSet<string> Fields,
                bool NeedProd,
                bool NeedEq,
                bool NeedLabor,
                bool NeedQuality,
                bool NeedOrderEvents,
                HashSet<TimeGranularity> EnabledTimes,
                HashSet<int> EnabledAreas,
                string AreaCacheKey)>();
            var anyOrderEvents = false;
            foreach (var item in defs)
            {
                if (!enabledTimeMap.TryGetValue(item.Def.IndicatorId, out var enabledTimes) || enabledTimes.Count == 0)
                    continue;
                if (!enabledAreaMap.TryGetValue(item.Def.IndicatorId, out var enabledAreas) || enabledAreas.Count == 0)
                    continue;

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
                var needOrderEvents = fields.Contains("FactProd.OrderCount") || fields.Contains("FactProd.ClosedOrderCount");
                if (needOrderEvents)
                    anyOrderEvents = true;
                var areaCacheKey = string.Join(",", enabledAreas.OrderBy(x => x));
                parsedDefs.Add((item.Def, item.Ind.IndicatorType, fields, needProd, needEq, needLabor, needQuality, needOrderEvents, enabledTimes, enabledAreas, areaCacheKey));
            }

            var prodOrderEvents = new List<ProdOrderEvent>();
            if (anyOrderEvents)
            {
                var shiftsForEvents = _DbContext.WorkShift.AsNoTracking().ToList();
                if (shiftsForEvents.Count > 0)
                    prodOrderEvents = BuildProdOrderEvents(LoadFactProdContext(factFrom, factTo), shiftsForEvents, factFrom, factTo);
            }

            // 相同 Fact 组合 + 粒度 + Area 白名单只建一次分组
            var groupCache = new Dictionary<(bool NeedProd, bool NeedEq, bool NeedLabor, bool NeedQuality, bool NeedOrderEvents, TimeGranularity Time, SpaceGranularity Space, int IndicatorType, string AreaKey), List<CubeGroup>>();

            foreach (var parsed in parsedDefs)
            {
                var scopedProds = factProds.Where(a => parsed.EnabledAreas.Contains(a.AreaId)).ToList();
                var scopedEqs = factEqs.Where(a => parsed.EnabledAreas.Contains(a.AreaId)).ToList();
                var scopedLabors = factLabors.Where(a => parsed.EnabledAreas.Contains(a.AreaId)).ToList();
                var scopedQualities = factQualities.Where(a => parsed.EnabledAreas.Contains(a.AreaId)).ToList();
                var scopedEvents = parsed.NeedOrderEvents
                    ? prodOrderEvents.Where(a => parsed.EnabledAreas.Contains(a.AreaId)).ToList()
                    : new List<ProdOrderEvent>();

                foreach (var timeGran in timeGrans)
                {
                    if (!parsed.EnabledTimes.Contains(timeGran))
                        continue;

                    foreach (var spaceGran in spaceGrans)
                    {
                        // Labor 事实无 WorkCenter 细粒度，跳过
                        if (parsed.NeedLabor && !parsed.NeedEq && !parsed.NeedProd && !parsed.NeedQuality
                            && spaceGran == SpaceGranularity.WorkCenter)
                            continue;

                        var cacheKey = (parsed.NeedProd, parsed.NeedEq, parsed.NeedLabor, parsed.NeedQuality, parsed.NeedOrderEvents, timeGran, spaceGran, parsed.IndicatorType, parsed.AreaCacheKey);
                        if (!groupCache.TryGetValue(cacheKey, out var groups))
                        {
                            groups = BuildFactGroups(
                                scopedProds, scopedEqs, scopedLabors, scopedQualities,
                                scopedEvents,
                                parsed.NeedProd, parsed.NeedEq, parsed.NeedLabor, parsed.NeedQuality,
                                timeGran, spaceGran,
                                parsed.IndicatorType);
                            groupCache[cacheKey] = groups;
                        }

                        foreach (var g in groups)
                        {
                            if (!ShouldWriteCubeGroup(timeGran, g, fromDate, toDate, weekKeys, monthKeys, yearKeys))
                                continue;

                            // WorkCenter/Area 再保险；Site 已在事实过滤后汇总
                            if (spaceGran != SpaceGranularity.Site
                                && g.DimArea.HasValue
                                && !parsed.EnabledAreas.Contains(g.DimArea.Value))
                                continue;

                            var values = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                            foreach (var field in parsed.Fields)
                                values[field] = g.Measures.TryGetValue(field, out var v) ? v : 0m;

                            var value = IndicatorExprEngine.Evaluate(parsed.Def.IndicatorExpr, values);
                            toInsert.Add(new IndicatorCube
                            {
                                IndicatorId = parsed.Def.IndicatorId,
                                IndicatorVersion = parsed.Def.IndicatorVersion,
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

            // 每个工作单元一台设备：优先主机，否则取 EqUnitAsgmt.Id 最小的一台
            var pickedAsgmtIds = _DbContext.EqUnitAsgmt.AsNoTracking()
                .ToList()
                .GroupBy(a => a.WorkUnitId)
                .Select(g => EqStatusTimelineService.PickByHostThenId(g.ToList(), a => a.Id, a => a.IsHost))
                .Where(a => a != null)
                .Select(a => a.Id)
                .ToList();
            if (pickedAsgmtIds.Count == 0)
                return;

            var eqSpaces = (from asgmt in _DbContext.EqUnitAsgmt.AsNoTracking()
                            where pickedAsgmtIds.Contains(asgmt.Id)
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

            // RepairCount：班次内完工维修单；FailureCount：班次内故障状态段次数（与停机工时同源）
            var repairOrders = (
                from o in _DbContext.EqRepairOrder.AsNoTracking()
                join r in _DbContext.EqRepairReq.AsNoTracking() on o.EqRepairReqId equals r.EqRepairReqId
                where eqIds.Contains(r.EqId)
                      && o.CompletedAt != null
                      && o.CompletedAt >= statusFrom
                      && o.CompletedAt <= statusTo
                select new { r.EqId, CompletedAt = o.CompletedAt.Value }
            ).ToList();

            var nowLocal = GetNowLocal();
            var rows = new List<FactEq>();
            for (var day = fromDate; day <= toDate; day = day.AddDays(1))
            {
                foreach (var shift in shifts)
                {
                    var (ws, we) = GetShiftWindowLocal(day, shift);
                    // 未开始的班次不落库（如今天夜班尚未到）
                    if (ws > nowLocal)
                        continue;

                    var planHours = (decimal)(we - ws).TotalHours;
                    var statsDate = ToStatsDate(day);

                    foreach (var space in eqSpaces)
                    {
                        var segments = statusRows.Where(a =>
                            a.EqId == space.EqId &&
                            a.PeriodBeginDt < we &&
                            a.PeriodEndDt > ws).ToList();

                        decimal run = 0, fail = 0, idle = 0, setup = 0, planDt = 0, other = 0;
                        var failureBouts = 0;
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
                                    failureBouts++;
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
                            FailureCount = failureBouts,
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

            var ctx = LoadFactProdContext(fromDate, toDate);
            if (ctx.WcSpaces.Count == 0)
                return;

            var factEqLookup = _DbContext.FactEq.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats)
                .ToList()
                .ToDictionary(
                    a => (a.StatsDate, a.WorkShiftId, a.EqId),
                    a => a.ProductiveHours);

            var nowLocal = GetNowLocal();
            var rows = new List<FactProd>();
            for (var day = fromDate; day <= toDate; day = day.AddDays(1))
            {
                foreach (var shift in shifts)
                {
                    var (ws, we) = GetShiftWindowLocal(day, shift);
                    // 未开始的班次不落库（如今天夜班尚未到）
                    if (ws > nowLocal)
                        continue;

                    var planHours = (decimal)(we - ws).TotalHours;
                    var statsDate = ToStatsDate(day);

                    foreach (var space in ctx.WcSpaces)
                    {
                        decimal outputQty = 0;
                        decimal badQty = 0;
                        decimal stdWorkHours = 0;
                        decimal closedOrderCount = 0;
                        decimal orderCount = 0;
                        decimal planWindowHours = 0;
                        decimal onTimeRunHours = 0;
                        var hasOpRcd = false;

                        foreach (var c in ctx.CpltOrders)
                        {
                            if (c.WorkCenterId != space.WorkCenterId)
                                continue;
                            if (c.CreatedAt < ws || c.CreatedAt >= we)
                                continue;
                            outputQty += c.Qty;
                            badQty += c.BadQty;
                            if (c.OperationId.HasValue
                                && ctx.StandardTimeByOp.TryGetValue(c.OperationId.Value, out var stdSec)
                                && stdSec > 0)
                                stdWorkHours += c.Qty * stdSec / 3600m;
                        }

                        foreach (var order in ctx.WorkOrders.Where(a => a.WorkCenterId == space.WorkCenterId))
                        {
                            planWindowHours += IntersectHours(ws, we, order.PlanStartAt, order.PlanEndAt);

                            if (TryGetFinishAt(order, ctx, out var finishAt)
                                && finishAt >= ws
                                && finishAt < we)
                                closedOrderCount += 1;

                            if (!ctx.OpRcdByWo.TryGetValue(order.WorkOrderId, out var ops) || ops.Count == 0)
                                continue;

                            hasOpRcd = true;
                            var ranInShift = false;
                            foreach (var (runStart, runEnd) in BuildRunIntervals(ops, we))
                            {
                                if (IntersectHours(ws, we, runStart, runEnd) > 0)
                                    ranInShift = true;

                                var start = runStart > order.PlanStartAt ? runStart : order.PlanStartAt;
                                var end = runEnd < order.PlanEndAt ? runEnd : order.PlanEndAt;
                                onTimeRunHours += IntersectHours(ws, we, start, end);
                            }

                            if (ranInShift)
                                orderCount += 1;
                        }

                        if (!hasOpRcd)
                            onTimeRunHours = 0m;

                        decimal runHours = 0;
                        if (space.EqId > 0)
                            factEqLookup.TryGetValue((statsDate, shift.WorkShiftId, space.EqId), out runHours);

                        if (onTimeRunHours == 0 && planWindowHours > 0 && runHours > 0
                            && !ctx.WorkOrders.Any(a => a.WorkCenterId == space.WorkCenterId && ctx.OpRcdByWo.ContainsKey(a.WorkOrderId)))
                            onTimeRunHours = Math.Min(runHours, planWindowHours);

                        rows.Add(new FactProd
                        {
                            StatsDate = statsDate,
                            WorkShiftId = shift.WorkShiftId,
                            SiteId = space.SiteId,
                            AreaId = space.AreaId,
                            WorkCenterId = space.WorkCenterId,
                            WorkUnitId = 0,
                            WorkOrderId = 0,
                            EqId = 0,
                            PlanQty = 0,
                            StdQty = 0,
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

            var nowLocal = GetNowLocal();
            var rows = new List<FactLabor>();
            foreach (var sch in schedules)
            {
                if (!shifts.TryGetValue(sch.WorkShiftId, out var shift))
                    continue;

                var (ws, we) = GetShiftWindowLocal(sch.ScheduleDate, shift);
                // 未开始的班次不落库（如今天夜班尚未到）
                if (ws > nowLocal)
                    continue;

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

            // 单据：已判定/已审核；类型：首件检/巡检；合格：InspResult==Qualified(1)
            // FQC 终检：ControlPlanStage=FQC + InspType=FullInspection，按 Qty/QualifiedQty/缺陷明细数量汇总
            var statusJudge = (int)InspOrderStatus.Judge;
            var statusReview = (int)InspOrderStatus.Review;
            var firstArticle = (int)InspType.FirstArticleInspection;
            var patrol = (int)InspType.PatrolInspection;
            var fqcStage = (int)SipType.FQC;
            var fullInspection = (int)InspType.FullInspection;
            var qualified = (int)InspOrderResult.Qualified;
            var inspectionFrom = fromDate.ToDateTime(TimeOnly.MinValue).AddDays(-1);
            var inspectionTo = toDate.ToDateTime(TimeOnly.MaxValue).AddDays(1);

            var orders = _DbContext.InspOrder.AsNoTracking()
                .Where(o => (o.InspOrderStatus == statusJudge || o.InspOrderStatus == statusReview)
                            && (o.InspType == firstArticle || o.InspType == patrol)
                            && ((o.ReviewedAt ?? o.JudgedAt) != null)
                            && (o.ReviewedAt ?? o.JudgedAt) >= inspectionFrom
                            && (o.ReviewedAt ?? o.JudgedAt) <= inspectionTo)
                .Select(o => new
                {
                    o.InspOrderId,
                    o.SourceType,
                    o.SourceId,
                    o.InspType,
                    o.InspResult,
                    EventAt = (o.ReviewedAt ?? o.JudgedAt).Value
                })
                .ToList();

            var fqcOrders = _DbContext.InspOrder.AsNoTracking()
                .Where(o => (o.InspOrderStatus == statusJudge || o.InspOrderStatus == statusReview)
                            && o.ControlPlanStage == fqcStage
                            && o.InspType == fullInspection
                            && ((o.ReviewedAt ?? o.JudgedAt) != null)
                            && (o.ReviewedAt ?? o.JudgedAt) >= inspectionFrom
                            && (o.ReviewedAt ?? o.JudgedAt) <= inspectionTo)
                .Select(o => new
                {
                    o.InspOrderId,
                    o.SourceType,
                    o.SourceId,
                    o.Qty,
                    o.QualifiedQty,
                    EventAt = (o.ReviewedAt ?? o.JudgedAt).Value
                })
                .ToList();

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

            // FQC：ProdCpltOrder → MfgOrder → WorkOrder → WorkOrderCenterAsgmt（取最新有效工作中心）
            var pcoIds = fqcOrders.Where(a => a.SourceType == "ProdCpltOrder").Select(a => a.SourceId).Distinct().ToList();
            var pcoWc = new Dictionary<int, int>();
            if (pcoIds.Count > 0)
            {
                var pcoMfg = _DbContext.ProdCpltOrder.AsNoTracking()
                    .Where(a => pcoIds.Contains(a.ProdCpltOrderId))
                    .Select(a => new { a.ProdCpltOrderId, a.MfgOrderId })
                    .ToList();
                var pcoMfgIds = pcoMfg.Select(a => a.MfgOrderId).Distinct().ToList();
                var pcoMfgWc = new Dictionary<int, int>();
                if (pcoMfgIds.Count > 0)
                {
                    var child = (from wo in _DbContext.WorkOrder.AsNoTracking()
                                 where pcoMfgIds.Contains(wo.MfgOrderId)
                                 join asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                                     on wo.WorkOrderId equals asgmt.WorkOrderId
                                 where asgmt.RcdStatus == activeStatus
                                 select new { wo.MfgOrderId, asgmt.WorkCenterId, asgmt.RcdTimestamp })
                        .ToList();
                    pcoMfgWc = child
                        .GroupBy(a => a.MfgOrderId)
                        .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.RcdTimestamp).First().WorkCenterId);
                }
                foreach (var p in pcoMfg)
                {
                    if (pcoMfgWc.TryGetValue(p.MfgOrderId, out var wcId))
                        pcoWc[p.ProdCpltOrderId] = wcId;
                }
            }

            var fqcOrderIds = fqcOrders.Select(a => a.InspOrderId).ToList();
            var defectByOrder = fqcOrderIds.Count == 0
                ? new Dictionary<int, decimal>()
                : _DbContext.InspOrderDefectDetail.AsNoTracking()
                    .Where(d => fqcOrderIds.Contains(d.InspOrderId))
                    .GroupBy(d => d.InspOrderId)
                    .Select(g => new { InspOrderId = g.Key, Qty = g.Sum(x => x.Quantity) })
                    .ToList()
                    .ToDictionary(a => a.InspOrderId, a => a.Qty);

            var acc = new Dictionary<(int StatsDate, int WorkShiftId, int WorkCenterId), FactQuality>();

            bool TryResolveShift(DateTime eventAt, out WorkShift hitShift, out DateOnly hitDay)
            {
                hitShift = null;
                hitDay = default;
                foreach (var day in EachDay(fromDate, toDate))
                {
                    foreach (var shift in shifts)
                    {
                        var (ws, we) = GetShiftWindowLocal(day, shift);
                        if (eventAt >= ws && eventAt < we)
                        {
                            hitShift = shift;
                            hitDay = day;
                            return true;
                        }
                    }
                }
                return false;
            }

            FactQuality GetOrCreateRow(int statsDate, WorkShift shift, int workCenterId, int siteId, int areaId)
            {
                var key = (statsDate, shift.WorkShiftId, workCenterId);
                if (!acc.TryGetValue(key, out var row))
                {
                    row = new FactQuality
                    {
                        StatsDate = statsDate,
                        WorkShiftId = shift.WorkShiftId,
                        SiteId = siteId,
                        AreaId = areaId,
                        WorkCenterId = workCenterId
                    };
                    acc[key] = row;
                }
                return row;
            }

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

                if (!TryResolveShift(order.EventAt, out var hitShift, out var hitDay))
                    continue;

                // 按 InspOrder 计 1 笔；InspResult==1 合格，其余均不合格
                const decimal total = 1m;
                var pass = order.InspResult == qualified ? 1m : 0m;

                var row = GetOrCreateRow(ToStatsDate(hitDay), hitShift, workCenterId, space.SiteId, space.AreaId);

                if (order.InspType == firstArticle)
                {
                    row.FaiTotalCount += total;
                    row.FaiQualifiedCount += pass;
                }
                else
                {
                    // 巡检 → Process*
                    row.ProcessTotalCount += total;
                    row.ProcessQualifiedCount += pass;
                }
            }

            foreach (var order in fqcOrders)
            {
                if (order.SourceType != "ProdCpltOrder")
                    continue;
                if (!pcoWc.TryGetValue(order.SourceId, out var workCenterId))
                    continue;

                var space = wcSpaces.FirstOrDefault(a => a.WorkCenterId == workCenterId);
                if (space == null)
                    continue;

                if (!TryResolveShift(order.EventAt, out var hitShift, out var hitDay))
                    continue;

                var row = GetOrCreateRow(ToStatsDate(hitDay), hitShift, workCenterId, space.SiteId, space.AreaId);
                row.FinalTotalQty += order.Qty;
                row.FinalQualifiedQty += order.QualifiedQty;
                if (defectByOrder.TryGetValue(order.InspOrderId, out var defectQty))
                    row.FinalDefectQty += defectQty;
            }

            if (acc.Count > 0)
            {
                _DbContext.FactQuality.AddRange(acc.Values.Select(a =>
                {
                    a.FaiTotalCount = Round6(a.FaiTotalCount);
                    a.FaiQualifiedCount = Round6(a.FaiQualifiedCount);
                    a.ProcessTotalCount = Round6(a.ProcessTotalCount);
                    a.ProcessQualifiedCount = Round6(a.ProcessQualifiedCount);
                    a.FinalTotalQty = Round6(a.FinalTotalQty);
                    a.FinalQualifiedQty = Round6(a.FinalQualifiedQty);
                    a.FinalDefectQty = Round6(a.FinalDefectQty);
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

            var shifts = _DbContext.WorkShift.AsNoTracking().ToList();
            var prodOrderEvents = shifts.Count == 0
                ? new List<ProdOrderEvent>()
                : BuildProdOrderEvents(LoadFactProdContext(fromDate, toDate), shifts, fromDate, toDate);

            var orderCountByWcDay = prodOrderEvents
                .Where(a => a.RanInShift)
                .GroupBy(a => (a.WorkCenterId, a.StatsDate))
                .ToDictionary(g => g.Key, g => (decimal)g.Select(x => x.WorkOrderId).Distinct().Count());
            var closedCountByWcDay = prodOrderEvents
                .Where(a => a.ClosedInShift)
                .GroupBy(a => (a.WorkCenterId, a.StatsDate))
                .ToDictionary(g => g.Key, g => (decimal)g.Select(x => x.WorkOrderId).Distinct().Count());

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
                    OrderCount = orderCountByWcDay.TryGetValue(g.Key, out var oc) ? oc : 0m,
                    ClosedOrderCount = closedCountByWcDay.TryGetValue(g.Key, out var cc) ? cc : 0m
                });
            var eqByWc = _DbContext.FactEq.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats)
                .ToList()
                .GroupBy(a => (a.WorkCenterId, a.StatsDate))
                .ToDictionary(g => g.Key, g => new
                {
                    TotalHours = g.Sum(x => x.TotalHours),
                    FailureHours = g.Sum(x => x.UnscheduledDowntimeHours),
                    NonScheduledHours = g.Sum(x => x.NonScheduledTimeHours),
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
                var nonScheduledHours = eq?.NonScheduledHours ?? 0m;
                var realQty = prod?.RealQty ?? 0m;
                var goodQty = prod?.GoodQty ?? 0m;
                var stdWorkHours = prod?.StdWorkHours ?? 0m;
                var runHours = prod?.RunHours ?? eq?.ProductiveHours ?? 0m;
                // 非计划停机 + 无覆盖/外部不可用 均不计入开动时间，避免缺数时开动率虚高
                var availableHours = planHours - failureHours - nonScheduledHours;
                if (availableHours < 0m)
                    availableHours = 0m;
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
                    // 与故障工时同源：平均每段故障时长（分钟）；RepairCount 仍保留完工单口径在 FactEq
                    Mttr = Round6(SafeDiv(failureHours, eq?.FailureCount ?? 0) * 60m)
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
            List<ProdOrderEvent> prodOrderEvents,
            bool needProd,
            bool needEq,
            bool needLabor,
            bool needQuality,
            TimeGranularity timeGran,
            SpaceGranularity spaceGran,
            int indicatorType)
        {
            // 统一展平为中间行，再按维度分组 SUM（OrderCount/ClosedOrderCount 另行按工单去重）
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

            if (rows.Count == 0 && !(needProd && prodOrderEvents.Count > 0))
                return new List<CubeGroup>();

            var keepWorkGroup = indicatorType == (int)IndicatorType.Labor && spaceGran == SpaceGranularity.Area;

            CubeDimKey ToDimKey(
                int statsDate, int workShiftId,
                int siteId, int areaId, int workCenterId, int workUnitId,
                int eqId, int workGroupId)
            {
                var day = FromStatsDate(statsDate);
                int dimYear = day.Year;
                int? dimMonth = null, dimWeek = null, dimWorkShift = null;
                DateOnly? dimDay = null;

                switch (timeGran)
                {
                    case TimeGranularity.WorkShift:
                        dimMonth = day.Month;
                        dimWeek = ISOWeek.GetWeekOfYear(day.ToDateTime(TimeOnly.MinValue));
                        dimDay = day;
                        dimWorkShift = workShiftId;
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

                int dimSite = siteId;
                int? dimArea = null, dimWorkCenter = null;
                switch (spaceGran)
                {
                    case SpaceGranularity.WorkCenter:
                        dimArea = areaId;
                        dimWorkCenter = workCenterId;
                        break;
                    case SpaceGranularity.Area:
                        dimArea = areaId;
                        break;
                    case SpaceGranularity.Site:
                        break;
                }

                // 不上卷 WorkUnit / 单机；设备度量按所属 WorkCenter 归并
                int? dimWorkGroup = keepWorkGroup && workGroupId != 0 ? workGroupId : null;

                return new CubeDimKey(
                    dimYear, dimMonth, dimWeek, dimDay, dimWorkShift,
                    dimSite, dimArea, dimWorkCenter, dimWorkUnit: null,
                    dimMachine: null, dimWorkGroup);
            }

            var groups = rows
                .GroupBy(r => ToDimKey(
                    r.StatsDate, r.WorkShiftId,
                    r.SiteId, r.AreaId, r.WorkCenterId, r.WorkUnitId,
                    r.EqId, r.WorkGroupId))
                .ToDictionary(
                    g => g.Key,
                    g =>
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

                        return measures;
                    });

            if (needProd && prodOrderEvents.Count > 0)
            {
                var ranByKey = prodOrderEvents
                    .Where(a => a.RanInShift)
                    .GroupBy(a => ToDimKey(
                        a.StatsDate, a.WorkShiftId,
                        a.SiteId, a.AreaId, a.WorkCenterId, a.WorkUnitId,
                        a.EqId, 0))
                    .ToDictionary(
                        g => g.Key,
                        g => (decimal)g.Select(x => x.WorkOrderId).Distinct().Count());
                var closedByKey = prodOrderEvents
                    .Where(a => a.ClosedInShift)
                    .GroupBy(a => ToDimKey(
                        a.StatsDate, a.WorkShiftId,
                        a.SiteId, a.AreaId, a.WorkCenterId, a.WorkUnitId,
                        a.EqId, 0))
                    .ToDictionary(
                        g => g.Key,
                        g => (decimal)g.Select(x => x.WorkOrderId).Distinct().Count());

                foreach (var key in ranByKey.Keys.Union(closedByKey.Keys))
                {
                    if (!groups.TryGetValue(key, out var measures))
                    {
                        measures = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                        groups[key] = measures;
                    }

                    measures["FactProd.OrderCount"] = ranByKey.TryGetValue(key, out var oc) ? oc : 0m;
                    measures["FactProd.ClosedOrderCount"] = closedByKey.TryGetValue(key, out var cc) ? cc : 0m;
                }

                // 有产量事实但无事件的组，显式补 0，避免沿用旧 SUM 口径
                foreach (var measures in groups.Values)
                {
                    if (!measures.ContainsKey("FactProd.OrderCount"))
                        measures["FactProd.OrderCount"] = 0m;
                    if (!measures.ContainsKey("FactProd.ClosedOrderCount"))
                        measures["FactProd.ClosedOrderCount"] = 0m;
                }
            }

            return groups.Select(kv => new CubeGroup
            {
                DimYear = kv.Key.DimYear,
                DimMonth = kv.Key.DimMonth,
                DimWeek = kv.Key.DimWeek,
                DimDay = kv.Key.DimDay,
                DimWorkShift = kv.Key.DimWorkShift,
                DimSite = kv.Key.DimSite,
                DimArea = kv.Key.DimArea,
                DimWorkCenter = kv.Key.DimWorkCenter,
                DimWorkUnit = kv.Key.DimWorkUnit,
                DimMachine = kv.Key.DimMachine,
                DimWorkGroup = kv.Key.DimWorkGroup,
                Measures = kv.Value
            }).ToList();
        }

        private readonly struct CubeDimKey
        {
            public int DimYear { get; }
            public int? DimMonth { get; }
            public int? DimWeek { get; }
            public DateOnly? DimDay { get; }
            public int? DimWorkShift { get; }
            public int DimSite { get; }
            public int? DimArea { get; }
            public int? DimWorkCenter { get; }
            public int? DimWorkUnit { get; }
            public int? DimMachine { get; }
            public int? DimWorkGroup { get; }

            public CubeDimKey(
                int dimYear, int? dimMonth, int? dimWeek, DateOnly? dimDay, int? dimWorkShift,
                int dimSite, int? dimArea, int? dimWorkCenter, int? dimWorkUnit,
                int? dimMachine, int? dimWorkGroup)
            {
                DimYear = dimYear;
                DimMonth = dimMonth;
                DimWeek = dimWeek;
                DimDay = dimDay;
                DimWorkShift = dimWorkShift;
                DimSite = dimSite;
                DimArea = dimArea;
                DimWorkCenter = dimWorkCenter;
                DimWorkUnit = dimWorkUnit;
                DimMachine = dimMachine;
                DimWorkGroup = dimWorkGroup;
            }
        }

        private sealed class WcFactSpace
        {
            public int WorkCenterId { get; set; }
            public int SiteId { get; set; }
            public int AreaId { get; set; }
            public int WorkUnitId { get; set; }
            public int EqId { get; set; }
        }

        private sealed class FactProdWoRow
        {
            public int WorkCenterId { get; set; }
            public int WorkOrderId { get; set; }
            public int WorkOrderStatus { get; set; }
            public DateTime PlanStartAt { get; set; }
            public DateTime PlanEndAt { get; set; }
            public DateTime? ClosedAt { get; set; }
            public int? OperationId { get; set; }
            public DateTime RcdTimestamp { get; set; }
        }

        private sealed class FactProdCpltRow
        {
            public int WorkCenterId { get; set; }
            public decimal Qty { get; set; }
            public decimal BadQty { get; set; }
            public DateTime CreatedAt { get; set; }
            public int? OperationId { get; set; }
        }

        private sealed class FactProdLoadContext
        {
            public List<WcFactSpace> WcSpaces { get; set; } = new();
            public List<FactProdWoRow> WorkOrders { get; set; } = new();
            public List<FactProdCpltRow> CpltOrders { get; set; } = new();
            public Dictionary<int, List<(int OpType, DateTime OpDateTime)>> OpRcdByWo { get; set; } = new();
            public Dictionary<int, decimal> StandardTimeByOp { get; set; } = new();
            public int CompletedStatus { get; set; }
            public int ClosedStatus { get; set; }
        }

        private sealed class ProdOrderEvent
        {
            public int StatsDate { get; set; }
            public int WorkShiftId { get; set; }
            public int SiteId { get; set; }
            public int AreaId { get; set; }
            public int WorkCenterId { get; set; }
            public int WorkUnitId { get; set; }
            public int EqId { get; set; }
            public int WorkOrderId { get; set; }
            public bool RanInShift { get; set; }
            public bool ClosedInShift { get; set; }
        }

        private FactProdLoadContext LoadFactProdContext(DateOnly fromDate, DateOnly toDate)
        {
            var activeStatus = (int)RcdStatus.Active;
            var inProcess = (int)WorkOrderStatus.InProcess;
            var completedStatus = (int)WorkOrderStatus.Completed;
            var closedStatus = (int)WorkOrderStatus.Closed;
            var rangeStart = fromDate.ToDateTime(TimeOnly.MinValue).AddDays(-1);
            var rangeEnd = toDate.ToDateTime(TimeOnly.MaxValue).AddDays(1);

            var opWoIds = _DbContext.WorkOrderOpRcd.AsNoTracking()
                .Where(a => a.OpDateTime >= rangeStart && a.OpDateTime <= rangeEnd)
                .Select(a => a.WorkOrderId)
                .Distinct()
                .ToList();

            var workOrders = (from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                              where asgmt.RcdStatus == activeStatus
                              join wo in _DbContext.WorkOrder.AsNoTracking() on asgmt.WorkOrderId equals wo.WorkOrderId
                              where wo.WorkOrderStatus == inProcess
                                    || (wo.WorkOrderDate >= fromDate && wo.WorkOrderDate <= toDate)
                                    || (wo.ClosedAt != null && wo.ClosedAt >= rangeStart && wo.ClosedAt <= rangeEnd)
                                    || (wo.PlanStartAt <= rangeEnd && wo.PlanEndAt >= rangeStart)
                                    || opWoIds.Contains(wo.WorkOrderId)
                              select new FactProdWoRow
                              {
                                  WorkCenterId = asgmt.WorkCenterId,
                                  WorkOrderId = wo.WorkOrderId,
                                  WorkOrderStatus = wo.WorkOrderStatus,
                                  PlanStartAt = wo.PlanStartAt,
                                  PlanEndAt = wo.PlanEndAt,
                                  ClosedAt = wo.ClosedAt,
                                  OperationId = wo.OperationId,
                                  RcdTimestamp = asgmt.RcdTimestamp
                              }).ToList()
                .GroupBy(a => (a.WorkCenterId, a.WorkOrderId))
                .Select(g => g.OrderByDescending(x => x.RcdTimestamp).First())
                .ToList();

            var woIds = workOrders.Select(a => a.WorkOrderId).Distinct().ToList();
            var standardTimeByOp = _DbContext.RoutingOperation.AsNoTracking()
                .Select(a => new { a.OperationId, a.StandardTime })
                .ToList()
                .ToDictionary(a => a.OperationId, a => a.StandardTime);

            var cpltOrders = (from c in _DbContext.WorkCpltOrder.AsNoTracking()
                              where c.WorkCpltOrderDate >= fromDate && c.WorkCpltOrderDate <= toDate
                              join wo in _DbContext.WorkOrder.AsNoTracking() on c.WorkOrderId equals wo.WorkOrderId into woGrp
                              from wo in woGrp.DefaultIfEmpty()
                              select new FactProdCpltRow
                              {
                                  WorkCenterId = c.WorkCenterId,
                                  Qty = c.Qty,
                                  BadQty = c.BadQty,
                                  CreatedAt = c.CreatedAt,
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

            var eqCandidates = (from asgmt in _DbContext.EqUnitAsgmt.AsNoTracking()
                                join wu in _DbContext.WorkUnit.AsNoTracking() on asgmt.WorkUnitId equals wu.WorkUnitId
                                join eq in _DbContext.Eq.AsNoTracking() on asgmt.EqId equals eq.EqId
                                where eq.IsEnable
                                select new
                                {
                                    asgmt.EqId,
                                    asgmt.IsHost,
                                    wu.WorkUnitId,
                                    wu.WorkCenterId
                                }).ToList();

            var preferredEqByWc = eqCandidates
                .GroupBy(a => a.WorkCenterId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.IsHost).ThenBy(x => x.EqId).First());

            var wcDims = (from wc in _DbContext.WorkCenter.AsNoTracking()
                          join area in _DbContext.Area.AsNoTracking() on wc.AreaId equals area.AreaId
                          select new { wc.WorkCenterId, area.AreaId, area.SiteId })
                .ToList()
                .ToDictionary(a => a.WorkCenterId);

            var wcIds = new HashSet<int>(preferredEqByWc.Keys);
            foreach (var id in workOrders.Select(a => a.WorkCenterId))
                wcIds.Add(id);
            foreach (var id in cpltOrders.Select(a => a.WorkCenterId))
                wcIds.Add(id);

            var wcSpaces = new List<WcFactSpace>();
            foreach (var wcId in wcIds)
            {
                if (!wcDims.TryGetValue(wcId, out var dim))
                    continue;

                preferredEqByWc.TryGetValue(wcId, out var eq);
                wcSpaces.Add(new WcFactSpace
                {
                    WorkCenterId = wcId,
                    SiteId = dim.SiteId,
                    AreaId = dim.AreaId,
                    WorkUnitId = eq?.WorkUnitId ?? 0,
                    EqId = eq?.EqId ?? 0
                });
            }

            return new FactProdLoadContext
            {
                WcSpaces = wcSpaces,
                WorkOrders = workOrders,
                CpltOrders = cpltOrders,
                OpRcdByWo = opRcdByWo,
                StandardTimeByOp = standardTimeByOp,
                CompletedStatus = completedStatus,
                ClosedStatus = closedStatus
            };
        }

        private static List<ProdOrderEvent> BuildProdOrderEvents(
            FactProdLoadContext ctx,
            List<WorkShift> shifts,
            DateOnly fromDate,
            DateOnly toDate)
        {
            var spaceByWc = ctx.WcSpaces.ToDictionary(a => a.WorkCenterId);
            var events = new List<ProdOrderEvent>();
            var nowLocal = GetNowLocal();

            for (var day = fromDate; day <= toDate; day = day.AddDays(1))
            {
                foreach (var shift in shifts)
                {
                    var (ws, we) = GetShiftWindowLocal(day, shift);
                    // 未开始的班次不计入（与 Fact 落库规则一致）
                    if (ws > nowLocal)
                        continue;

                    var statsDate = ToStatsDate(day);

                    foreach (var order in ctx.WorkOrders)
                    {
                        if (!spaceByWc.TryGetValue(order.WorkCenterId, out var space))
                            continue;

                        var closedInShift = TryGetFinishAt(order, ctx, out var finishAt)
                            && finishAt >= ws
                            && finishAt < we;

                        var ranInShift = false;
                        if (ctx.OpRcdByWo.TryGetValue(order.WorkOrderId, out var ops) && ops.Count > 0)
                        {
                            foreach (var (runStart, runEnd) in BuildRunIntervals(ops, we))
                            {
                                if (IntersectHours(ws, we, runStart, runEnd) > 0)
                                {
                                    ranInShift = true;
                                    break;
                                }
                            }
                        }

                        if (!ranInShift && !closedInShift)
                            continue;

                        events.Add(new ProdOrderEvent
                        {
                            StatsDate = statsDate,
                            WorkShiftId = shift.WorkShiftId,
                            SiteId = space.SiteId,
                            AreaId = space.AreaId,
                            WorkCenterId = space.WorkCenterId,
                            WorkUnitId = 0,
                            EqId = 0,
                            WorkOrderId = order.WorkOrderId,
                            RanInShift = ranInShift,
                            ClosedInShift = closedInShift
                        });
                    }
                }
            }

            return events;
        }

        private static bool TryGetFinishAt(
            FactProdWoRow order,
            FactProdLoadContext ctx,
            out DateTime finishAt)
        {
            finishAt = default;
            if (order.WorkOrderStatus == ctx.ClosedStatus)
            {
                if (!order.ClosedAt.HasValue)
                    return false;
                finishAt = order.ClosedAt.Value;
                return true;
            }

            if (order.WorkOrderStatus != ctx.CompletedStatus)
                return false;

            // 已完工：优先 ClosedAt（若有），否则取最后一次 Complete 操作时间
            if (order.ClosedAt.HasValue)
            {
                finishAt = order.ClosedAt.Value;
                return true;
            }

            if (!ctx.OpRcdByWo.TryGetValue(order.WorkOrderId, out var ops) || ops.Count == 0)
                return false;

            DateTime? completeAt = null;
            foreach (var op in ops)
            {
                if (op.OpType == (int)WorkOrderOpType.Complete)
                    completeAt = op.OpDateTime;
            }

            if (!completeAt.HasValue)
                return false;
            finishAt = completeAt.Value;
            return true;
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

        private static DateTime GetNowLocal()
        {
            var nowLocal = DateTime.Now;
            if (nowLocal.Kind == DateTimeKind.Utc)
                return nowLocal.ToLocalTime();
            if (nowLocal.Kind == DateTimeKind.Unspecified)
                return DateTime.SpecifyKind(nowLocal, DateTimeKind.Local);
            return nowLocal;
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

        private static DateOnly MinDate(DateOnly a, DateOnly b) => a < b ? a : b;

        private static DateOnly MinDate(DateOnly a, DateOnly b, DateOnly c)
        {
            var m = a < b ? a : b;
            return m < c ? m : c;
        }

        /// <summary>ISO 周一起点（周一）。</summary>
        private static DateOnly StartOfIsoWeek(DateOnly day)
        {
            var diff = ((int)day.DayOfWeek + 6) % 7; // Monday=0 ... Sunday=6
            return day.AddDays(-diff);
        }

        private static HashSet<(int Year, int Week)> BuildIsoWeekKeys(DateOnly fromDate, DateOnly toDate)
        {
            var keys = new HashSet<(int Year, int Week)>();
            for (var d = StartOfIsoWeek(fromDate); d <= toDate; d = d.AddDays(7))
            {
                var dt = d.ToDateTime(TimeOnly.MinValue);
                keys.Add((ISOWeek.GetYear(dt), ISOWeek.GetWeekOfYear(dt)));
            }

            var toDt = toDate.ToDateTime(TimeOnly.MinValue);
            keys.Add((ISOWeek.GetYear(toDt), ISOWeek.GetWeekOfYear(toDt)));
            return keys;
        }

        private static HashSet<(int Year, int Month)> BuildYearMonthKeys(DateOnly fromDate, DateOnly toDate)
        {
            var keys = new HashSet<(int Year, int Month)>();
            var cursor = new DateOnly(fromDate.Year, fromDate.Month, 1);
            var end = new DateOnly(toDate.Year, toDate.Month, 1);
            while (cursor <= end)
            {
                keys.Add((cursor.Year, cursor.Month));
                cursor = cursor.AddMonths(1);
            }

            return keys;
        }

        private static bool ShouldWriteCubeGroup(
            TimeGranularity timeGran,
            CubeGroup g,
            DateOnly fromDate,
            DateOnly toDate,
            HashSet<(int Year, int Week)> weekKeys,
            HashSet<(int Year, int Month)> monthKeys,
            HashSet<int> yearKeys)
        {
            switch (timeGran)
            {
                case TimeGranularity.WorkShift:
                case TimeGranularity.Day:
                    return g.DimDay != null && g.DimDay >= fromDate && g.DimDay <= toDate;
                case TimeGranularity.Week:
                    return g.DimWeek != null && weekKeys.Contains((g.DimYear, g.DimWeek.Value));
                case TimeGranularity.Month:
                    return g.DimMonth != null && monthKeys.Contains((g.DimYear, g.DimMonth.Value));
                case TimeGranularity.Year:
                    return yearKeys.Contains(g.DimYear);
                default:
                    return false;
            }
        }

        #endregion

        #region Fact
        public List<EqStatusConcatDto> GetEqStatusConcatList(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            if (eqId <= 0)
                throw new BusinessException("设备无效。");
            if (endDateTime <= beginDateTime)
                throw new BusinessException("结束时间必须晚于开始时间。");

            return _DbContext.EqStatusConcat.AsNoTracking()
                .Where(a => a.EqId == eqId && a.PeriodBeginDt < endDateTime && a.PeriodEndDt > beginDateTime)
                .OrderBy(a => a.PeriodBeginDt)
                .Select(a => new EqStatusConcatDto
                {
                    Id = a.Id,
                    EqId = a.EqId,
                    StatsDate = a.StatsDate,
                    EqStatus = a.EqStatus,
                    PeriodBeginDt = a.PeriodBeginDt < beginDateTime ? beginDateTime : a.PeriodBeginDt,
                    PeriodEndDt = a.PeriodEndDt > endDateTime ? endDateTime : a.PeriodEndDt
                })
                .ToList();
        }

        public OperatingRateDayStatusDto GetOperatingRateDayStatus(int workCenterId, DateOnly queryDate)
        {
            if (workCenterId <= 0)
                throw new BusinessException("生产中心无效。");

            var dayRows = BuildWorkCenterDailyDurations(queryDate, queryDate, null, workCenterId);
            var row = dayRows.FirstOrDefault(a => a.WorkCenterId == workCenterId)
                      ?? dayRows.FirstOrDefault();
            if (row == null)
                throw new BusinessException("未找到生产中心数据。");

            var segments = row.HostEqId > 0
                ? LoadEqStatusConcatByStatsDate(row.HostEqId, queryDate)
                : new List<EqStatusConcatDto>();

            return new OperatingRateDayStatusDto
            {
                WorkCenterId = row.WorkCenterId,
                WorkCenterCode = row.WorkCenterCode,
                WorkCenterName = row.WorkCenterName,
                HostEqId = row.HostEqId,
                ProductionDuration = row.Production,
                StandbyDuration = row.Standby,
                FaultDuration = row.Fault,
                DowntimeDuration = row.Downtime,
                Rate = CalcOperatingRate(row.Production, row.Standby, row.Fault),
                Segments = segments
            };
        }

        private List<EqStatusConcatDto> LoadEqStatusConcatByStatsDate(int eqId, DateOnly statsDate)
        {
            return _DbContext.EqStatusConcat.AsNoTracking()
                .Where(a => a.EqId == eqId && a.StatsDate == statsDate)
                .OrderBy(a => a.PeriodBeginDt)
                .Select(a => new EqStatusConcatDto
                {
                    Id = a.Id,
                    EqId = a.EqId,
                    StatsDate = a.StatsDate,
                    EqStatus = a.EqStatus,
                    PeriodBeginDt = a.PeriodBeginDt,
                    PeriodEndDt = a.PeriodEndDt
                })
                .ToList();
        }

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

        /// <summary>
        /// 开动率分析：查询日汇总 + 趋势（服务端聚合，避免 Lite 式全量日明细下发）。
        /// </summary>
        public OperatingRateAnalysisDto GetOperatingRateAnalysis(QueryCondition queryCondition)
        {
            if (!TryParseOperatingRateFilters(queryCondition, out var queryDate, out var areaId, out var workCenterId, out var trendType))
                throw new BusinessException("请选择日期");

            var (trendFrom, trendTo) = ResolveOperatingTrendRange(queryDate, trendType);
            var dailyRows = BuildWorkCenterDailyDurations(trendFrom, trendTo, areaId, workCenterId);

            var dayRows = dailyRows.Where(a => a.Day == queryDate).ToList();
            var summary = BuildOperatingSummary(dayRows);

            return new OperatingRateAnalysisDto
            {
                Summary = summary,
                Trend = BuildOperatingTrend(dailyRows, queryDate, trendType)
            };
        }

        /// <summary>
        /// 开动率明细分页（查询日、按生产中心编码升序）。
        /// </summary>
        public QueryResult<OperatingRateDetailDto> GetOperatingRateDetailList(QueryCondition queryCondition)
        {
            if (!TryParseOperatingRateFilters(queryCondition, out var queryDate, out var areaId, out var workCenterId, out _))
                throw new BusinessException("请选择日期");

            var dayRows = BuildWorkCenterDailyDurations(queryDate, queryDate, areaId, workCenterId);
            var details = dayRows
                .Where(a => a.Production + a.Standby + a.Fault + a.Downtime > 0)
                .Select(a =>
                {
                    var rate = CalcOperatingRate(a.Production, a.Standby, a.Fault);
                    return new OperatingRateDetailDto
                    {
                        WorkCenterId = a.WorkCenterId,
                        WorkCenterCode = a.WorkCenterCode,
                        WorkCenterName = a.WorkCenterName,
                        ProductionDuration = a.Production,
                        StandbyDuration = a.Standby,
                        FaultDuration = a.Fault,
                        DowntimeDuration = a.Downtime,
                        Rate = rate
                    };
                })
                .OrderBy(a => a.WorkCenterCode)
                .ThenBy(a => a.WorkCenterId)
                .ToList();

            return PageOperatingRateDetails(details, queryCondition?.PageCondition);
        }

        /// <summary>
        /// 维保统计 KPI（点检/保养完成率、维修及时率 24h、故障次数、Mtbf、Mttr）。
        /// </summary>
        public MaintStatsSummaryDto GetMaintStatsSummary(QueryCondition queryCondition)
        {
            if (!TryParseMaintStatsFilters(queryCondition, out var begin, out var end, out var areaId, out var eqClassId, out var eqId))
                throw new BusinessException("请选择开始日期和结束日期");

            var eqIds = ResolveMaintStatsEqIds(areaId, eqClassId, eqId);
            var dto = new MaintStatsSummaryDto();
            if (eqIds.Count == 0)
                return dto;

            var beginDate = DateOnly.FromDateTime(begin);
            var endDate = DateOnly.FromDateTime(end);

            var inspOrders = _DbContext.EqInspOrder.AsNoTracking()
                .Where(a => eqIds.Contains(a.EqId) && a.PlanDate >= beginDate && a.PlanDate <= endDate)
                .Select(a => new { a.EqInspOrderId, a.EqInspOrderStatus })
                .ToList();
            dto.InspPlannedCount = inspOrders.Count;
            dto.InspCompletedCount = inspOrders.Count(a => a.EqInspOrderStatus == (int)EqInspOrderStatus.Reviewed);
            dto.InspCompletionRate = CalcPercent(dto.InspCompletedCount, dto.InspPlannedCount);

            var maintOrders = _DbContext.EqMaintOrder.AsNoTracking()
                .Where(a => eqIds.Contains(a.EqId) && a.PlanDate >= beginDate && a.PlanDate <= endDate)
                .Select(a => new { a.EqMaintOrderStatus })
                .ToList();
            dto.MaintPlannedCount = maintOrders.Count;
            dto.MaintCompletedCount = maintOrders.Count(a => a.EqMaintOrderStatus == (int)EqMaintOrderStatus.Reviewed);
            dto.MaintCompletionRate = CalcPercent(dto.MaintCompletedCount, dto.MaintPlannedCount);

            // 业务上申请表很少写到 Closed=300，列表是靠维修单 Completed 虚拟成「已结案」。
            // 及时率样本：区间内申请 + 已有 CompletedAt 的维修单（以维修完成视为结案）。
            var repairReqs = (
                from r in _DbContext.EqRepairReq.AsNoTracking()
                where eqIds.Contains(r.EqId)
                      && r.CreatedAt >= begin
                      && r.CreatedAt <= end
                select new { r.EqRepairReqId, r.CreatedAt }
            ).ToList();

            var repairReqIds = repairReqs.Select(a => a.EqRepairReqId).ToList();
            var completedOrders = repairReqIds.Count == 0
                ? new Dictionary<int, DateTime>()
                : _DbContext.EqRepairOrder.AsNoTracking()
                    .Where(o => o.CompletedAt != null
                                && o.EqRepairOrderStatus == (int)EqRepairOrderStatus.Completed
                                && repairReqIds.Contains(o.EqRepairReqId))
                    .Select(o => new { o.EqRepairReqId, o.CompletedAt })
                    .ToList()
                    .GroupBy(o => o.EqRepairReqId)
                    .ToDictionary(g => g.Key, g => g.Max(x => x.CompletedAt!.Value));

            var timely = 0;
            var sample = 0;
            foreach (var req in repairReqs)
            {
                if (!completedOrders.TryGetValue(req.EqRepairReqId, out var completedAt))
                    continue;
                sample++;
                if ((completedAt - req.CreatedAt).TotalHours <= 24)
                    timely++;
            }
            dto.RepairSampleCount = sample;
            dto.RepairTimelyCount = timely;
            dto.RepairTimelyRate = CalcPercent(timely, sample);

            dto.FailureCount = _DbContext.EqRepairReq.AsNoTracking()
                .Count(r => eqIds.Contains(r.EqId) && r.CreatedAt >= begin && r.CreatedAt <= end);

            var fromStats = ToStatsDate(beginDate);
            var toStats = ToStatsDate(endDate);
            var factAgg = _DbContext.FactEq.AsNoTracking()
                .Where(a => a.StatsDate >= fromStats && a.StatsDate <= toStats && eqIds.Contains(a.EqId))
                .GroupBy(_ => 1)
                .Select(g => new
                {
                    ProductiveHours = g.Sum(x => x.ProductiveHours),
                    FailureCount = g.Sum(x => x.FailureCount),
                    UnscheduledDowntimeHours = g.Sum(x => x.UnscheduledDowntimeHours),
                    RepairCount = g.Sum(x => x.RepairCount)
                })
                .FirstOrDefault();

            if (factAgg != null)
            {
                dto.Mtbf = factAgg.FailureCount > 0
                    ? Math.Round(factAgg.ProductiveHours / factAgg.FailureCount, 1, MidpointRounding.AwayFromZero)
                    : 0m;
                dto.Mttr = factAgg.RepairCount > 0
                    ? Math.Round(factAgg.UnscheduledDowntimeHours / factAgg.RepairCount, 1, MidpointRounding.AwayFromZero)
                    : 0m;
            }

            return dto;
        }

        /// <summary>
        /// 点检日趋势：次数 + 合格率。
        /// </summary>
        public List<InspTrendPointDto> GetInspTrend(QueryCondition queryCondition)
        {
            if (!TryParseMaintStatsFilters(queryCondition, out var begin, out var end, out var areaId, out var eqClassId, out var eqId))
                throw new BusinessException("请选择开始日期和结束日期");

            var eqIds = ResolveMaintStatsEqIds(areaId, eqClassId, eqId);
            var points = new List<InspTrendPointDto>();
            var beginDate = DateOnly.FromDateTime(begin);
            var endDate = DateOnly.FromDateTime(end);

            for (var d = beginDate; d <= endDate; d = d.AddDays(1))
            {
                points.Add(new InspTrendPointDto
                {
                    Date = d.ToString("yyyy-MM-dd"),
                    Label = d.ToString("MM/dd"),
                    Count = 0,
                    PassRate = 0
                });
            }
            if (eqIds.Count == 0)
                return points;

            var completed = _DbContext.EqInspOrder.AsNoTracking()
                .Where(a => eqIds.Contains(a.EqId) && a.EqInspOrderStatus == (int)EqInspOrderStatus.Reviewed)
                .Select(a => new { a.EqInspOrderId, a.PlanDate, a.ReviewedAt })
                .ToList()
                .Select(a =>
                {
                    var day = a.ReviewedAt.HasValue
                        ? DateOnly.FromDateTime(a.ReviewedAt.Value)
                        : a.PlanDate;
                    return new { a.EqInspOrderId, Day = day };
                })
                .Where(a => a.Day >= beginDate && a.Day <= endDate)
                .ToList();

            var passIds = CountPassedInspOrderIdSet(completed.Select(a => a.EqInspOrderId).ToList());
            var byDay = completed.GroupBy(a => a.Day).ToDictionary(g => g.Key, g => g.ToList());

            foreach (var p in points)
            {
                var day = DateOnly.Parse(p.Date);
                if (!byDay.TryGetValue(day, out var list))
                    continue;
                p.Count = list.Count;
                var pass = list.Count(a => passIds.Contains(a.EqInspOrderId));
                p.PassRate = CalcPercent(pass, list.Count);
            }

            return points;
        }

        /// <summary>
        /// 故障类型分布（甜甜圈）。
        /// </summary>
        public List<FailureTypeShareDto> GetFailureTypeShareList(QueryCondition queryCondition)
        {
            if (!TryParseMaintStatsFilters(queryCondition, out var begin, out var end, out var areaId, out var eqClassId, out var eqId))
                throw new BusinessException("请选择开始日期和结束日期");

            var eqIds = ResolveMaintStatsEqIds(areaId, eqClassId, eqId);
            if (eqIds.Count == 0)
                return new List<FailureTypeShareDto>();

            var rows = (
                from r in _DbContext.EqRepairReq.AsNoTracking()
                join f in _DbContext.EqFailure.AsNoTracking() on r.EqFailureId equals f.EqFailureId
                where eqIds.Contains(r.EqId) && r.CreatedAt >= begin && r.CreatedAt <= end
                select new { r.EqFailureId, FailureName = f.EqFailureName }
            ).ToList();

            if (rows.Count == 0)
                return new List<FailureTypeShareDto>();

            var total = rows.Count;
            return rows
                .GroupBy(a => new { a.EqFailureId, a.FailureName })
                .Select(g => new FailureTypeShareDto
                {
                    EqFailureId = g.Key.EqFailureId,
                    FailureName = string.IsNullOrWhiteSpace(g.Key.FailureName) ? "-" : g.Key.FailureName,
                    Count = g.Count(),
                    Percent = CalcPercent(g.Count(), total)
                })
                .OrderByDescending(a => a.Count)
                .ThenBy(a => a.FailureName)
                .ToList();
        }

        /// <summary>
        /// 同类故障再报修率（按故障类型）。
        /// </summary>
        public List<FailureRerepairRowDto> GetFailureRerepairList(QueryCondition queryCondition)
        {
            if (!TryParseMaintStatsFilters(queryCondition, out var begin, out var end, out var areaId, out var eqClassId, out var eqId))
                throw new BusinessException("请选择开始日期和结束日期");

            var eqIds = ResolveMaintStatsEqIds(areaId, eqClassId, eqId);
            if (eqIds.Count == 0)
                return new List<FailureRerepairRowDto>();

            var reqs = (
                from r in _DbContext.EqRepairReq.AsNoTracking()
                join f in _DbContext.EqFailure.AsNoTracking() on r.EqFailureId equals f.EqFailureId
                where eqIds.Contains(r.EqId) && r.CreatedAt >= begin && r.CreatedAt <= end
                select new
                {
                    r.EqRepairReqId,
                    r.EqId,
                    r.EqFailureId,
                    FailureName = f.EqFailureName,
                    r.EqRepairReqStatus,
                    r.CreatedAt,
                    r.ApprovedAt
                }
            ).ToList();

            if (reqs.Count == 0)
                return new List<FailureRerepairRowDto>();

            var reqIds = reqs.Select(a => a.EqRepairReqId).ToList();
            var orderCloseByReq = new Dictionary<int, DateTime>();
            var orderRows = _DbContext.EqRepairOrder.AsNoTracking()
                .Where(o => reqIds.Contains(o.EqRepairReqId))
                .Select(o => new { o.EqRepairReqId, o.ClosedAt, o.CompletedAt })
                .ToList();
            foreach (var g in orderRows.GroupBy(o => o.EqRepairReqId))
            {
                DateTime? closed = null;
                foreach (var x in g)
                {
                    if (x.ClosedAt.HasValue && (!closed.HasValue || x.ClosedAt.Value > closed.Value))
                        closed = x.ClosedAt;
                }
                if (!closed.HasValue)
                {
                    foreach (var x in g)
                    {
                        if (x.CompletedAt.HasValue && (!closed.HasValue || x.CompletedAt.Value > closed.Value))
                            closed = x.CompletedAt;
                    }
                }
                if (closed.HasValue)
                    orderCloseByReq[g.Key] = closed.Value;
            }

            var rows = new List<FailureRerepairRowDto>();
            foreach (var g in reqs.GroupBy(a => new { a.EqFailureId, a.FailureName }))
            {
                var list = g.OrderBy(a => a.CreatedAt).ThenBy(a => a.EqRepairReqId).ToList();
                var failureCount = list.Count;
                var rerepair = 0;

                // 按设备维度判再报：同 EqId+EqFailureId，前一次结案后的新申请
                foreach (var byEq in list.GroupBy(a => a.EqId))
                {
                    var chain = byEq.OrderBy(a => a.CreatedAt).ThenBy(a => a.EqRepairReqId).ToList();
                    DateTime? lastClosed = null;
                    foreach (var item in chain)
                    {
                        if (lastClosed.HasValue && item.CreatedAt > lastClosed.Value)
                            rerepair++;

                        if (item.EqRepairReqStatus == (int)EqRepairReqStatus.Closed)
                        {
                            if (orderCloseByReq.TryGetValue(item.EqRepairReqId, out var ot))
                                lastClosed = ot;
                            else
                                lastClosed = item.ApprovedAt ?? item.CreatedAt;
                        }
                    }
                }

                rows.Add(new FailureRerepairRowDto
                {
                    EqFailureId = g.Key.EqFailureId,
                    FailureName = string.IsNullOrWhiteSpace(g.Key.FailureName) ? "-" : g.Key.FailureName,
                    FailureCount = failureCount,
                    RerepairCount = rerepair,
                    RerepairRate = CalcPercent(rerepair, failureCount)
                });
            }

            return rows
                .OrderByDescending(a => a.FailureCount)
                .ThenBy(a => a.FailureName)
                .ToList();
        }

        /// <summary>
        /// 机台故障排行 TOP10。
        /// </summary>
        public List<EqFailureRankRowDto> GetEqFailureRankList(QueryCondition queryCondition)
        {
            if (!TryParseMaintStatsFilters(queryCondition, out var begin, out var end, out var areaId, out var eqClassId, out var eqId))
                throw new BusinessException("请选择开始日期和结束日期");

            var eqIds = ResolveMaintStatsEqIds(areaId, eqClassId, eqId);
            if (eqIds.Count == 0)
                return new List<EqFailureRankRowDto>();

            var calendarHours = Math.Max(1.0, (end.Date.AddDays(1) - begin.Date).TotalHours);

            var reqs = _DbContext.EqRepairReq.AsNoTracking()
                .Where(r => eqIds.Contains(r.EqId) && r.CreatedAt >= begin && r.CreatedAt <= end)
                .Select(r => new { r.EqRepairReqId, r.EqId })
                .ToList();

            var eqNameMap = _DbContext.Eq.AsNoTracking()
                .Where(e => eqIds.Contains(e.EqId))
                .Select(e => new { e.EqId, e.EqName })
                .ToList()
                .ToDictionary(a => a.EqId, a => a.EqName);

            var reqIds = reqs.Select(a => a.EqRepairReqId).ToList();
            var downtimes = _DbContext.EqRepairOrder.AsNoTracking()
                .Where(o => reqIds.Contains(o.EqRepairReqId) && o.StartedAt != null && o.CompletedAt != null)
                .Select(o => new { o.EqRepairReqId, o.StartedAt, o.CompletedAt })
                .ToList();

            var reqEq = reqs.ToDictionary(a => a.EqRepairReqId, a => a.EqId);
            var downtimeByEq = new Dictionary<int, double>();
            foreach (var o in downtimes)
            {
                if (!reqEq.TryGetValue(o.EqRepairReqId, out var eid))
                    continue;
                var hours = (o.CompletedAt!.Value - o.StartedAt!.Value).TotalHours;
                if (hours < 0) continue;
                if (!downtimeByEq.ContainsKey(eid)) downtimeByEq[eid] = 0;
                downtimeByEq[eid] += hours;
            }

            var ranked = reqs
                .GroupBy(a => a.EqId)
                .Select(g =>
                {
                    var count = g.Count();
                    downtimeByEq.TryGetValue(g.Key, out var hours);
                    var rate = calendarHours > 0 ? (decimal)Math.Round(hours / calendarHours * 100, 1) : 0m;
                    return new EqFailureRankRowDto
                    {
                        EqId = g.Key,
                        EqName = eqNameMap.TryGetValue(g.Key, out var n) ? n : "-",
                        FailureCount = count,
                        DowntimeHours = (decimal)Math.Round(hours, 1),
                        FailureRate = rate
                    };
                })
                .OrderByDescending(a => a.FailureCount)
                .ThenByDescending(a => a.DowntimeHours)
                .Take(10)
                .ToList();

            for (var i = 0; i < ranked.Count; i++)
                ranked[i].Rank = i + 1;

            return ranked;
        }

        private bool TryParseMaintStatsFilters(
            QueryCondition queryCondition,
            out DateTime begin,
            out DateTime end,
            out int? areaId,
            out int? eqClassId,
            out int? eqId)
        {
            begin = default;
            end = default;
            areaId = null;
            eqClassId = null;
            eqId = null;

            var filters = queryCondition?.FilterConditions ?? new List<QueryFilter>();
            var beginRaw = TryGetFilterString(filters, "BeginDate")
                           ?? TryGetFilterString(filters, "BeginDateTime");
            var endRaw = TryGetFilterString(filters, "EndDate")
                         ?? TryGetFilterString(filters, "EndDateTime");
            if (string.IsNullOrWhiteSpace(beginRaw) || string.IsNullOrWhiteSpace(endRaw))
                return false;
            if (!DateTime.TryParse(beginRaw, out begin) || !DateTime.TryParse(endRaw, out end))
                return false;

            // 日期到日：开始 00:00:00，结束 23:59:59
            begin = begin.Date;
            end = end.Date.AddDays(1).AddTicks(-1);
            if (end < begin)
                (begin, end) = (end.Date, begin.Date.AddDays(1).AddTicks(-1));

            areaId = TryGetFilterInt(filters, "AreaId");
            eqClassId = TryGetFilterInt(filters, "EqClassId");
            eqId = TryGetFilterInt(filters, "EqId");
            return true;
        }

        private HashSet<int> ResolveMaintStatsEqIds(int? areaId, int? eqClassId, int? eqId)
        {
            if (eqId.HasValue && eqId.Value > 0)
            {
                var one = _DbContext.Eq.AsNoTracking()
                    .Where(e => e.EqId == eqId.Value && e.IsEnable == true)
                    .Select(e => e.EqId)
                    .ToList();
                return one.ToHashSet();
            }

            IQueryable<int> q;
            if (areaId.HasValue && areaId.Value > 0)
            {
                q =
                    from a in _DbContext.EqUnitAsgmt.AsNoTracking()
                    join b in _DbContext.WorkUnit.AsNoTracking() on a.WorkUnitId equals b.WorkUnitId
                    join wc in _DbContext.WorkCenter.AsNoTracking() on b.WorkCenterId equals wc.WorkCenterId
                    join e in _DbContext.Eq.AsNoTracking() on a.EqId equals e.EqId
                    where wc.AreaId == areaId.Value && e.IsEnable == true
                    select e.EqId;
            }
            else
            {
                q = _DbContext.Eq.AsNoTracking().Where(e => e.IsEnable == true).Select(e => e.EqId);
            }

            var ids = q.Distinct().ToList();
            if (eqClassId.HasValue && eqClassId.Value > 0)
            {
                var classSet = _DbContext.Eq.AsNoTracking()
                    .Where(e => e.EqClassId == eqClassId.Value && e.IsEnable == true)
                    .Select(e => e.EqId)
                    .ToHashSet();
                ids = ids.Where(id => classSet.Contains(id)).ToList();
            }

            return ids.ToHashSet();
        }

        private HashSet<int> CountPassedInspOrderIdSet(List<int> orderIds)
        {
            var result = new HashSet<int>();
            if (orderIds == null || orderIds.Count == 0)
                return result;

            var details = _DbContext.EqInspDetail.AsNoTracking()
                .Where(d => orderIds.Contains(d.EqInspOrderId))
                .Select(d => new { d.EqInspOrderId, d.EqInspResult })
                .ToList();

            var byOrder = details.GroupBy(d => d.EqInspOrderId);
            var withDetail = new HashSet<int>();
            foreach (var g in byOrder)
            {
                withDetail.Add(g.Key);
                // 有明细且全部为 1，无 -1
                if (g.All(x => x.EqInspResult == 1))
                    result.Add(g.Key);
            }

            // 无明细的完成单不计入合格
            return result;
        }

        private static decimal CalcPercent(int numerator, int denominator)
        {
            if (denominator <= 0) return 0m;
            return Math.Round((decimal)numerator * 100m / denominator, 1);
        }

        private bool TryParseOperatingRateFilters(
            QueryCondition queryCondition,
            out DateOnly queryDate,
            out int? areaId,
            out int? workCenterId,
            out string trendType)
        {
            queryDate = default;
            areaId = null;
            workCenterId = null;
            trendType = "day";

            var filters = queryCondition?.FilterConditions ?? new List<QueryFilter>();
            var dateRaw = TryGetFilterString(filters, "QueryDate");
            if (string.IsNullOrWhiteSpace(dateRaw) || !DateTime.TryParse(dateRaw, out var dt))
                return false;

            queryDate = DateOnly.FromDateTime(dt);
            areaId = TryGetFilterInt(filters, "AreaId");
            workCenterId = TryGetFilterInt(filters, "WorkCenterId");
            var tt = TryGetFilterString(filters, "TrendType");
            if (!string.IsNullOrWhiteSpace(tt))
                trendType = tt.Trim().ToLowerInvariant();
            return true;
        }

        private static (DateOnly From, DateOnly To) ResolveOperatingTrendRange(DateOnly queryDate, string trendType)
        {
            if (trendType == "week")
            {
                // 含查询日所在周，向前共 7 个 ISO 周
                var weekEnd = queryDate;
                while (weekEnd.DayOfWeek != DayOfWeek.Sunday)
                    weekEnd = weekEnd.AddDays(1);
                // ISO: Monday start — 用周一为起点
                var thisMonday = queryDate.AddDays(-(int)(queryDate.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)queryDate.DayOfWeek - 1));
                var from = thisMonday.AddDays(-6 * 7);
                return (from, queryDate);
            }

            if (trendType == "month")
            {
                var monthStart = new DateOnly(queryDate.Year, queryDate.Month, 1);
                var from = monthStart.AddMonths(-6);
                return (from, queryDate);
            }

            return (queryDate.AddDays(-6), queryDate);
        }

        private OperatingRateSummaryDto BuildOperatingSummary(List<WcDayDuration> dayRows)
        {
            double prod = 0, standby = 0, fault = 0, down = 0;
            var machineCount = 0;
            foreach (var r in dayRows)
            {
                if (r.Production + r.Standby + r.Fault + r.Downtime <= 0)
                    continue;
                prod += r.Production;
                standby += r.Standby;
                fault += r.Fault;
                down += r.Downtime;
                if (r.Production > 0)
                    machineCount++;
            }

            return new OperatingRateSummaryDto
            {
                MachineCount = machineCount,
                Rate = CalcOperatingRate(prod, standby, fault),
                ProductionDuration = prod,
                StandbyDuration = standby,
                FaultDuration = fault,
                DowntimeDuration = down,
                ActiveDuration = prod + standby + fault
            };
        }

        private List<OperatingRateTrendPointDto> BuildOperatingTrend(
            List<WcDayDuration> dailyRows,
            DateOnly queryDate,
            string trendType)
        {
            var points = new List<OperatingRateTrendPointDto>();
            if (trendType == "week")
            {
                for (var i = 6; i >= 0; i--)
                {
                    var monday = queryDate.AddDays(-(int)(queryDate.DayOfWeek == DayOfWeek.Sunday ? 6 : (int)queryDate.DayOfWeek - 1))
                        .AddDays(-i * 7);
                    var sunday = monday.AddDays(6);
                    var end = sunday > queryDate ? queryDate : sunday;
                    AggregateDuration(dailyRows, monday, end, out var p, out var s, out var f);
                    points.Add(new OperatingRateTrendPointDto
                    {
                        Label = monday.ToString("MM-dd"),
                        Rate = CalcOperatingRate(p, s, f)
                    });
                }
            }
            else if (trendType == "month")
            {
                for (var i = 6; i >= 0; i--)
                {
                    var monthStart = new DateOnly(queryDate.Year, queryDate.Month, 1).AddMonths(-i);
                    var monthEnd = monthStart.AddMonths(1).AddDays(-1);
                    var end = monthEnd > queryDate ? queryDate : monthEnd;
                    AggregateDuration(dailyRows, monthStart, end, out var p, out var s, out var f);
                    points.Add(new OperatingRateTrendPointDto
                    {
                        Label = monthStart.ToString("yyyy-MM"),
                        Rate = CalcOperatingRate(p, s, f)
                    });
                }
            }
            else
            {
                for (var i = 6; i >= 0; i--)
                {
                    var day = queryDate.AddDays(-i);
                    AggregateDuration(dailyRows, day, day, out var p, out var s, out var f);
                    points.Add(new OperatingRateTrendPointDto
                    {
                        Label = day.ToString("MM-dd"),
                        Rate = CalcOperatingRate(p, s, f)
                    });
                }
            }

            return points;
        }

        private static void AggregateDuration(
            List<WcDayDuration> rows,
            DateOnly from,
            DateOnly to,
            out double prod,
            out double standby,
            out double fault)
        {
            prod = 0;
            standby = 0;
            fault = 0;
            foreach (var r in rows)
            {
                if (r.Day < from || r.Day > to)
                    continue;
                prod += r.Production;
                standby += r.Standby;
                fault += r.Fault;
            }
        }

        /// <summary>
        /// 工作中心按日四态时长（秒）。主机设备口径与 FactEq 一致：工作单元上优先主机。
        /// 生产=Productive，待机=Standby，故障=UnscheduledDowntime，停机=NonScheduledTime。
        /// </summary>
        private List<WcDayDuration> BuildWorkCenterDailyDurations(
            DateOnly dayFrom,
            DateOnly dayTo,
            int? areaId,
            int? workCenterId)
        {
            if (dayTo < dayFrom)
                return new List<WcDayDuration>();

            var centerQuery = _DbContext.WorkCenter.AsNoTracking().AsQueryable();
            if (workCenterId.HasValue && workCenterId.Value > 0)
                centerQuery = centerQuery.Where(w => w.WorkCenterId == workCenterId.Value);
            else if (areaId.HasValue && areaId.Value > 0)
                centerQuery = centerQuery.Where(w => w.AreaId == areaId.Value);

            var centers = centerQuery
                .OrderBy(w => w.WorkCenterCode)
                .ThenBy(w => w.WorkCenterId)
                .ToList();
            if (centers.Count == 0)
                return new List<WcDayDuration>();

            var hostEqByWc = ResolveHostEqIdByWorkCenter(centers);
            var eqIds = hostEqByWc.Values.Distinct().ToList();
            var statusByEqDay = new Dictionary<(int EqId, DateOnly Day), (double Standby, double Production, double Fault, double Downtime)>();

            if (eqIds.Count > 0)
            {
                var productive = (int)EqStatus.Productive;
                var standby = (int)EqStatus.Standby;
                var fault = (int)EqStatus.UnscheduledDowntime;
                var downtime = (int)EqStatus.NonScheduledTime;

                var rows = _DbContext.EqStatusConcat.AsNoTracking()
                    .Where(a => eqIds.Contains(a.EqId) && a.StatsDate >= dayFrom && a.StatsDate <= dayTo)
                    .ToList();

                foreach (var row in rows)
                {
                    var seconds = (row.PeriodEndDt - row.PeriodBeginDt).TotalSeconds;
                    if (seconds <= 0)
                        continue;

                    var key = (row.EqId, row.StatsDate);
                    statusByEqDay.TryGetValue(key, out var acc);
                    if (row.EqStatus == standby)
                        acc.Standby += seconds;
                    else if (row.EqStatus == productive)
                        acc.Production += seconds;
                    else if (row.EqStatus == fault)
                        acc.Fault += seconds;
                    else if (row.EqStatus == downtime)
                        acc.Downtime += seconds;
                    statusByEqDay[key] = acc;
                }
            }

            var result = new List<WcDayDuration>();
            foreach (var center in centers)
            {
                var hasHost = hostEqByWc.TryGetValue(center.WorkCenterId, out var eqId);
                for (var day = dayFrom; day <= dayTo; day = day.AddDays(1))
                {
                    var acc = default((double Standby, double Production, double Fault, double Downtime));
                    if (hasHost)
                        statusByEqDay.TryGetValue((eqId, day), out acc);

                    result.Add(new WcDayDuration
                    {
                        WorkCenterId = center.WorkCenterId,
                        WorkCenterCode = center.WorkCenterCode,
                        WorkCenterName = center.WorkCenterName,
                        HostEqId = hasHost ? eqId : 0,
                        Day = day,
                        Standby = acc.Standby,
                        Production = acc.Production,
                        Fault = acc.Fault,
                        Downtime = acc.Downtime
                    });
                }
            }

            return result;
        }

        /// <summary>
        /// 每个工作中心：取工作单元编码最大的单元，再优先主机设备（与 Lite OEE / FactEq 主机口径对齐）。
        /// </summary>
        private Dictionary<int, int> ResolveHostEqIdByWorkCenter(IReadOnlyList<WorkCenter> workCenters)
        {
            var result = new Dictionary<int, int>();
            if (workCenters == null || workCenters.Count == 0)
                return result;

            var workCenterIds = workCenters.Select(w => w.WorkCenterId).ToList();
            var hostUnitByWc = _DbContext.WorkUnit.AsNoTracking()
                .Where(u => workCenterIds.Contains(u.WorkCenterId))
                .AsEnumerable()
                .GroupBy(u => u.WorkCenterId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(u => u.WorkUnitCode).First());

            var unitIds = hostUnitByWc.Values.Select(u => u.WorkUnitId).ToList();
            if (unitIds.Count == 0)
                return result;

            var asgmts = _DbContext.EqUnitAsgmt.AsNoTracking()
                .Where(a => unitIds.Contains(a.WorkUnitId))
                .ToList();

            var hostEqByUnit = asgmts
                .GroupBy(a => a.WorkUnitId)
                .ToDictionary(
                    g => g.Key,
                    g =>
                    {
                        var picked = EqStatusTimelineService.PickByHostThenId(g.ToList(), a => a.Id, a => a.IsHost);
                        return picked?.EqId ?? 0;
                    });

            foreach (var center in workCenters)
            {
                if (hostUnitByWc.TryGetValue(center.WorkCenterId, out var unit)
                    && hostEqByUnit.TryGetValue(unit.WorkUnitId, out var eqId)
                    && eqId > 0)
                {
                    result[center.WorkCenterId] = eqId;
                }
            }

            return result;
        }

        private static decimal CalcOperatingRate(double prod, double standby, double fault)
        {
            var den = prod + standby + fault;
            if (den <= 0)
                return 0;
            return Math.Round((decimal)(prod / den * 100), 1);
        }

        private static QueryResult<OperatingRateDetailDto> PageOperatingRateDetails(
            List<OperatingRateDetailDto> allRows,
            QueryPager pager)
        {
            var total = allRows.Count;
            if (pager == null || pager.PageSize <= 0)
            {
                return new QueryResult<OperatingRateDetailDto>
                {
                    Collection = allRows,
                    TotalCount = total,
                    PageNumber = 1,
                    PageSize = total,
                    PageCount = total == 0 ? 0 : 1
                };
            }

            var pageSize = pager.PageSize;
            var pageCount = (int)Math.Ceiling(total / (double)pageSize);
            var pageIndex = pager.PageIndex < 1 ? 1 : pager.PageIndex;
            if (pageCount > 0 && pageIndex > pageCount)
                pageIndex = pageCount;

            var pageRows = allRows.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new QueryResult<OperatingRateDetailDto>
            {
                Collection = pageRows,
                TotalCount = total,
                PageNumber = pageIndex,
                PageSize = pageSize,
                PageCount = pageCount
            };
        }

        private static string TryGetFilterString(List<QueryFilter> filters, string fieldName)
        {
            var f = filters?.FirstOrDefault(x =>
                x != null && string.Equals(x.FieldName, fieldName, StringComparison.OrdinalIgnoreCase));
            return f?.FieldValues?.FirstOrDefault();
        }

        private static int? TryGetFilterInt(List<QueryFilter> filters, string fieldName)
        {
            var raw = TryGetFilterString(filters, fieldName);
            if (string.IsNullOrWhiteSpace(raw)) return null;
            return int.TryParse(raw, out var v) ? v : null;
        }

        private sealed class WcDayDuration
        {
            public int WorkCenterId { get; set; }
            public string WorkCenterCode { get; set; }
            public string WorkCenterName { get; set; }
            public int HostEqId { get; set; }
            public DateOnly Day { get; set; }
            public double Standby { get; set; }
            public double Production { get; set; }
            public double Fault { get; set; }
            public double Downtime { get; set; }
        }

        #endregion
    }
}
