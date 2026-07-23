using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    /// <summary>
    /// 数据可视化：Area 下 WorkCenter / WorkOrder 概要呈现
    /// </summary>
    public class DataVizService : IDataVizService
    {
        private readonly ScutumContext _DbContext;
        private readonly IPerfAnalysisService _PerfAnalysisService;

        public DataVizService(ScutumContext context, IPerfAnalysisService perfAnalysisService)
        {
            _DbContext = context;
            _PerfAnalysisService = perfAnalysisService;
        }

        public List<WorkCenterOverviewDto> GetAreaWorkCenterOverview(int areaId)
        {
            var area = _DbContext.Area.AsNoTracking()
                .FirstOrDefault(a => a.AreaId == areaId);
            if (area == null)
                throw new BusinessException("区域不存在，请检查。");

            var day = DateOnly.FromDateTime(DateTime.Today);
            var statsDateInt = ToStatsDate(day);
            var dayBegin = day.ToDateTime(TimeOnly.MinValue);
            var dayEnd = day.ToDateTime(TimeOnly.MaxValue);
            var activeStatus = (int)RcdStatus.Active;
            var inProcess = (int)WorkOrderStatus.InProcess;
            var runningStatus = (int)EqStatus.Productive;

            var workCenters = (from wc in _DbContext.WorkCenter.AsNoTracking()
                               where wc.AreaId == areaId
                               orderby wc.WorkCenterCode
                               select new WorkCenterOverviewDto
                               {
                                   WorkCenterId = wc.WorkCenterId,
                                   WorkCenterCode = wc.WorkCenterCode,
                                   WorkCenterName = wc.WorkCenterName,
                                   WorkCenterType = wc.WorkCenterType,
                                   AreaId = area.AreaId,
                                   AreaCode = area.AreaCode,
                                   AreaName = area.AreaName
                               }).ToList();

            if (workCenters.Count == 0)
                return workCenters;

            var wcIds = workCenters.Select(a => a.WorkCenterId).ToList();

            var activeWorkOrders = (from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                                    where asgmt.RcdStatus == activeStatus && wcIds.Contains(asgmt.WorkCenterId)
                                    join wo in _DbContext.WorkOrder.AsNoTracking() on asgmt.WorkOrderId equals wo.WorkOrderId
                                    where wo.WorkOrderStatus == inProcess
                                    join inv in _DbContext.Inventory.AsNoTracking() on wo.ProductId equals inv.InventoryId into invGrp
                                    from inv in invGrp.DefaultIfEmpty()
                                    select new
                                    {
                                        asgmt.WorkCenterId,
                                        asgmt.RcdTimestamp,
                                        Item = new ActiveWorkOrderItemDto
                                        {
                                            WorkOrderId = wo.WorkOrderId,
                                            WorkOrderNo = wo.WorkOrderNo,
                                            WorkOrderStatus = wo.WorkOrderStatus,
                                            ProductId = wo.ProductId,
                                            ProductCode = inv != null ? inv.InventoryCode : "",
                                            ProductName = inv != null ? inv.InventoryName : "",
                                            Qty = wo.Qty,
                                            PlanStartAt = wo.PlanStartAt,
                                            PlanEndAt = wo.PlanEndAt
                                        }
                                    }).ToList();

            // 每个 WorkCenter 仅取最新指派的在制工单
            var activeByWc = activeWorkOrders
                .GroupBy(a => a.WorkCenterId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.RcdTimestamp).Select(x => x.Item).First());

            var hostEqs = (from asgmt in _DbContext.EqUnitAsgmt.AsNoTracking()
                           where asgmt.IsHost
                           join wu in _DbContext.WorkUnit.AsNoTracking() on asgmt.WorkUnitId equals wu.WorkUnitId
                           where wcIds.Contains(wu.WorkCenterId)
                           join eq in _DbContext.Eq.AsNoTracking() on asgmt.EqId equals eq.EqId
                           where eq.IsEnable
                           select new
                           {
                               wu.WorkCenterId,
                               eq.EqId,
                               eq.EqCode,
                               eq.EqName
                           }).ToList();

            // 每个 WorkCenter 仅取一台主设备
            var hostEqByWc = hostEqs
                .GroupBy(a => a.WorkCenterId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderBy(x => x.EqCode).First());

            var hostEqIds = hostEqByWc.Values.Select(a => a.EqId).Distinct().ToList();
            var factRunHours = hostEqIds.Count == 0
                ? new Dictionary<int, decimal>()
                : _DbContext.FactEq.AsNoTracking()
                    .Where(a => a.StatsDate == statsDateInt && hostEqIds.Contains(a.EqId))
                    .GroupBy(a => a.EqId)
                    .Select(g => new { EqId = g.Key, RunHours = g.Sum(x => x.RunHours) })
                    .ToDictionary(a => a.EqId, a => a.RunHours);

            var missingEqIds = hostEqIds.Where(id => !factRunHours.ContainsKey(id)).ToList();
            var concatRunHours = new Dictionary<int, decimal>();
            if (missingEqIds.Count > 0)
            {
                var segs = _DbContext.EqStatusConcat.AsNoTracking()
                    .Where(a => missingEqIds.Contains(a.EqId)
                                && a.StatsDate == day
                                && a.EqRunningStatus == runningStatus)
                    .Select(a => new { a.EqId, a.PeriodBeginDt, a.PeriodEndDt })
                    .ToList();

                foreach (var g in segs.GroupBy(a => a.EqId))
                {
                    decimal hours = 0;
                    foreach (var seg in g)
                    {
                        var begin = seg.PeriodBeginDt < dayBegin ? dayBegin : seg.PeriodBeginDt;
                        var end = seg.PeriodEndDt > dayEnd ? dayEnd : seg.PeriodEndDt;
                        if (end > begin)
                            hours += (decimal)(end - begin).TotalHours;
                    }
                    concatRunHours[g.Key] = hours;
                }
            }

            var hostByWc = hostEqByWc.ToDictionary(
                kv => kv.Key,
                kv => new HostEqItemDto
                {
                    EqId = kv.Value.EqId,
                    EqCode = kv.Value.EqCode,
                    EqName = kv.Value.EqName,
                    RunHours = factRunHours.TryGetValue(kv.Value.EqId, out var fh)
                        ? fh
                        : (concatRunHours.TryGetValue(kv.Value.EqId, out var ch) ? ch : 0m)
                });

            var kpiIndicatorIds = _DbContext.Indicator.AsNoTracking()
                .Where(a => a.IsKpi)
                .Select(a => a.IndicatorId)
                .ToHashSet();

            var cubes = kpiIndicatorIds.Count == 0
                ? new List<IndicatorCubeDto>()
                : _PerfAnalysisService.QueryIndicatorCube(new IndicatorCubeQueryDto
                {
                    TimeGranularity = (int)TimeGranularity.Day,
                    SpaceGranularity = (int)SpaceGranularity.WorkCenter,
                    DimArea = areaId,
                    BeginDate = dayBegin,
                    EndDate = dayEnd
                }).Where(a => kpiIndicatorIds.Contains(a.IndicatorId)
                              && a.DimWorkCenter.HasValue
                              && wcIds.Contains(a.DimWorkCenter.Value))
                .ToList();

            var kpiByWc = cubes
                .GroupBy(a => a.DimWorkCenter!.Value)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(c => new WorkCenterKpiItemDto
                    {
                        IndicatorId = c.IndicatorId,
                        IndicatorCode = c.IndicatorCode,
                        IndicatorName = c.IndicatorName,
                        IndicatorValue = c.IndicatorValue,
                        TargetValue = c.TargetValue,
                        WarringValue = c.WarringValue,
                        CriticalValue = c.CriticalValue
                    }).ToList());

            foreach (var wc in workCenters)
            {
                wc.ActiveWorkOrder = activeByWc.TryGetValue(wc.WorkCenterId, out var wo) ? wo : null;
                wc.HostEq = hostByWc.TryGetValue(wc.WorkCenterId, out var eq) ? eq : null;
                wc.Kpis = kpiByWc.TryGetValue(wc.WorkCenterId, out var kpis)
                    ? kpis
                    : new List<WorkCenterKpiItemDto>();
            }

            return workCenters;
        }

        public QueryResult<WorkOrderOverviewDto> GetAreaWorkOrderOverview(int areaId, QueryCondition queryCondition)
        {
            if (!_DbContext.Area.AsNoTracking().Any(a => a.AreaId == areaId))
                throw new BusinessException("区域不存在，请检查。");

            var activeStatus = (int)RcdStatus.Active;

            var query = from wo in _DbContext.WorkOrder.AsNoTracking()
                        join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId
                        where mo.AreaId == areaId
                        join area in _DbContext.Area.AsNoTracking() on mo.AreaId equals area.AreaId
                        join inv in _DbContext.Inventory.AsNoTracking() on wo.ProductId equals inv.InventoryId into invGrp
                        from inv in invGrp.DefaultIfEmpty()
                        join unit in _DbContext.Unit.AsNoTracking() on inv.MainUnitId equals unit.UnitId into unitGrp
                        from unit in unitGrp.DefaultIfEmpty()
                        join op in _DbContext.RoutingOperation.AsNoTracking() on wo.OperationId equals op.OperationId into opGrp
                        from op in opGrp.DefaultIfEmpty()
                        join asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                            on new { wo.WorkOrderId, RcdStatus = activeStatus }
                            equals new { asgmt.WorkOrderId, asgmt.RcdStatus } into asgmtGrp
                        from asgmt in asgmtGrp.DefaultIfEmpty()
                        join wc in _DbContext.WorkCenter.AsNoTracking() on asgmt.WorkCenterId equals wc.WorkCenterId into wcGrp
                        from wc in wcGrp.DefaultIfEmpty()
                        select new WorkOrderOverviewDto
                        {
                            WorkOrderId = wo.WorkOrderId,
                            WorkOrderNo = wo.WorkOrderNo,
                            WorkOrderStatus = wo.WorkOrderStatus,
                            WorkOrderType = wo.WorkOrderType,
                            WorkOrderDate = wo.WorkOrderDate,
                            OperationId = wo.OperationId,
                            OperationName = op != null ? op.OperationName : "",
                            ProductId = wo.ProductId,
                            ProductCode = inv != null ? inv.InventoryCode : "",
                            ProductName = inv != null ? inv.InventoryName : "",
                            ProductModelNo = inv != null ? inv.InventoryModelNo : "",
                            UnitName = unit != null ? unit.UnitName : "",
                            Qty = wo.Qty,
                            PlanStartAt = wo.PlanStartAt,
                            PlanEndAt = wo.PlanEndAt,
                            WorkCenterId = asgmt != null ? asgmt.WorkCenterId : 0,
                            WorkCenterCode = wc != null ? wc.WorkCenterCode : "",
                            WorkCenterName = wc != null ? wc.WorkCenterName : "",
                            AreaId = area.AreaId,
                            AreaCode = area.AreaCode,
                            AreaName = area.AreaName,
                            MfgOrderId = mo.MfgOrderId,
                            MfgOrderNo = mo.MfgOrderNo,
                            MfgOrderStatus = mo.MfgOrderStatus,
                            MfgOrderQty = mo.Qty,
                            MfgOrderPlanStartAt = mo.PlanStartAt,
                            MfgOrderPlanEndAt = mo.PlanEndAt,
                            StdHours = op != null && op.StandardTime > 0
                                ? op.StandardTime * wo.Qty / 3600m
                                : 0m,
                            GoodQty = _DbContext.WorkCpltOrder
                                .Where(c => c.WorkOrderId == wo.WorkOrderId && c.ProductId == wo.ProductId)
                                .Sum(c => (decimal?)c.Qty) ?? 0m,
                            OutputQty = (_DbContext.WorkCpltOrder
                                    .Where(c => c.WorkOrderId == wo.WorkOrderId && c.ProductId == wo.ProductId)
                                    .Sum(c => (decimal?)c.Qty) ?? 0m)
                                + (_DbContext.WorkCpltOrder
                                    .Where(c => c.WorkOrderId == wo.WorkOrderId && c.ProductId == wo.ProductId)
                                    .Sum(c => (decimal?)c.BadQty) ?? 0m)
                        };

            var result = query.ToQueryResultByCondition(queryCondition);
            FillWorkOrderMetrics(result?.Collection);
            return result;
        }

        private void FillWorkOrderMetrics(ICollection<WorkOrderOverviewDto> items)
        {
            if (items == null || items.Count == 0)
                return;

            var woIds = items.Select(a => a.WorkOrderId).Distinct().ToList();
            var standardTimeByWo = (from wo in _DbContext.WorkOrder.AsNoTracking()
                                    where woIds.Contains(wo.WorkOrderId)
                                    join op in _DbContext.RoutingOperation.AsNoTracking()
                                        on wo.OperationId equals op.OperationId into opGrp
                                    from op in opGrp.DefaultIfEmpty()
                                    select new
                                    {
                                        wo.WorkOrderId,
                                        StandardTime = op != null ? op.StandardTime : 0m
                                    }).ToDictionary(a => a.WorkOrderId, a => a.StandardTime);

            var opRcds = _DbContext.WorkOrderOpRcd.AsNoTracking()
                .Where(a => woIds.Contains(a.WorkOrderId))
                .OrderBy(a => a.OpDateTime)
                .Select(a => new { a.WorkOrderId, a.OpType, a.OpDateTime })
                .ToList()
                .GroupBy(a => a.WorkOrderId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var now = DateTime.Now;
            foreach (var item in items)
            {
                item.ActualHours = 0m;
                if (opRcds.TryGetValue(item.WorkOrderId, out var ops))
                {
                    DateTime? openStart = null;
                    foreach (var op in ops)
                    {
                        if (op.OpType == (int)WorkOrderOpType.Start || op.OpType == (int)WorkOrderOpType.Resume)
                        {
                            openStart ??= op.OpDateTime;
                        }
                        else if (op.OpType == (int)WorkOrderOpType.Suspend || op.OpType == (int)WorkOrderOpType.Close)
                        {
                            if (openStart.HasValue && op.OpDateTime > openStart.Value)
                            {
                                item.ActualHours += (decimal)(op.OpDateTime - openStart.Value).TotalHours;
                                openStart = null;
                            }
                        }
                    }

                    if (openStart.HasValue && now > openStart.Value)
                        item.ActualHours += (decimal)(now - openStart.Value).TotalHours;
                }

                standardTimeByWo.TryGetValue(item.WorkOrderId, out var standardTimeSec);
                item.StdQty = item.ActualHours > 0 && standardTimeSec > 0
                    ? item.ActualHours * 3600m / standardTimeSec
                    : 0m;
                item.QualityRate = item.OutputQty > 0 ? item.GoodQty / item.OutputQty : 0m;
                item.Uph = item.ActualHours > 0 ? item.OutputQty / item.ActualHours : 0m;
            }
        }

        private static int ToStatsDate(DateOnly day) => day.Year * 10000 + day.Month * 100 + day.Day;
    }
}
