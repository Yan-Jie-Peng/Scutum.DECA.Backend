using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Scutum.Service
{
    /// <summary>
    /// 排产服务：根据生产计划输入项与排产因子拆分并排布工单
    /// </summary>
    public class ApsService : IApsService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly IHttpContextAccessor _httpContext;

        public ApsService(ScutumContext context, IOptions<AppSettingArgs> settings, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _Appsetting = settings;
            _httpContext = httpContext;
        }

        #region ProdPlan

        /// <summary>
        /// 生成排产计划：按工艺路线拆分工单并按时段排布，考虑已存在工单与休息日
        /// </summary>
        public int GenerateProdPlan(ProdPlanDto prodPlanDto)
        {
            if (prodPlanDto?.ProdPlanInputItems == null || prodPlanDto.ProdPlanInputItems.Count == 0)
                throw new BusinessException("排产输入项不能为空");

            using var ts = _DbContext.Database.BeginTransaction();
            try
            {
                ProdPlan plan;
                DateOnly planDate = prodPlanDto.ProdPlanDate != default ? prodPlanDto.ProdPlanDate : DateOnly.FromDateTime(DateTime.Today);

                if (prodPlanDto.ProdPlanId > 0)
                {
                    plan = _DbContext.ProdPlan
                        .Include(p => p.ProdPlanInput)
                        .Include(p => p.ApsFactorItem)
                        .FirstOrDefault(p => p.ProdPlanId == prodPlanDto.ProdPlanId);
                    if (plan == null)
                        throw new BusinessException("生产计划不存在");

                    // 重排时删除本计划产生的、仍为创建状态的工单及输出关联
                    var existingOutputs = _DbContext.ProdPlanOutput
                        .Where(o => o.ProdPlanId == plan.ProdPlanId)
                        .ToList();
                    var woIdsToRemove = existingOutputs
                        .Select(o => o.WorkOrderId)
                        .ToHashSet();
                    var workOrdersToRemove = _DbContext.WorkOrder
                        .Where(wo => woIdsToRemove.Contains(wo.WorkOrderId) && wo.WorkOrderStatus == WorkOrderStatus.Created.ToInt32())
                        .ToList();
                    foreach (var wo in workOrdersToRemove)
                        _DbContext.WorkOrder.Remove(wo);
                    _DbContext.ProdPlanOutput.RemoveRange(existingOutputs);
                    _DbContext.SaveChanges();

                    // 更新计划头与输入、排产因子
                    plan.ProdPlanDate = planDate;
                    plan.Memo = prodPlanDto.Memo ?? plan.Memo;
                    _DbContext.ProdPlanInput.RemoveRange(plan.ProdPlanInput);
                    _DbContext.ApsFactorItem.RemoveRange(plan.ApsFactorItem);
                }
                else
                {
                    var planNo = $"PP{planDate:yyyyMMdd}-{DateTime.Now:HHmmss}";
                    if (_DbContext.ProdPlan.Any(p => p.ProdPlanNo == planNo))
                        planNo = $"PP{planDate:yyyyMMdd}-{DateTime.Now:HHmmss}-{new Random().Next(100, 999)}";

                    plan = new ProdPlan
                    {
                        ProdPlanNo = planNo,
                        ProdPlanDate = planDate,
                        LastUpdatedBy = prodPlanDto.LastUpdatedBy,
                        LastUpdatedDateTime = prodPlanDto.LastUpdatedDateTime != default ? prodPlanDto.LastUpdatedDateTime : DateTime.Now,
                        Memo = prodPlanDto.Memo ?? ""
                    };
                    _DbContext.ProdPlan.Add(plan);
                    _DbContext.SaveChanges();
                }

                // 保存输入项
                foreach (var item in prodPlanDto.ProdPlanInputItems)
                {
                    _DbContext.ProdPlanInput.Add(new ProdPlanInput
                    {
                        ProdPlanId = plan.ProdPlanId,
                        MfgOrderId = item.MfgOrderId,
                        Priority = item.Priority
                    });
                }

                // 保存排产因子（按列表顺序为优先级）
                if (prodPlanDto.ApsFactorItems != null)
                {
                    int priority = 1;
                    foreach (var factor in prodPlanDto.ApsFactorItems)
                    {
                        _DbContext.ApsFactorItem.Add(new ApsFactorItem
                        {
                            ProductionPlanId = plan.ProdPlanId,
                            ApsFactor = factor.ApsFactor,
                            Priority = priority++
                        });
                    }
                }

                _DbContext.SaveChanges();

                // 加载参与排产的制造订单及工艺路线、工序
                var mfgOrderIds = prodPlanDto.ProdPlanInputItems.Select(x => x.MfgOrderId).Distinct().ToList();
                var mfgOrders = _DbContext.MfgOrder
                    //.Include(m => m.Routing)
                    //    .ThenInclude(r => r.RoutingOperation)
                    //        .ThenInclude(ro => ro.RoutingOutputAsgmt)
                    //.Include(m => m.Routing)
                    //    .ThenInclude(r => r.RoutingOperation)
                    //        .ThenInclude(ro => ro.RoutingCenterAsgmt)
                    .Where(m => mfgOrderIds.Contains(m.MfgOrderId))
                    .ToList();

                //if (mfgOrders.Any(m => m.Routing?.RoutingOperation == null || !m.Routing.RoutingOperation.Any()))
                //    throw new BusinessException("存在未配置工艺路线或工序的制造订单");

                //var opWithoutCenter = mfgOrders
                //    .SelectMany(m => m.Routing.RoutingOperation)
                //    .FirstOrDefault(ro => ro.RoutingCenterAsgmt == null || !ro.RoutingCenterAsgmt.Any());
                //if (opWithoutCenter != null)
                //    throw new BusinessException($"工序【{opWithoutCenter.OperationName}】未配置工作中心（RoutingCenterAsgmt），无法排产");

                // 排产因子开关
                var apsFactors = prodPlanDto.ApsFactorItems?.Select(f => f.ApsFactor).ToHashSet() ?? new HashSet<int>();
                var hasOrderDelivery = apsFactors.Contains(ApsFactor.OrderDelivery.ToInt32());   // 100 交期达成
                var hasOrderPriority = apsFactors.Contains(ApsFactor.OrderPriority.ToInt32()); // 200 订单优先级
                var hasWorkloadBalance = apsFactors.Contains(ApsFactor.WorkloadBalance.ToInt32()); // 300 工时均衡
                var hasWipReduction = apsFactors.Contains(ApsFactor.Wip.ToInt32());             // 500 降低在制品，上工序做完下工序开始
                var inputPriorityByMfg = prodPlanDto.ProdPlanInputItems
                    .ToDictionary(x => x.MfgOrderId, x => x.Priority);

                // 工单耗时 = SetupTime + StandardTime*数量 + TeardownTime（秒）
                var candidates = new List<(MfgOrder mo, RoutingOperation op, int durationSeconds, int laborSeconds)>();
                //foreach (var mo in mfgOrders)
                //{
                //    foreach (var op in mo.Routing.RoutingOperation.OrderBy(o => o.OperationSn))
                //    {
                //        int duration = op.SetupTime + (int)Math.Ceiling(op.StandardTime * (double)mo.Qty) + op.TeardownTime;
                //        if (duration <= 0) duration = 1;
                //        int labor = (int)Math.Ceiling((op.LaborTime <= 0 ? op.StandardTime : op.LaborTime) * (double)mo.Qty);
                //        if (labor <= 0) labor = duration;
                //        candidates.Add((mo, op, duration, labor));
                //    }
                //}

                // 排产因子 200：订单优先级高的先排；500：同一订单内工序连续（先 MfgOrderId 再 OperationSn）
                if (hasOrderPriority)
                {
                    candidates = candidates
                        .OrderByDescending(c => inputPriorityByMfg.GetValueOrDefault(c.mo.MfgOrderId, 0))
                        .ThenBy(c => c.mo.EndDateTime)
                        .ThenBy(c => c.mo.MfgOrderId)
                        .ThenBy(c => c.op.OperationSn)
                        .ToList();
                }
                else
                {
                    candidates = candidates
                        .OrderBy(c => c.mo.EndDateTime)
                        .ThenBy(c => c.mo.MfgOrderId)
                        .ThenBy(c => c.op.OperationSn)
                        .ToList();
                }

                // 时间范围与工作日历
                var rangeStart = mfgOrders.Min(m => m.StartDateTime);
                var rangeEnd = mfgOrders.Max(m => m.EndDateTime);
                if (rangeEnd <= rangeStart)
                    rangeEnd = rangeStart.AddDays(30);

                var holidayDates = _DbContext.WorkingCalendar
                    .Where(w => w.TargetDate >= DateOnly.FromDateTime(rangeStart) && w.TargetDate <= DateOnly.FromDateTime(rangeEnd) && w.IsLegalHoliday)
                    .Select(w => w.TargetDate)
                    .ToHashSet();

                // 已占用时段：该时间范围内已存在的工单（不含本次将要删除的）
                var existingRanges = _DbContext.WorkOrder
                    .Where(wo => wo.StartDateTime < rangeEnd && wo.EndDateTime > rangeStart)
                    .Select(wo => new { wo.StartDateTime, wo.EndDateTime })
                    .ToList()
                    .Select(x => (x.StartDateTime, x.EndDateTime))
                    .ToList();

                // 工时均衡(300)：统计每日已用工时（已有工单），排产时尽量使每日工时趋于平衡
                var dailyLaborSeconds = new Dictionary<DateOnly, int>();
                if (hasWorkloadBalance)
                {
                    var existingWos = _DbContext.WorkOrder
                        .Include(wo => wo.Operation)
                        .Where(wo => wo.StartDateTime < rangeEnd && wo.EndDateTime > rangeStart)
                        .ToList();
                    foreach (var wo in existingWos)
                    {
                        var d = DateOnly.FromDateTime(wo.StartDateTime);
                        if (holidayDates.Contains(d)) continue;
                        int labor = wo.Operation != null
                            ? (int)Math.Ceiling((wo.Operation.LaborTime <= 0 ? wo.Operation.StandardTime : wo.Operation.LaborTime) * (double)wo.Qty)
                            : (int)(wo.EndDateTime - wo.StartDateTime).TotalSeconds;
                        if (labor <= 0) labor = (int)(wo.EndDateTime - wo.StartDateTime).TotalSeconds;
                        dailyLaborSeconds[d] = dailyLaborSeconds.GetValueOrDefault(d) + labor;
                    }
                }

                var workDaysCount = 0;
                for (var d = DateOnly.FromDateTime(rangeStart); d <= DateOnly.FromDateTime(rangeEnd); d = d.AddDays(1))
                {
                    if (!holidayDates.Contains(d)) workDaysCount++;
                }
                if (workDaysCount <= 0) workDaysCount = 1;
                var totalNewLabor = hasWorkloadBalance ? candidates.Sum(c => c.laborSeconds) : 0;
                var avgLaborPerDay = hasWorkloadBalance ? (double)totalNewLabor / workDaysCount : 0;

                // 前向排程：按候选顺序依次放置到可用时段（工作日、不重叠），支持交期约束与工时均衡
                var workOrderTypeId = _DbContext.WorkOrderType.OrderBy(t => t.WorkOrderTypeId).Select(t => t.WorkOrderTypeId).FirstOrDefault();
                if (workOrderTypeId == 0)
                    throw new BusinessException("系统中未配置工单类型，无法生成工单");

                var currentTime = rangeStart;
                var planOutputs = new List<ProdPlanOutput>();
                // 500 降低在制品：同一订单上工序结束时间，下工序不得早于此时开始
                var lastOpEndByMfgOrderId = new Dictionary<int, DateTime>();

                foreach (var (mo, op, durationSeconds, laborSeconds) in candidates)
                {
                    var duration = TimeSpan.FromSeconds(durationSeconds);
                    DateTime start;
                    DateTime end;
                    DateTime? minStartForOrder = null;
                    if (hasWipReduction && lastOpEndByMfgOrderId.TryGetValue(mo.MfgOrderId, out var lastEnd))
                        minStartForOrder = lastEnd;

                    if (hasWorkloadBalance && avgLaborPerDay > 0)
                    {
                        // 工时均衡：在可选工作日内选择当前工时最少的那天放置，使每日工时趋于平衡
                        (start, end) = FindBestSlotForWorkloadBalance(
                            rangeStart, rangeEnd, duration, laborSeconds, existingRanges, holidayDates,
                            dailyLaborSeconds, hasOrderDelivery ? mo.EndDateTime : (DateTime?)null, avgLaborPerDay, minStartForOrder);
                    }
                    else
                    {
                        start = currentTime;
                        if (minStartForOrder.HasValue && start < minStartForOrder.Value)
                            start = minStartForOrder.Value;
                        end = start + duration;
                        // 跳过休息日
                        while (holidayDates.Contains(DateOnly.FromDateTime(start)))
                            start = start.Date.AddDays(1).Date;
                        if (start.TimeOfDay == TimeSpan.Zero)
                            start = start.Date.AddHours(8);
                        end = start + duration;

                        // 与已占用时段不重叠：若重叠则顺延
                        bool overlaps;
                        do
                        {
                            overlaps = false;
                            foreach (var (s, e) in existingRanges)
                            {
                                if (start < e && end > s)
                                {
                                    start = e;
                                    end = start + duration;
                                    overlaps = true;
                                    break;
                                }
                            }
                        } while (overlaps);

                        // 若跨休息日，将开始时间挪到下一工作日
                        var startDate = DateOnly.FromDateTime(start);
                        while (holidayDates.Contains(startDate))
                        {
                            var nextDay = startDate.AddDays(1);
                            start = nextDay.ToDateTime(new TimeOnly(8, 0));
                            end = start + duration;
                            startDate = DateOnly.FromDateTime(start);
                        }
                    }

                    // ApsFactor 100 交期达成：工单结束时间不可超出 MfgOrder.EndDateTime
                    if (hasOrderDelivery && end > mo.EndDateTime)
                    {
                        end = mo.EndDateTime;
                        start = end - duration;
                        // 若因交期前移导致与已有时段重叠，尝试再前移
                        bool overlapWithExisting;
                        do
                        {
                            overlapWithExisting = false;
                            foreach (var (s, e) in existingRanges)
                            {
                                if (start < e && end > s)
                                {
                                    start = s - duration;
                                    end = start + duration;
                                    overlapWithExisting = true;
                                    break;
                                }
                            }
                        } while (overlapWithExisting);
                        if (start < rangeStart)
                            throw new BusinessException($"制造订单 {mo.MfgOrderNo} 在交期 {mo.EndDateTime:yyyy-MM-dd} 前无法排下所有工序，请放宽交期或减少数量");
                    }

                    currentTime = end;
                    existingRanges.Add((start, end));
                    if (hasWorkloadBalance)
                    {
                        var day = DateOnly.FromDateTime(start);
                        if (!holidayDates.Contains(day))
                            dailyLaborSeconds[day] = dailyLaborSeconds.GetValueOrDefault(day) + laborSeconds;
                    }
                    if (hasWipReduction)
                        lastOpEndByMfgOrderId[mo.MfgOrderId] = end;

                    var workOrderNo = $"PP{plan.ProdPlanId}-MO{mo.MfgOrderId}-OP{op.OperationSn}-{start:yyyyMMddHHmm}";
                    if (_DbContext.WorkOrder.Any(w => w.WorkOrderNo == workOrderNo))
                        workOrderNo = $"{workOrderNo}-{Guid.NewGuid().ToString("N").Substring(0, 6)}";

                    // ProductId：工序的 RoutingOutputAsgmt 有指定则用其 ProductId，否则用制造订单的 ProductId
                    var productId = op.RoutingOutputAsgmt?.FirstOrDefault()?.ProductId ?? mo.ProductId;

                    var wo = new WorkOrder
                    {
                        MfgOrderId = mo.MfgOrderId,
                        WorkOrderTypeId = workOrderTypeId,
                        OperationId = op.OperationId,
                        ProductId = productId,
                        WorkOrderNo = workOrderNo,
                        WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                        WorkOrderDate = DateOnly.FromDateTime(start),
                        Qty = mo.Qty,
                        StartDateTime = start,
                        EndDateTime = end,
                        Memo = $"排产计划{plan.ProdPlanNo}"
                    };
                    _DbContext.WorkOrder.Add(wo);
                    _DbContext.SaveChanges();

                    // 工单的 WorkCenter 根据工序的 RoutingCenterAsgmt 选择，保存于 WorkOrderAsgmt（仅指定一个 WorkCenter）
                    var workCenterId = op.RoutingCenterAsgmt?.FirstOrDefault()?.WorkCenterId ?? 0;
                    if (workCenterId != 0)
                    {
                        _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt
                        {
                            WorkOrderId = wo.WorkOrderId,
                            WorkCenterId = workCenterId,
                            RcdStatus = 1,
                            RcdTimestamp = DateTime.Now
                        });
                        _DbContext.SaveChanges();
                    }

                    _DbContext.WorkOrderTransRcd.Add(new WorkOrderTransRcd
                    {
                        WorkOrderId = wo.WorkOrderId,
                        WorkOrderStatus = WorkOrderStatus.Created.ToInt32(),
                        OpUserId = plan.LastUpdatedBy,
                        OpDateTime = DateTime.Now
                    });

                    planOutputs.Add(new ProdPlanOutput { ProdPlanId = plan.ProdPlanId, WorkOrderId = wo.WorkOrderId });
                }

                foreach (var o in planOutputs)
                    _DbContext.ProdPlanOutput.Add(o);

                _DbContext.SaveChanges();
                ts.Commit();
                return plan.ProdPlanId;
            }
            catch (Exception)
            {
                ts.Rollback();
                throw;
            }
        }

        /// <summary>
        /// 工时均衡：在时间范围内找一天“当前工时”最小且能放下该工单的时段，使每日工时趋于平衡。
        /// <param name="minStartForOrder">500 降低在制品时，本订单上工序结束时间，本工单不得早于此开始</param>
        /// </summary>
        private static (DateTime start, DateTime end) FindBestSlotForWorkloadBalance(
            DateTime rangeStart, DateTime rangeEnd, TimeSpan duration, int laborSeconds,
            List<(DateTime s, DateTime e)> existingRanges, HashSet<DateOnly> holidayDates,
            Dictionary<DateOnly, int> dailyLaborSeconds, DateTime? maxEndDateTime, double avgLaborPerDay,
            DateTime? minStartForOrder = null)
        {
            DateTime? bestStart = null;
            DateTime? bestEnd = null;
            int bestDayLabor = int.MaxValue;

            for (var d = DateOnly.FromDateTime(rangeStart); d <= DateOnly.FromDateTime(rangeEnd); d = d.AddDays(1))
            {
                if (holidayDates.Contains(d)) continue;
                if (minStartForOrder.HasValue && d < DateOnly.FromDateTime(minStartForOrder.Value)) continue;
                var dayStart = d.ToDateTime(new TimeOnly(8, 0));
                if (dayStart < rangeStart) continue;
                var start = dayStart;
                if (minStartForOrder.HasValue && d == DateOnly.FromDateTime(minStartForOrder.Value) && minStartForOrder.Value > start)
                    start = minStartForOrder.Value;
                var end = start + duration;
                if (maxEndDateTime.HasValue && end > maxEndDateTime.Value) continue;

                // 该日第一个不重叠的时段
                bool overlaps;
                do
                {
                    overlaps = false;
                    foreach (var (s, e) in existingRanges)
                    {
                        if (start < e && end > s)
                        {
                            start = e;
                            end = start + duration;
                            overlaps = true;
                            break;
                        }
                    }
                } while (overlaps);

                if (maxEndDateTime.HasValue && end > maxEndDateTime.Value) continue;
                var startDate = DateOnly.FromDateTime(start);
                if (startDate != d || holidayDates.Contains(startDate)) continue; // 被挤到次日或休息日则跳过该日

                var dayLabor = dailyLaborSeconds.GetValueOrDefault(d, 0) + laborSeconds;
                if (bestStart == null || dayLabor < bestDayLabor)
                {
                    bestStart = start;
                    bestEnd = end;
                    bestDayLabor = dayLabor;
                }
            }

            if (bestStart == null || bestEnd == null)
            {
                // 找不到满足工时均衡的槽位时，退化为从 rangeStart（或 500 的最早开始时间）起第一个可用时段
                var start = rangeStart;
                if (minStartForOrder.HasValue && start < minStartForOrder.Value)
                    start = minStartForOrder.Value;
                if (start.TimeOfDay == TimeSpan.Zero) start = start.Date.AddHours(8);
                while (holidayDates.Contains(DateOnly.FromDateTime(start)))
                    start = start.Date.AddDays(1).Date.AddHours(8);
                var end = start + duration;
                bool overlaps;
                do
                {
                    overlaps = false;
                    foreach (var (s, e) in existingRanges)
                    {
                        if (start < e && end > s) { start = e; end = start + duration; overlaps = true; break; }
                    }
                } while (overlaps);
                if (maxEndDateTime.HasValue && end > maxEndDateTime.Value) { end = maxEndDateTime.Value; start = end - duration; }
                return (start, end);
            }
            return (bestStart.Value, bestEnd.Value);
        }

        /// <summary>
        /// 清理排产计划：删除本计划产生的草稿工单、计划输出及计划主数据
        /// </summary>
        public void CleanUpProdPlan(int prodPlanId)
        {
            var plan = _DbContext.ProdPlan
                .Include(p => p.ProdPlanOutput)
                .FirstOrDefault(p => p.ProdPlanId == prodPlanId);
            if (plan == null)
                throw new BusinessException("生产计划不存在");

            using var ts = _DbContext.Database.BeginTransaction();
            try
            {
                var woIds = plan.ProdPlanOutput.Select(o => o.WorkOrderId).ToList();
                var workOrders = _DbContext.WorkOrder
                    .Where(wo => woIds.Contains(wo.WorkOrderId) && wo.WorkOrderStatus == WorkOrderStatus.Created.ToInt32())
                    .ToList();
                _DbContext.ProdPlanOutput.RemoveRange(plan.ProdPlanOutput);
                foreach (var wo in workOrders)
                    _DbContext.WorkOrder.Remove(wo);

                _DbContext.ProdPlanInput.RemoveRange(_DbContext.ProdPlanInput.Where(i => i.ProdPlanId == prodPlanId));
                _DbContext.ApsFactorItem.RemoveRange(_DbContext.ApsFactorItem.Where(a => a.ProductionPlanId == prodPlanId));
                _DbContext.ProdPlan.Remove(plan);
                _DbContext.SaveChanges();
                ts.Commit();
            }
            catch (Exception)
            {
                ts.Rollback();
                throw;
            }
        }

        /// <summary>
        /// 根据 Id 获取排产计划（含输入、排产因子、输出工单）
        /// </summary>
        public ProdPlanDto GetProdPlanById(int prodPlanId)
        {
            var result = (from p in _DbContext.ProdPlan.AsNoTracking()
                          where p.ProdPlanId == prodPlanId
                          select new ProdPlanDto()
                          {
                              ProdPlanId = p.ProdPlanId,
                              ProdPlanNo = p.ProdPlanNo,
                              ProdPlanDate = p.ProdPlanDate,
                              Memo = p.Memo,
                              LastUpdatedBy = p.LastUpdatedBy,
                              LastUpdatedDateTime = p.LastUpdatedDateTime,
                              ProdPlanInputItems = (from i in _DbContext.ProdPlanInput
                                                    join a in _DbContext.MfgOrder.AsNoTracking() on i.MfgOrderId equals a.MfgOrderId
                                                    join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                                                    join c in _DbContext.Site.AsNoTracking() on a.SiteId equals c.SiteId
                                                    join d in _DbContext.MfgOrderType.AsNoTracking() on a.MfgOrderTypeId equals d.MfgOrderTypeId
                                                    //join e in _DbContext.Routing.AsNoTracking() on a.RoutingId equals e.RoutingId into eGrp
                                                    //from e in eGrp.DefaultIfEmpty()
                                                    join u in _DbContext.Unit.AsNoTracking() on b.MainUnitId equals u.UnitId into uGrp
                                                    from u in uGrp.DefaultIfEmpty()
                                                    where i.ProdPlanId == p.ProdPlanId
                                                    select new ProdPlanInputDto()
                                                    {
                                                        ProdPlanInputId = i.ProdPlanInputId,
                                                        ProdPlanId = i.ProdPlanId,
                                                        Priority = i.Priority,
                                                        MfgOrderId = i.MfgOrderId,
                                                        MfgOrderTypeId = a.MfgOrderTypeId,
                                                        MfgOrderTypeCode = d.MfgOrderTypeCode,
                                                        MfgOrderTypeName = d.MfgOrderTypeName,
                                                        SiteId = a.SiteId,
                                                        SiteCode = c.SiteCode,
                                                        SiteName = c.SiteName,
                                                        MfgOrderNo = a.MfgOrderNo,
                                                        MfgOrderStatus = a.MfgOrderStatus,
                                                        MfgOrderDate = a.MfgOrderDate,
                                                        ProductId = a.ProductId,
                                                        ProductCode = b.InventoryCode,
                                                        ProductName = b.InventoryName,
                                                        ProductModelNo = b.InventoryModelNo,
                                                        ProductUnitName = u != null ? u.UnitName : "",
                                                        //RoutingId = a.RoutingId,
                                                        //RoutingCode = e != null ? e.RoutingCode : "",
                                                        //RoutingName = e != null ? e.RoutingName : "",
                                                        //RoutingDesignNo = e != null ? e.RoutingDesignNo : "",
                                                        Qty = a.Qty,
                                                        StartDateTime = a.StartDateTime,
                                                        EndDateTime = a.EndDateTime,
                                                        Memo = a.Memo
                                                    }).ToList(),
                              ApsFactorItems = (from a in _DbContext.ApsFactorItem
                                                where a.ProductionPlanId == p.ProdPlanId
                                                select new ApsFactorItemDto()
                                                {
                                                    ApsFactorItemId = a.ApsFactorItemId,
                                                    ProductionPlanId = a.ProductionPlanId,
                                                    Priority = a.Priority,
                                                    ApsFactor = a.ApsFactor
                                                }).ToList(),
                              ProdPlanOutputItems = (from o in _DbContext.ProdPlanOutput
                                                     join a in _DbContext.WorkOrder.AsNoTracking() on o.WorkOrderId equals a.WorkOrderId
                                                     join inv in _DbContext.Inventory.AsNoTracking() on a.ProductId equals inv.InventoryId
                                                     join d in _DbContext.RoutingOperation.AsNoTracking() on a.OperationId equals d.OperationId into dGrp
                                                     from d in dGrp.DefaultIfEmpty()
                                                     join un in _DbContext.Unit.AsNoTracking() on inv.MainUnitId equals un.UnitId into unGrp
                                                     from un in unGrp.DefaultIfEmpty()
                                                     where o.ProdPlanId == p.ProdPlanId
                                                     select new ProdPlanOutputDto()
                                                     {
                                                         ProdPlanOutputId = o.ProdPlanOutputId,
                                                         ProdPlanId = o.ProdPlanId,
                                                         WorkOrderId = o.WorkOrderId,
                                                         WorkOrderTypeId = a.WorkOrderTypeId,
                                                         OperationId = a.OperationId,
                                                         OperationName = d != null ? d.OperationName : "",
                                                         OperationSn = d != null ? d.OperationSn : 0,
                                                         ProductId = a.ProductId,
                                                         ProductCode = inv.InventoryCode,
                                                         ProductName = inv.InventoryName,
                                                         ProductModelNo = inv.InventoryModelNo,
                                                         UnitName = un != null ? un.UnitName : "",
                                                         AreaId = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                             _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).AreaId : 0,
                                                         AreaCode = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                             _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).Area.AreaCode : "",
                                                         AreaName = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                             _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).Area.AreaName : "",
                                                         WorkCenterId = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                             _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId : 0,
                                                         WorkCenterCode = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                             _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).WorkCenterCode : "",
                                                         WorkCenterName = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                             _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).WorkCenterName : "",
                                                         WorkOrderDate = a.WorkOrderDate,
                                                         WorkOrderNo = a.WorkOrderNo,
                                                         WorkOrderStatus = a.WorkOrderStatus,
                                                         Qty = a.Qty,
                                                         StartDateTime = a.StartDateTime,
                                                         EndDateTime = a.EndDateTime,
                                                         Memo = a.Memo
                                                     }).ToList()
                          }).FirstOrDefault();
            return result;
        }

        public List<Core.EnumEntry<Core.ApsFactor, int>> GetApsFactorList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ApsFactor, int>();
            }
            catch
            {
                throw;
            }
        }

        public QueryResult<ProdPlanDto> GetProdPlanList(QueryCondition queryCondition)
        {
            try
            {
                var query = from p in _DbContext.ProdPlan.AsNoTracking()
                            join usr in _DbContext.User on p.LastUpdatedBy equals usr.UserId
                            select new ProdPlanDto()
                            {
                                ProdPlanId = p.ProdPlanId,
                                ProdPlanNo = p.ProdPlanNo,
                                ProdPlanDate = p.ProdPlanDate,
                                Memo = p.Memo,
                                LastUpdatedBy = p.LastUpdatedBy,
                                LastUpdatedUserName = usr.UserName,
                                LastUpdatedDateTime = p.LastUpdatedDateTime,
                                ProdPlanInputItems = (from i in _DbContext.ProdPlanInput
                                                      join a in _DbContext.MfgOrder.AsNoTracking() on i.MfgOrderId equals a.MfgOrderId
                                                      join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                                                      join c in _DbContext.Site.AsNoTracking() on a.SiteId equals c.SiteId
                                                      join d in _DbContext.MfgOrderType.AsNoTracking() on a.MfgOrderTypeId equals d.MfgOrderTypeId
                                                      //join e in _DbContext.Routing.AsNoTracking() on a.RoutingId equals e.RoutingId into eGrp
                                                      //from e in eGrp.DefaultIfEmpty()
                                                      join u in _DbContext.Unit.AsNoTracking() on b.MainUnitId equals u.UnitId into uGrp
                                                      from u in uGrp.DefaultIfEmpty()
                                                      where i.ProdPlanId == p.ProdPlanId
                                                      select new ProdPlanInputDto()
                                                      {
                                                          ProdPlanInputId = i.ProdPlanInputId,
                                                          ProdPlanId = i.ProdPlanId,
                                                          Priority = i.Priority,
                                                          MfgOrderId = i.MfgOrderId,
                                                          MfgOrderTypeId = a.MfgOrderTypeId,
                                                          MfgOrderTypeCode = d.MfgOrderTypeCode,
                                                          MfgOrderTypeName = d.MfgOrderTypeName,
                                                          SiteId = a.SiteId,
                                                          SiteCode = c.SiteCode,
                                                          SiteName = c.SiteName,
                                                          MfgOrderNo = a.MfgOrderNo,
                                                          MfgOrderStatus = a.MfgOrderStatus,
                                                          MfgOrderDate = a.MfgOrderDate,
                                                          ProductId = a.ProductId,
                                                          ProductCode = b.InventoryCode,
                                                          ProductName = b.InventoryName,
                                                          ProductModelNo = b.InventoryModelNo,
                                                          ProductUnitName = u != null ? u.UnitName : "",
                                                          //RoutingId = a.RoutingId,
                                                          //RoutingCode = e != null ? e.RoutingCode : "",
                                                          //RoutingName = e != null ? e.RoutingName : "",
                                                          //RoutingDesignNo = e != null ? e.RoutingDesignNo : "",
                                                          Qty = a.Qty,
                                                          StartDateTime = a.StartDateTime,
                                                          EndDateTime = a.EndDateTime,
                                                          Memo = a.Memo
                                                      }).ToList(),
                                ApsFactorItems = (from a in _DbContext.ApsFactorItem
                                                  where a.ProductionPlanId == p.ProdPlanId
                                                  select new ApsFactorItemDto()
                                                  {
                                                      ApsFactorItemId = a.ApsFactorItemId,
                                                      ProductionPlanId = a.ProductionPlanId,
                                                      Priority = a.Priority,
                                                      ApsFactor = a.ApsFactor
                                                  }).ToList(),
                                ProdPlanOutputItems = (from o in _DbContext.ProdPlanOutput
                                                       join a in _DbContext.WorkOrder.AsNoTracking() on o.WorkOrderId equals a.WorkOrderId
                                                       join inv in _DbContext.Inventory.AsNoTracking() on a.ProductId equals inv.InventoryId
                                                       join d in _DbContext.RoutingOperation.AsNoTracking() on a.OperationId equals d.OperationId into dGrp
                                                       from d in dGrp.DefaultIfEmpty()
                                                       join un in _DbContext.Unit.AsNoTracking() on inv.MainUnitId equals un.UnitId into unGrp
                                                       from un in unGrp.DefaultIfEmpty()
                                                       where o.ProdPlanId == p.ProdPlanId
                                                       select new ProdPlanOutputDto()
                                                       {
                                                           ProdPlanOutputId = o.ProdPlanOutputId,
                                                           ProdPlanId = o.ProdPlanId,
                                                           MfgOrderId = a.MfgOrderId,
                                                           WorkOrderId = o.WorkOrderId,
                                                           WorkOrderTypeId = a.WorkOrderTypeId,
                                                           OperationId = a.OperationId,
                                                           OperationName = d != null ? d.OperationName : "",
                                                           OperationSn = d != null ? d.OperationSn : 0,
                                                           ProductId = a.ProductId,
                                                           ProductCode = inv.InventoryCode,
                                                           ProductName = inv.InventoryName,
                                                           ProductModelNo = inv.InventoryModelNo,
                                                           UnitName = un != null ? un.UnitName : "",
                                                           AreaId = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                               _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).AreaId : 0,
                                                           AreaCode = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                               _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).Area.AreaCode : "",
                                                           AreaName = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                               _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).Area.AreaName : "",
                                                           WorkCenterId = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                               _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId : 0,
                                                           WorkCenterCode = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                               _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).WorkCenterCode : "",
                                                           WorkCenterName = _DbContext.WorkOrderCenterAsgmt.Any(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1) ?
                                                               _DbContext.WorkCenter.First(m => m.WorkCenterId == _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == a.WorkOrderId && m.RcdStatus == 1).First().WorkCenterId).WorkCenterName : "",
                                                           WorkOrderDate = a.WorkOrderDate,
                                                           WorkOrderNo = a.WorkOrderNo,
                                                           WorkOrderStatus = a.WorkOrderStatus,
                                                           Qty = a.Qty,
                                                           StartDateTime = a.StartDateTime,
                                                           EndDateTime = a.EndDateTime,
                                                           Memo = a.Memo
                                                       }).ToList()
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex) { throw ex; }
        }

        public List<MfgOrderUnscheduledDto> GetUnscheduledMfgOrder(QueryCondition queryCondition)
        {
            try
            {
                List<MfgOrderUnscheduledDto> result = new List<MfgOrderUnscheduledDto>();
                var mfgOrderQuery = from a in _DbContext.MfgOrder.AsNoTracking()
                                    where a.MfgOrderStatus != (int)MfgOrderStatus.Created && a.MfgOrderStatus != (int)MfgOrderStatus.Closed && a.MfgOrderStatus != (int)MfgOrderStatus.Completed
                                    select new MfgOrderUnscheduledDto()
                                    {
                                        MfgOrderId = a.MfgOrderId,
                                        MfgOrderNo = a.MfgOrderNo,
                                        MfgOrderDate = a.MfgOrderDate,
                                        MfgOrderStatus = a.MfgOrderStatus,
                                        MfgOrderTypeId = a.MfgOrderTypeId,
                                        MfgOrderTypeCode = a.MfgOrderType.MfgOrderTypeCode,
                                        MfgOrderTypeName = a.MfgOrderType.MfgOrderTypeName,
                                        ProductId = a.ProductId,
                                        ProductCode = a.Product.InventoryCode,
                                        ProductName = a.Product.InventoryName,
                                        ProductModelNo = a.Product.InventoryModelNo,
                                        ProductUnitName = a.Product.MainUnit.UnitName,
                                        Qty = a.Qty,
                                        SiteId = a.SiteId,
                                        SiteCode = a.Site.SiteCode,
                                        SiteName = a.Site.SiteName,
                                        StartDateTime = a.StartDateTime,
                                        EndDateTime = a.EndDateTime,
                                        Memo = "",
                                        OpUserId = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpUserId : 0,
                                        OpUserName = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.User.First(m => m.UserId == _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpUserId).UserName : "",
                                        OpDateTime = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpDateTime : DateTime.MinValue,
                                        MfgOrderPropItem = (from b in _DbContext.MfgOrderPropItem.AsNoTracking()
                                                            where b.MfgOrderId == a.MfgOrderId
                                                            select new MfgOrderPropItemDto()
                                                            {
                                                                MfgOrderId = b.MfgOrderId,
                                                                MfgOrderPropItemId = b.MfgOrderPropItemId,
                                                                PropId = b.PropId,
                                                                PropName = b.Prop.PropName,
                                                                PropValue = b.PropValue
                                                            }).ToList()
                                    };

                if (queryCondition != null && queryCondition.FilterConditions != null && queryCondition.FilterConditions.Count > 0)
                {
                    mfgOrderQuery = mfgOrderQuery.AddFilterCondition(queryCondition.FilterConditions);
                }
                var mfgOrderList = mfgOrderQuery.OrderBy(m => m.MfgOrderDate).ToList();
                foreach (var item in mfgOrderList)
                {
                    // 根据产品找到对应的工艺路线的ID
                    item.RoutingId = 0;
                    var routing = _DbContext.Routing.AsNoTracking().FirstOrDefault(m => m.ProductId == item.ProductId && m.RoutingStatus == RoutingStatus.Review.ToInt32());
                    if (routing != null)
                        item.RoutingId = routing.RoutingId;

                    var routingOperations = _DbContext.RoutingOperation.AsNoTracking().Where(m => m.RoutingId == item.RoutingId).OrderBy(m => m.OperationSn).ToList();
                    if (routingOperations != null && routingOperations.Count > 0)
                    {
                        foreach (var operation in routingOperations)
                        {
                            var outputs = _DbContext.RoutingOutputAsgmt.Include(m => m.Product).Include(m => m.Operation).Where(m => m.OperationId == operation.OperationId).ToList();
                            if (outputs != null && outputs.Count > 0)
                            {
                                var output = outputs.First();
                                var unscheduledQty = (item.Qty * (output.NQuantity / output.DQuantity)) - (_DbContext.WorkOrder.Where(m => m.MfgOrderId == item.MfgOrderId && m.OperationId == operation.OperationId).Sum(m => m.Qty));
                                item.WorkOrderUnscheduledList.Add(new WorkOrderUnscheduledDto()
                                {
                                    OperationId = operation.OperationId,
                                    OperationName = operation.OperationName,
                                    OperationSn = operation.OperationSn,
                                    ProductId = output.ProductId,
                                    ProductCode = output.Product.InventoryCode,
                                    ProductModelNo = output.Product.InventoryModelNo,
                                    ProductName = output.Product.InventoryName,
                                    UnscheduledQty = unscheduledQty,
                                    SetupTime = operation.SetupTime,
                                    TeardownTime = operation.TeardownTime,
                                    LaborTime = operation.LaborTime,
                                    StandardTime = operation.StandardTime
                                });
                            }
                            else
                            {
                                var unscheduledQty = item.Qty - (_DbContext.WorkOrder.Where(m => m.MfgOrderId == item.MfgOrderId && m.OperationId == operation.OperationId).Sum(m => m.Qty));
                                item.WorkOrderUnscheduledList.Add(new WorkOrderUnscheduledDto()
                                {
                                    OperationId = operation.OperationId,
                                    OperationName = operation.OperationName,
                                    OperationSn = operation.OperationSn,
                                    ProductId = item.ProductId,
                                    ProductCode = item.ProductCode,
                                    ProductModelNo = item.ProductModelNo,
                                    ProductName = item.ProductName,
                                    UnscheduledQty = unscheduledQty,
                                    SetupTime = operation.SetupTime,
                                    TeardownTime = operation.TeardownTime,
                                    LaborTime = operation.LaborTime,
                                    StandardTime = operation.StandardTime
                                });
                            }
                        }
                        result.Add(item);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<WorkOrderUnscheduledDto> GetUnscheduledWorkOrder()
        {
            try
            {
                List<WorkOrderUnscheduledDto> result = new List<WorkOrderUnscheduledDto>();
                var query = from a in _DbContext.WorkOrder.AsNoTracking()
                            join b in _DbContext.MfgOrder.Include(m => m.Site).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                            join d in _DbContext.RoutingOperation.AsNoTracking() on a.OperationId equals d.OperationId into dGrp
                            from d in dGrp.DefaultIfEmpty()
                            where a.WorkOrderStatus == (int)WorkOrderStatus.Suspended || a.WorkOrderStatus == (int)WorkOrderStatus.Created
                            select new WorkOrderDto
                            {
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = b.MfgOrderNo,
                                WorkOrderTypeId = a.WorkOrderTypeId,
                                OperationId = a.OperationId,
                                OperationName = d != null ? d.OperationName : "",
                                OperationSn = d != null ? d.OperationSn : 0,
                                ProductId = a.Product.InventoryId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                UnitName = a.Product.MainUnit.UnitName,
                                ProductModelNo = a.Product.InventoryModelNo,
                                SiteId = b.Site.SiteId,
                                SiteCode = b.Site.SiteCode,
                                SiteName = b.Site.SiteName,
                                WorkOrderDate = a.WorkOrderDate,
                                WorkOrderStatus = a.WorkOrderStatus,
                                WorkOrderNo = a.WorkOrderNo,
                                Qty = a.Qty,
                                CpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId).Sum(m => m.Qty),
                                CpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId).Sum(m => m.BadQty),
                                StartDateTime = a.StartDateTime,
                                EndDateTime = a.EndDateTime,
                                Memo = a.Memo
                            };

                if (_httpContext.HttpContext.Request.Headers.Keys.Contains("Site"))
                {
                    var value = _httpContext.HttpContext.Request.Headers["Site"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        int siteId = Convert.ToInt32(value);
                        query = query.Where(m => m.SiteId == siteId);
                    }
                }

                var list = query.ToList();
                foreach (var item in list)
                {
                    var asgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == item.WorkOrderId).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();
                    if (asgmt == null || (asgmt != null && asgmt.RcdStatus == (int)RcdStatus.Inactive))
                    {
                        var operation = _DbContext.RoutingOperation.AsNoTracking().Where(m => m.OperationId == item.OperationId).FirstOrDefault();
                        result.Add(new WorkOrderUnscheduledDto()
                        {
                            WorkOrderId = item.WorkOrderId,
                            WorkOrderNo = item.WorkOrderNo,
                            WorkOrderStatus = item.WorkOrderStatus,
                            OperationId = operation == null ? 0 : operation.OperationId,
                            OperationName = operation == null ? "" : operation.OperationName,
                            OperationSn = operation == null ? 0 : operation.OperationSn,
                            ProductId = item.ProductId,
                            ProductCode = item.ProductCode,
                            ProductModelNo = item.ProductModelNo,
                            ProductName = item.ProductName,
                            UnscheduledQty = item.Qty - item.CpltQty,
                            SetupTime = operation == null ? 0 : operation.SetupTime,
                            TeardownTime = operation == null ? 0 : operation.TeardownTime,
                            LaborTime = operation == null ? 0 : operation.LaborTime,
                            StandardTime = operation == null ? 0 : operation.StandardTime,
                            StartDateTime = item.StartDateTime,
                            EndDateTime = item.EndDateTime
                        });
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region WorkingSchedule

        public QueryResult<WorkingCalendarDto> GetWorkingCalendar(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkingCalendar
                            select new WorkingCalendarDto()
                            {
                                WorkingCalendarId = a.WorkingCalendarId,
                                TargetDate = a.TargetDate,
                                IsWorkDay = a.IsWorkDay,
                                IsLegalHoliday = a.IsLegalHoliday,
                                LaborSchedule = (from b in _DbContext.LaborSchedule
                                                 where b.WorkingCalendarId == a.WorkingCalendarId
                                                 select new LaborScheduleDto()
                                                 {
                                                     LaborScheduleId = b.LaborScheduleId,
                                                     WorkingCalendarId = b.WorkingCalendarId,
                                                     SiteId = b.SiteId,
                                                     WorkShiftId = b.WorkShiftId,
                                                     LaborCount = b.LaborCount
                                                 }).ToList(),
                                ShiftSchedule = (from c in _DbContext.ShiftSchedule
                                                 where c.WorkingCalendarId == a.WorkingCalendarId
                                                 select new ShiftScheduleDto()
                                                 {
                                                     ShiftScheduleId = c.ShiftScheduleId,
                                                     WorkingCalendarId = c.WorkingCalendarId,
                                                     SiteId = c.SiteId,
                                                     WorkShiftId = c.WorkShiftId,
                                                     IsExclusion = c.IsExclusion
                                                 }).ToList()
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveWorkingSchedule(WorkingCalendarDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var isExclusion = false;
                    var siteId = 0;
                    var workShiftId = 0;
                    if (entity.ShiftSchedule != null && entity.ShiftSchedule.Count > 0)
                    {
                        var item = entity.ShiftSchedule.First();
                        var shiftSchedule = _DbContext.ShiftSchedule.Where(m => m.WorkingCalendarId == entity.WorkingCalendarId && m.SiteId == item.SiteId && m.WorkShiftId == item.WorkShiftId).FirstOrDefault();
                        if (shiftSchedule == null)
                        {
                            shiftSchedule = new ShiftSchedule()
                            {
                                WorkingCalendarId = entity.WorkingCalendarId,
                                ShiftScheduleId = 0,
                                IsExclusion = item.IsExclusion,
                                SiteId = item.SiteId,
                                WorkShiftId = item.WorkShiftId
                            };
                            _DbContext.ShiftSchedule.Add(shiftSchedule);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            shiftSchedule.IsExclusion = item.IsExclusion;
                            _DbContext.SaveChanges();
                        }
                        isExclusion = item.IsExclusion;
                        siteId = item.SiteId;
                        workShiftId = item.WorkShiftId;
                    }
                    if (isExclusion)
                    {
                        _DbContext.LaborSchedule.RemoveRange(_DbContext.LaborSchedule.Where(m => m.WorkingCalendarId == entity.WorkingCalendarId && m.SiteId == siteId && m.WorkShiftId == workShiftId));
                        _DbContext.SaveChanges();
                    }
                    else
                    {
                        if (entity.LaborSchedule != null && entity.LaborSchedule.Count > 0)
                        {
                            var item = entity.LaborSchedule.First();
                            var LaborSchedule = _DbContext.LaborSchedule.Where(m => m.WorkingCalendarId == entity.WorkingCalendarId && m.SiteId == item.SiteId && m.WorkShiftId == item.WorkShiftId).FirstOrDefault();
                            if (LaborSchedule == null)
                            {
                                LaborSchedule = new LaborSchedule()
                                {
                                    WorkingCalendarId = entity.WorkingCalendarId,
                                    LaborScheduleId = 0,
                                    LaborCount = item.LaborCount,
                                    SiteId = item.SiteId,
                                    WorkShiftId = item.WorkShiftId
                                };
                                _DbContext.LaborSchedule.Add(LaborSchedule);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                LaborSchedule.LaborCount = item.LaborCount;
                                _DbContext.SaveChanges();
                            }
                        }
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex) { throw; }
        }

        public void SaveWorkingCalendarDef(WorkingCalendarDefDto entity)
        {
            try
            {
                if (entity.WorkingCalendarDefId > 0)
                {
                    var model = _DbContext.WorkingCalendarDef.Find(entity.WorkingCalendarDefId);
                    model.SiteId = entity.SiteId;
                    model.WorkShiftId = entity.WorkShiftId;
                    model.EffectiveDate = entity.EffectiveDate;
                    model.LaborCount = entity.LaborCount;
                    _DbContext.SaveChanges();
                }
                else
                {
                    var model = _DbContext.WorkingCalendarDef.Where(m => m.SiteId == entity.SiteId && m.WorkShiftId == entity.WorkShiftId && m.EffectiveDate == entity.EffectiveDate).FirstOrDefault();
                    if (model != null)
                    {
                        throw new Exception("未查询到相关信息");
                    }
                    else
                    {
                        model = new WorkingCalendarDef()
                        {
                            WorkingCalendarDefId = 0,
                            SiteId = entity.SiteId,
                            WorkShiftId = entity.WorkShiftId,
                            EffectiveDate = entity.EffectiveDate,
                            LaborCount = entity.LaborCount
                        };
                        _DbContext.WorkingCalendarDef.Add(model);
                        _DbContext.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public QueryResult<WorkingCalendarDefDto> GetWorkingCalendarDef(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkingCalendarDef.Include(m => m.WorkShift)
                            select new WorkingCalendarDefDto()
                            {
                                WorkingCalendarDefId = a.WorkingCalendarDefId,
                                WorkShiftId = a.WorkShiftId,
                                WorkShiftName = a.WorkShift.WorkShiftName,
                                EffectiveDate = a.EffectiveDate,
                                SiteId = a.SiteId,
                                LaborCount = a.LaborCount
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SyncCalendar(int year)
        {
            try
            {
                //获取Calendar Todo
                CalendarResponse calendarDays = new CalendarResponse();

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    List<WorkingCalendar> list = new List<WorkingCalendar>();
                    foreach (var item in calendarDays.data.list)
                    {
                        var mYear = item.date.ToString().Substring(0, 4);
                        var mMonth = item.date.ToString().Substring(4, 2);
                        var mDay = item.date.ToString().Substring(6, 2);
                        var mDate = DateOnly.FromDateTime(Convert.ToDateTime(mYear + "-" + mMonth + "-" + mDay));
                        var calendar = _DbContext.WorkingCalendar.Where(m => m.TargetDate == mDate).FirstOrDefault();
                        if (calendar == null)
                        {
                            list.Add(new WorkingCalendar()
                            {
                                WorkingCalendarId = 0,
                                TargetDate = mDate,
                                IsLegalHoliday = item.holiday_recess == 1 ? true : false,
                                IsWorkDay = item.workday == 1 ? true : false
                            });
                        }
                        else
                        {
                            calendar.IsLegalHoliday = item.holiday_recess == 1 ? true : false;
                            calendar.IsWorkDay = item.workday == 1 ? true : false;
                            _DbContext.SaveChanges();
                        }
                    }
                    if (list.Count > 0)
                    {
                        _DbContext.WorkingCalendar.AddRange(list);
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ClearLaborSchedule(int workingCalendarId, int siteId)
        {
            try
            {
                _DbContext.LaborSchedule.RemoveRange(_DbContext.LaborSchedule.Where(m => m.WorkingCalendarId == workingCalendarId && m.SiteId == siteId));
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteWorkingCalendarDef(int workingCalendarDefId, int siteId)
        {
            try
            {
                _DbContext.WorkingCalendarDef.RemoveRange(_DbContext.WorkingCalendarDef.Where(m => m.WorkingCalendarDefId == workingCalendarDefId && m.SiteId == siteId));
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private class CalendarResponse
        {
            public CalendarResponse()
            {
                data = new CalendarData();
            }
            public int code { get; set; }
            public string msg { get; set; }
            public CalendarData data { get; set; }
        }

        private class CalendarData
        {
            public CalendarData()
            {
                list = new List<CalendarDay>();
            }
            public List<CalendarDay> list { get; set; }
            public int page { get; set; }
            public int size { get; set; }
            public int total { get; set; }
        }

        private class CalendarDay
        {
            public int year { get; set; }
            public int month { get; set; }
            public int date { get; set; }
            public int yearweek { get; set; }
            public int yearday { get; set; }
            public int lunar_year { get; set; }
            public int lunar_month { get; set; }
            public int lunar_date { get; set; }
            public int lunar_yearday { get; set; }
            public int week { get; set; }
            public int weekend { get; set; }
            public int workday { get; set; }
            public int holiday { get; set; }
            public int holiday_or { get; set; }
            public int holiday_overtime { get; set; }
            public int holiday_today { get; set; }
            public int holiday_legal { get; set; }
            public int holiday_recess { get; set; }
        }

        #endregion
    }
}
