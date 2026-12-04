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

        public List<WorkCenterOverviewDto> GetAreaWorkCenterOverview(string areaIds)
        {
            var areaIdList = areaIds.Split(',').Select(int.Parse).ToList();
            var areas = _DbContext.Area.AsNoTracking()
                .Where(a => areaIdList.Contains(a.AreaId)).ToList();
            if (areas == null || areaIdList.Count == 0)
                throw new BusinessException("区域不存在，请检查。");

            var day = DateOnly.FromDateTime(DateTime.Today);
            var dayBegin = day.ToDateTime(TimeOnly.MinValue);
            var dayEnd = day.ToDateTime(TimeOnly.MaxValue);
            var activeStatus = (int)RcdStatus.Active;
            var inProcess = (int)WorkOrderStatus.InProcess;

            var workCenters = (from wc in _DbContext.WorkCenter.Include(m => m.Area).AsNoTracking()
                               where areaIdList.Contains(wc.AreaId)
                               orderby wc.WorkCenterCode
                               select new WorkCenterOverviewDto
                               {
                                   WorkCenterId = wc.WorkCenterId,
                                   WorkCenterCode = wc.WorkCenterCode,
                                   WorkCenterName = wc.WorkCenterName,
                                   WorkCenterType = wc.WorkCenterType,
                                   AreaId = wc.Area.AreaId,
                                   AreaCode = wc.Area.AreaCode,
                                   AreaName = wc.Area.AreaName
                               }).ToList();

            if (workCenters.Count == 0)
                return workCenters;

            var wcIds = workCenters.Select(a => a.WorkCenterId).ToList();

            var activeWorkOrders = (from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                                    where asgmt.RcdStatus == activeStatus && wcIds.Contains(asgmt.WorkCenterId)
                                    join wo in _DbContext.WorkOrder.Include(m => m.Operation).AsNoTracking() on asgmt.WorkOrderId equals wo.WorkOrderId
                                    where wo.WorkOrderStatus == inProcess
                                    join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId
                                    join inv in _DbContext.Inventory.AsNoTracking() on wo.ProductId equals inv.InventoryId into invGrp
                                    from inv in invGrp.DefaultIfEmpty()
                                    select new
                                    {
                                        asgmt.WorkCenterId,
                                        asgmt.RcdTimestamp,
                                        wo.WorkOrderId,
                                        wo.WorkOrderNo,
                                        wo.WorkOrderStatus,
                                        mo.MfgOrderId,
                                        mo.MfgOrderNo,
                                        wo.ProductId,
                                        ProductCode = inv != null ? inv.InventoryCode : "",
                                        ProductName = inv != null ? inv.InventoryName : "",
                                        wo.Qty,
                                        wo.PlanStartAt,
                                        wo.PlanEndAt,
                                        wo.Operation.StandardTime
                                    }).ToList();

            // 每个 WorkCenter 仅取最新指派的在制工单
            var activeByWc = activeWorkOrders
                .GroupBy(a => a.WorkCenterId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.RcdTimestamp).First());

            var activeWoIds = activeByWc.Values.Select(a => a.WorkOrderId).Distinct().ToList();
            var cpltByWo = activeWoIds.Count == 0
                ? new Dictionary<(int WorkOrderId, int ProductId), decimal>()
                : _DbContext.WorkCpltOrder.AsNoTracking()
                    .Where(a => activeWoIds.Contains(a.WorkOrderId))
                    .GroupBy(a => new { a.WorkOrderId, a.ProductId })
                    .Select(g => new { g.Key.WorkOrderId, g.Key.ProductId, CpltQty = g.Sum(x => x.Qty) })
                    .ToDictionary(a => (a.WorkOrderId, a.ProductId), a => a.CpltQty);

            // 主机：工作单元编码最大 → 优先 IsHost（与开动率/FactEq 口径一致）
            var wuByWc = _DbContext.WorkUnit.AsNoTracking()
                .Where(u => wcIds.Contains(u.WorkCenterId))
                .AsEnumerable()
                .GroupBy(u => u.WorkCenterId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(u => u.WorkUnitCode).First());
            var selectedWuIds = wuByWc.Values.Select(u => u.WorkUnitId).ToList();
            var asgmtRows = selectedWuIds.Count == 0
                ? new List<EqUnitAsgmt>()
                : _DbContext.EqUnitAsgmt.AsNoTracking()
                    .Where(a => selectedWuIds.Contains(a.WorkUnitId))
                    .ToList();
            var pickedAsgmtByWu = asgmtRows
                .GroupBy(a => a.WorkUnitId)
                .ToDictionary(
                    g => g.Key,
                    g => EqStatusTimelineService.PickByHostThenId(g.ToList(), a => a.Id, a => a.IsHost));
            var hostEqIds = pickedAsgmtByWu.Values.Where(a => a != null).Select(a => a.EqId).Distinct().ToList();
            var hostEqEntities = hostEqIds.Count == 0
                ? new List<Eq>()
                : _DbContext.Eq.AsNoTracking().Where(e => hostEqIds.Contains(e.EqId) && e.IsEnable).ToList();
            var eqById = hostEqEntities.ToDictionary(e => e.EqId);
            var hostEqByWc = new Dictionary<int, Eq>();
            foreach (var kv in wuByWc)
            {
                if (!pickedAsgmtByWu.TryGetValue(kv.Value.WorkUnitId, out var asgmt) || asgmt == null)
                    continue;
                if (eqById.TryGetValue(asgmt.EqId, out var eq))
                    hostEqByWc[kv.Key] = eq;
            }

            var imageByEqId = hostEqIds.Count == 0
                ? new Dictionary<int, string>()
                : _DbContext.Attachment.AsNoTracking()
                    .Where(a => a.SourceType == "Eq" && hostEqIds.Contains(a.SourceId))
                    .AsEnumerable()
                    .GroupBy(a => a.SourceId)
                    .ToDictionary(g => g.Key, g => g.First().ServerPath ?? "");

            var digitalEntityIds = hostEqEntities.Select(e => e.DigitalEntityId).Distinct().ToList();
            var alarmRowsByEqId = BuildActiveAlarmIndex(hostEqIds, digitalEntityIds);

            var kpiCodes = new HashSet<string>(StringComparer.Ordinal)
            {
                "CycleTime",
                "AvailabilityRate",
                "PerformanceRate",
                "Oee",
                "ProdAchvRate",
                "ProdOnTimeRate",
                "Ope",
                "Pph",
                "Fapr",
                "Ppr",
                "Mtbf",
                "Mttr"
            };
            var cubes = new List<IndicatorCubeDto>();
            foreach (var areaId in areaIdList)
            {
                var cubes_tmp = _PerfAnalysisService.QueryIndicatorCube(new IndicatorCubeQueryDto
                {
                    TimeGranularity = (int)TimeGranularity.Day,
                    SpaceGranularity = (int)SpaceGranularity.WorkCenter,
                    DimArea = areaId,
                    BeginDate = dayBegin,
                    EndDate = dayEnd
                }).Where(a => kpiCodes.Contains(a.IndicatorCode)
                              && a.DimWorkCenter.HasValue
                              && wcIds.Contains(a.DimWorkCenter.Value)).ToList();
                if (cubes_tmp != null && cubes_tmp.Count > 0)
                {
                    cubes.AddRange(cubes_tmp);
                }
            }

            var kpiByWc = cubes
                .GroupBy(a => a.DimWorkCenter!.Value)
                .ToDictionary(
                    g => g.Key,
                    g => g.GroupBy(c => c.IndicatorCode)
                        .ToDictionary(x => x.Key, x => x.First().IndicatorValue));

            foreach (var wc in workCenters)
            {
                if (activeByWc.TryGetValue(wc.WorkCenterId, out var wo))
                {
                    wc.WorkOrderId = wo.WorkOrderId;
                    wc.WorkOrderNo = wo.WorkOrderNo;
                    wc.WorkOrderStatus = wo.WorkOrderStatus;
                    wc.MfgOrderId = wo.MfgOrderId;
                    wc.MfgOrderNo = wo.MfgOrderNo;
                    wc.ProductId = wo.ProductId;
                    wc.ProductCode = wo.ProductCode;
                    wc.ProductName = wo.ProductName;
                    wc.Qty = wo.Qty;
                    wc.CpltQty = cpltByWo.TryGetValue((wo.WorkOrderId, wo.ProductId), out var cplt) ? cplt : 0m;
                    wc.PlanStartAt = wo.PlanStartAt;
                    wc.PlanEndAt = wo.PlanEndAt;
                    wc.StandardTime = wo.StandardTime;
                }

                if (hostEqByWc.TryGetValue(wc.WorkCenterId, out var eq))
                {
                    wc.EqId = eq.EqId;
                    wc.EqCode = eq.EqCode;
                    wc.EqName = eq.EqName;
                    wc.EqSpec = eq.EqSpec ?? "";
                    wc.EqStatus = eq.EqStatus;
                    if (imageByEqId.TryGetValue(eq.EqId, out var img))
                        wc.WorkCenterImage = img;
                    if (alarmRowsByEqId != null && alarmRowsByEqId.TryGetValue(eq.EqId, out var alarms))
                        wc.ActiveAlarms = alarms;
                }
                else
                {
                    // 无主机：按未联网展示
                    wc.EqStatus = 0;
                }

                if (kpiByWc.TryGetValue(wc.WorkCenterId, out var kpis))
                {
                    if (kpis.TryGetValue("CycleTime", out var cycleTime))
                        wc.CycleTime = cycleTime;
                    if (kpis.TryGetValue("AvailabilityRate", out var availabilityRate))
                        wc.AvailabilityRate = availabilityRate;
                    if (kpis.TryGetValue("PerformanceRate", out var performanceRate))
                        wc.PerformanceRate = performanceRate;
                    if (kpis.TryGetValue("Oee", out var oee))
                        wc.Oee = oee;
                    if (kpis.TryGetValue("ProdAchvRate", out var prodAchvRate))
                        wc.ProdAchvRate = prodAchvRate;
                    if (kpis.TryGetValue("ProdOnTimeRate", out var prodOnTimeRate))
                        wc.ProdOnTimeRate = prodOnTimeRate;
                    if (kpis.TryGetValue("Ope", out var ope))
                        wc.Ope = ope;
                    if (kpis.TryGetValue("Pph", out var pph))
                        wc.Pph = pph;
                    if (kpis.TryGetValue("Fapr", out var fapr))
                        wc.Fapr = fapr;
                    if (kpis.TryGetValue("Ppr", out var ppr))
                        wc.Ppr = ppr;
                    if (kpis.TryGetValue("Mtbf", out var mtbf))
                        wc.Mtbf = mtbf;
                    if (kpis.TryGetValue("Mttr", out var mttr))
                        wc.Mttr = mttr;
                }
            }

            return workCenters;
        }

        /// <summary>
        /// 主机 Alarming 参数中实时值为真的项。
        /// </summary>
        private Dictionary<int, List<WorkCenterActiveAlarmDto>> BuildActiveAlarmIndex(
            List<int> hostEqIds,
            List<int> digitalEntityIds)
        {
            var result = new Dictionary<int, List<WorkCenterActiveAlarmDto>>();
            if (hostEqIds == null || hostEqIds.Count == 0 || digitalEntityIds == null || digitalEntityIds.Count == 0)
                return result;

            var alarmRows = (
                from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                join t in _DbContext.DigitalEntityParamType.AsNoTracking() on b.DigitalEntityParamTypeId equals t.DigitalEntityParamTypeId
                join p in _DbContext.Param.AsNoTracking() on a.ParamId equals p.ParamId
                join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                join c in _DbContext.DigitalEntityParamClass.AsNoTracking() on b.DigitalEntityParamClassId equals c.DigitalEntityParamClassId
                where hostEqIds.Contains(d.EqId)
                      && t.DigitalEntityParamTypeCode == "Alarming"
                      && a.TagId > 0
                select new
                {
                    d.EqId,
                    a.TagId,
                    p.ParamCode,
                    p.ParamName,
                    c.DigitalEntityParamClassCode
                }
            ).ToList();
            if (alarmRows.Count == 0)
                return result;

            var newestList = IIoT.DataPool.Instance.NewestTagList;
            if (newestList == null || newestList.Count == 0)
                return result;

            var newestByTagId = newestList
                .GroupBy(a => a.TagId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var row in alarmRows)
            {
                if (!newestByTagId.TryGetValue(row.TagId, out var tag) || tag == null)
                    continue;
                if (!IsActiveAlarmValue(tag.RealtimeValue))
                    continue;

                if (!result.TryGetValue(row.EqId, out var list))
                {
                    list = new List<WorkCenterActiveAlarmDto>();
                    result[row.EqId] = list;
                }

                list.Add(new WorkCenterActiveAlarmDto
                {
                    ParamCode = row.ParamCode,
                    ParamName = row.ParamName,
                    ParamClassCode = row.DigitalEntityParamClassCode,
                    TagId = row.TagId,
                    RealtimeValue = tag.RealtimeValue
                });
            }

            return result;
        }

        private static bool IsActiveAlarmValue(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return false;

            var text = value.Trim();
            if (text.Equals("true", StringComparison.OrdinalIgnoreCase))
                return true;
            if (text.Equals("false", StringComparison.OrdinalIgnoreCase))
                return false;
            if (decimal.TryParse(text, System.Globalization.NumberStyles.Number,
                    System.Globalization.CultureInfo.InvariantCulture, out var number))
                return number != 0m;

            return false;
        }

        public QueryResult<WorkOrderOverviewDto> GetAreaWorkOrderOverview(string areaIds, QueryCondition queryCondition)
        {
            var areaIdList = areaIds.Split(',').Select(int.Parse).ToList();

            if (!_DbContext.Area.AsNoTracking().Any(a => areaIdList.Contains(a.AreaId)))
                throw new BusinessException("区域不存在，请检查。");

            var activeStatus = (int)RcdStatus.Active;

            var query = from wo in _DbContext.WorkOrder.AsNoTracking()
                        join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId
                        join area in _DbContext.Area.AsNoTracking() on mo.AreaId equals area.AreaId
                        join dept in _DbContext.Department.AsNoTracking() on mo.DeptId equals dept.DeptId into deptGrp
                        from dept in deptGrp.DefaultIfEmpty()
                        join inv in _DbContext.Inventory.AsNoTracking() on wo.ProductId equals inv.InventoryId into invGrp
                        from inv in invGrp.DefaultIfEmpty()
                        join unit in _DbContext.Unit.AsNoTracking() on inv.MainUnitId equals unit.UnitId into unitGrp
                        from unit in unitGrp.DefaultIfEmpty()
                        join op in _DbContext.RoutingOperation.AsNoTracking() on wo.OperationId equals op.OperationId into opGrp
                        from op in opGrp.DefaultIfEmpty()
                        join asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking() on new { wo.WorkOrderId, RcdStatus = activeStatus } equals new { asgmt.WorkOrderId, asgmt.RcdStatus } into asgmtGrp
                        from asgmt in asgmtGrp.DefaultIfEmpty()
                        join wc in _DbContext.WorkCenter.Include(m => m.Area).AsNoTracking() on asgmt.WorkCenterId equals wc.WorkCenterId into wcGrp
                        from wc in wcGrp.DefaultIfEmpty()
                        where wc != null && areaIdList.Contains(wc.AreaId)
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
                            AreaId = wc != null ? wc.AreaId : 0,
                            AreaCode = wc != null ? wc.Area.AreaCode : "",
                            AreaName = wc != null ? wc.Area.AreaName : "",
                            MfgOrderId = mo.MfgOrderId,
                            MfgOrderNo = mo.MfgOrderNo,
                            DeptId = mo.DeptId,
                            DeptName = dept != null ? dept.DeptName : "",
                            MfgOrderStatus = mo.MfgOrderStatus,
                            MfgOrderQty = mo.Qty,
                            MfgOrderPlanStartAt = mo.PlanStartAt,
                            MfgOrderPlanEndAt = mo.PlanEndAt,
                            StdHours = op != null ? (op.LaborTime + op.StandardTime) * wo.Qty / 3600m : 0m,
                            GoodQty = _DbContext.WorkCpltOrder
                                .Where(c => c.WorkOrderId == wo.WorkOrderId && c.ProductId == wo.ProductId)
                                .Sum(c => (decimal?)c.Qty) ?? 0m,
                            OutputQty = (_DbContext.WorkCpltOrder
                                    .Where(c => c.WorkOrderId == wo.WorkOrderId && c.ProductId == wo.ProductId)
                                    .Sum(c => (decimal?)c.Qty) ?? 0m) + (_DbContext.WorkCpltOrder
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
                                        StandardTime = op != null ? (op.StandardTime + op.LaborTime) : 0m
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
                        else if (op.OpType == (int)WorkOrderOpType.Suspend || op.OpType == (int)WorkOrderOpType.Complete || op.OpType == (int)WorkOrderOpType.Close)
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
                item.StdUph = item.StdHours > 0 ? item.StdQty / item.StdHours : 0m;

                if (item.WorkOrderStatus == (int)WorkOrderStatus.InProcess)
                {
                    if (item.Uph > 0)
                    {
                        var remainQty = item.Qty - item.OutputQty;
                        item.EstCompleteAt = remainQty > 0
                            ? now.AddHours((double)(remainQty / item.Uph))
                            : now;
                    }
                    else if (item.Qty > 0 && item.StdHours > 0)
                    {
                        var remainRatio = 1m - item.OutputQty / item.Qty;
                        item.EstCompleteAt = remainRatio > 0
                            ? now.AddHours((double)(item.StdHours * remainRatio))
                            : now;
                    }
                }
            }
        }

    }
}
