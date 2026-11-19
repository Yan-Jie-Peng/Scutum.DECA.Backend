using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    /// <summary>
    /// 排产服务：根据生产计划输入项与排产因子拆分并排布工单
    /// </summary>
    public class ApsService : IApsService
    {
        private readonly ScutumContext _DbContext;
        private readonly IHttpContextAccessor _httpContext;
        private readonly ISystemMgmtService _SystemMgmtService;

        public ApsService(ScutumContext context, IHttpContextAccessor httpContext, ISystemMgmtService systemMgmtService)
        {
            _DbContext = context;
            _httpContext = httpContext;
            _SystemMgmtService = systemMgmtService;
        }

        #region ProdPlan


        public List<MfgOrderUnscheduledDto> GetUnscheduledMfgOrder(string queryString)
        {
            try
            {
                List<MfgOrderUnscheduledDto> result = new List<MfgOrderUnscheduledDto>();
                var mfgOrderQuery = from a in _DbContext.MfgOrder.Include(m => m.Area).AsNoTracking()
                                    join creator in _DbContext.User.AsNoTracking() on a.CreatedBy equals creator.UserId into creatorTemp
                                    from creator in creatorTemp.DefaultIfEmpty()
                                    where a.MfgOrderStatus == (int)MfgOrderStatus.Created
                                        || a.MfgOrderStatus == (int)MfgOrderStatus.Scheduled
                                        || a.MfgOrderStatus == (int)MfgOrderStatus.InProcess
                                    select new MfgOrderUnscheduledDto()
                                    {
                                        MfgOrderId = a.MfgOrderId,
                                        MfgOrderNo = a.MfgOrderNo,
                                        MfgOrderDate = a.MfgOrderDate,
                                        MfgOrderStatus = a.MfgOrderStatus,
                                        ErpStatus = a.ErpStatus,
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
                                        PlanStartAt = a.PlanStartAt,
                                        PlanEndAt = a.PlanEndAt,
                                        Memo = "",
                                        OpUserId = a.CreatedBy,
                                        OpUserName = creator != null ? creator.UserName : "",
                                        OpDateTime = a.CreatedAt,
                                        AreaId = a.AreaId,
                                        AreaCode = a.Area.AreaCode,
                                        AreaName = a.Area.AreaName
                                    };

                if (_httpContext.HttpContext.Request.Headers.Keys.Contains("Site"))
                {
                    var value = _httpContext.HttpContext.Request.Headers["Site"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        int siteId = Convert.ToInt32(value);
                        mfgOrderQuery = mfgOrderQuery.Where(m => m.SiteId == siteId);
                    }
                }

                if (_httpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _httpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        mfgOrderQuery = mfgOrderQuery.Where(m => areaIds.Contains(m.AreaId));
                    }
                }

                if (!string.IsNullOrEmpty(queryString) && !string.IsNullOrEmpty(queryString.Trim()))
                {
                    var queryString_tmp = queryString.Trim();
                    mfgOrderQuery = mfgOrderQuery.Where(m => m.MfgOrderNo.Contains(queryString_tmp) || m.ProductCode.Contains(queryString_tmp) || m.ProductName.Contains(queryString_tmp) || m.ProductModelNo.Contains(queryString_tmp));
                }

                var mfgOrderList = mfgOrderQuery.OrderBy(m => m.MfgOrderDate).ToList();
                var releaseStatus = RoutingStatus.Release.ToInt32();
                var productIds = mfgOrderList.Select(m => m.ProductId).Distinct().ToList();
                var latestRoutingIdByProduct = _DbContext.Routing.AsNoTracking()
                    .Where(r => productIds.Contains(r.ProductId) && r.RoutingStatus == releaseStatus)
                    .Select(r => new { r.ProductId, r.RoutingId, r.RoutingVersion })
                    .ToList()
                    .GroupBy(r => r.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => g.OrderByDescending(r => ParseRoutingVersionKey(r.RoutingVersion))
                            .ThenByDescending(r => r.RoutingId)
                            .First().RoutingId);

                foreach (var item in mfgOrderList)
                {
                    // 根据产品找到已发布且 RoutingVersion 最新的工艺路线
                    item.RoutingId = latestRoutingIdByProduct.TryGetValue(item.ProductId, out var routingId)
                        ? routingId
                        : 0;

                    var bom = _DbContext.Bom.AsNoTracking()
                        .Include(b => b.BomOutput).ThenInclude(o => o.Product)
                        .FirstOrDefault(m => m.ProductId == item.ProductId && m.BomStatus == BomStatus.Release.ToInt32());
                    var bomOutput = bom?.BomOutput.FirstOrDefault(o => o.ProductId == item.ProductId) ?? bom?.BomOutput.FirstOrDefault();

                    var routingOperations = _DbContext.RoutingOperation.AsNoTracking().Where(m => m.RoutingId == item.RoutingId).OrderBy(m => m.OperationSn).ToList();
                    if (routingOperations != null && routingOperations.Count > 0)
                    {
                        foreach (var operation in routingOperations)
                        {
                            WorkOrderUnscheduledDto workOrderUnscheduled = null;
                            if (bomOutput != null)
                            {
                                var unscheduledQty = (item.Qty * (bomOutput.NQuantity / bomOutput.DQuantity)) - (_DbContext.WorkOrder.Where(m => m.MfgOrderId == item.MfgOrderId && m.OperationId == operation.OperationId).Sum(m => m.Qty));
                                workOrderUnscheduled = new WorkOrderUnscheduledDto()
                                {
                                    OperationId = operation.OperationId,
                                    OperationName = operation.OperationName,
                                    OperationSn = operation.OperationSn,
                                    ProductId = bomOutput.ProductId,
                                    ProductCode = bomOutput.Product.InventoryCode,
                                    ProductModelNo = bomOutput.Product.InventoryModelNo,
                                    ProductName = bomOutput.Product.InventoryName,
                                    UnscheduledQty = unscheduledQty,
                                    SetupTime = operation.SetupTime,
                                    TeardownTime = operation.TeardownTime,
                                    LaborTime = operation.LaborTime,
                                    StandardTime = operation.StandardTime
                                };
                            }
                            else
                            {
                                var unscheduledQty = item.Qty - (_DbContext.WorkOrder.Where(m => m.MfgOrderId == item.MfgOrderId && m.OperationId == operation.OperationId).Sum(m => m.Qty));
                                workOrderUnscheduled = new WorkOrderUnscheduledDto()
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
                                };
                            }
                            if (workOrderUnscheduled != null)
                            {
                                workOrderUnscheduled.RoutingCenterAsgmt = _DbContext.RoutingCenterAsgmt.Include(m => m.WorkCenter).Include(m => m.WorkCenter.Area).Where(m => m.OperationId == operation.OperationId).Select(m => new RoutingCenterAsgmtDto()
                                {
                                    Id = m.Id,
                                    OperationId = m.OperationId,
                                    AreaId = m.WorkCenter.AreaId,
                                    AreaName = m.WorkCenter.Area.AreaName,
                                    WorkCenterId = m.WorkCenterId,
                                    WorkCenterName = m.WorkCenter.WorkCenterName
                                }).ToList();
                                item.WorkOrderUnscheduledList.Add(workOrderUnscheduled);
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

        public List<WorkOrderUnscheduledDto> GetUnscheduledWorkOrder(string queryString)
        {
            try
            {
                List<WorkOrderUnscheduledDto> result = new List<WorkOrderUnscheduledDto>();
                var query = from a in _DbContext.WorkOrder.AsNoTracking()
                            join b in _DbContext.MfgOrder.Include(m => m.Site).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                            join d in _DbContext.RoutingOperation.AsNoTracking() on a.OperationId equals d.OperationId into dGrp
                            from d in dGrp.DefaultIfEmpty()
                            where a.WorkOrderStatus == (int)WorkOrderStatus.Suspended || a.WorkOrderStatus == (int)WorkOrderStatus.Created
                            select new
                            {
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = b.MfgOrderNo,
                                MfgOrderStatus = b.MfgOrderStatus,
                                ErpStatus = b.ErpStatus,
                                MfgOrderDate = b.MfgOrderDate,
                                WorkOrderType = a.WorkOrderType,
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
                                PlanStartAt = b.PlanStartAt,
                                PlanEndAt = b.PlanEndAt,
                                AreaId = b.Area.AreaId,
                                AreaCode = b.Area.AreaCode,
                                AreaName = b.Area.AreaName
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
                if (_httpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _httpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        query = query.Where(m => areaIds.Contains(m.AreaId));
                    }
                }
                if (!string.IsNullOrEmpty(queryString) && !string.IsNullOrEmpty(queryString.Trim()))
                {
                    var queryString_tmp = queryString.Trim();
                    query = query.Where(m => m.MfgOrderNo.Contains(queryString_tmp) || m.ProductCode.Contains(queryString_tmp) || m.ProductName.Contains(queryString_tmp) || m.ProductModelNo.Contains(queryString_tmp));
                }
                var list = query.ToList();
                foreach (var item in list)
                {
                    var asgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == item.WorkOrderId).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();
                    if (asgmt == null || (asgmt != null && asgmt.RcdStatus == (int)RcdStatus.Inactive))
                    {
                        var operation = _DbContext.RoutingOperation.AsNoTracking().Where(m => m.OperationId == item.OperationId).FirstOrDefault();
                        var routingCenterAsgmt = _DbContext.RoutingCenterAsgmt.Include(m => m.WorkCenter).Include(m => m.WorkCenter.Area).Where(m => m.OperationId == operation.OperationId).Select(m => new RoutingCenterAsgmtDto()
                        {
                            Id = m.Id,
                            OperationId = m.OperationId,
                            AreaId = m.WorkCenter.AreaId,
                            AreaName = m.WorkCenter.Area.AreaName,
                            WorkCenterId = m.WorkCenterId,
                            WorkCenterName = m.WorkCenter.WorkCenterName
                        }).ToList();

                        result.Add(new WorkOrderUnscheduledDto()
                        {
                            WorkOrderId = item.WorkOrderId,
                            MfgOrderId = item.MfgOrderId,
                            MfgOrderNo = item.MfgOrderNo,
                            MfgOrderStatus = item.MfgOrderStatus,
                            ErpStatus = item.ErpStatus,
                            MfgOrderDate = item.MfgOrderDate,
                            SiteId = item.SiteId,
                            SiteCode = item.SiteCode,
                            SiteName = item.SiteName,
                            WorkOrderNo = item.WorkOrderNo,
                            WorkOrderStatus = item.WorkOrderStatus,
                            WorkOrderType = item.WorkOrderType,
                            WorkOrderDate = item.WorkOrderDate,
                            OperationId = operation == null ? 0 : operation.OperationId,
                            OperationName = operation == null ? "" : operation.OperationName,
                            OperationSn = operation == null ? 0 : operation.OperationSn,
                            ProductId = item.ProductId,
                            ProductCode = item.ProductCode,
                            ProductModelNo = item.ProductModelNo,
                            ProductName = item.ProductName,
                            UnitName = item.UnitName,
                            Qty = item.Qty,
                            UnscheduledQty = item.Qty - item.CpltQty,
                            SetupTime = operation == null ? 0 : operation.SetupTime,
                            TeardownTime = operation == null ? 0 : operation.TeardownTime,
                            LaborTime = operation == null ? 0 : operation.LaborTime,
                            StandardTime = operation == null ? 0 : operation.StandardTime,
                            PlanStartAt = item.PlanStartAt,
                            PlanEndAt = item.PlanEndAt,
                            RoutingCenterAsgmt = routingCenterAsgmt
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

        public List<int> ScheduleMfgOrderList(List<MfgOrderUnscheduledDto> entities)
        {
            if (entities == null || entities.Count == 0)
                throw new BusinessException("排产数据不能为空");

            var createdWorkOrderIds = new List<int>();
            using var ts = _DbContext.Database.BeginTransaction();
            try
            {
                foreach (var entity in entities)
                {
                    if (entity == null)
                        throw new BusinessException("排产数据不能为空");
                    if (entity.MfgOrderId <= 0)
                        throw new BusinessException("制造订单不能为空");

                    var mfgOrder = _DbContext.MfgOrder.FirstOrDefault(m => m.MfgOrderId == entity.MfgOrderId)
                        ?? throw new BusinessException($"制造订单不存在：{entity.MfgOrderNo}");

                    if (mfgOrder.MfgOrderStatus == (int)MfgOrderStatus.Closed ||
                        mfgOrder.MfgOrderStatus == (int)MfgOrderStatus.Completed ||
                        mfgOrder.MfgOrderStatus == (int)MfgOrderStatus.Stocked)
                        throw new BusinessException($"制造订单【{mfgOrder.MfgOrderNo}】已关闭、完工或入库，不可排产");

                    if (entity.PlanStartAt != default)
                        mfgOrder.PlanStartAt = entity.PlanStartAt;
                    if (entity.PlanEndAt != default)
                        mfgOrder.PlanEndAt = entity.PlanEndAt;
                    if (entity.Memo != null)
                        mfgOrder.Memo = entity.Memo;

                    var opUserId = entity.OpUserId > 0 ? entity.OpUserId : 1;
                    var lines = entity.WorkOrderUnscheduledList?
                        .Where(l => l != null && (l.ScheduleQty > 0 || l.UnscheduledQty > 0))
                        .ToList() ?? new List<WorkOrderUnscheduledDto>();

                    if (lines.Count == 0)
                        throw new BusinessException($"制造订单【{mfgOrder.MfgOrderNo}】未指定排产工序");

                    //var existingWorkOrderQty = _DbContext.WorkOrder
                    //    .Where(w => w.MfgOrderId == mfgOrder.MfgOrderId)
                    //    .Sum(w => w.Qty);
                    //var newScheduleQty = lines.Sum(l =>
                    //    l.ScheduleQty > 0 ? l.ScheduleQty : l.UnscheduledQty);
                    //if (existingWorkOrderQty + newScheduleQty > mfgOrder.Qty)
                    //    throw new BusinessException(
                    //        $"制造订单【{mfgOrder.MfgOrderNo}】已有工单数量 {existingWorkOrderQty} + 本次排产数量 {newScheduleQty} = {existingWorkOrderQty + newScheduleQty}，超过制造订单数量 {mfgOrder.Qty}，不可排产");

                    foreach (var line in lines)
                    {
                        var scheduleQty = line.ScheduleQty > 0 ? line.ScheduleQty : line.UnscheduledQty;
                        if (scheduleQty <= 0)
                            continue;

                        if (line.OperationId <= 0)
                            throw new BusinessException($"制造订单【{mfgOrder.MfgOrderNo}】工序无效");

                        if (line.WorkCenterId <= 0)
                            throw new BusinessException($"制造订单【{mfgOrder.MfgOrderNo}】工序【{line.OperationName}】未指定工作中心");

                        if (!_DbContext.WorkCenter.Any(w => w.WorkCenterId == line.WorkCenterId))
                            throw new BusinessException($"工作中心不存在：{line.WorkCenterId}");

                        var routing = FindLatestReleasedRouting(mfgOrder.ProductId);
                        if (routing == null)
                            throw new BusinessException($"产品未配置已发布的工艺路线：{mfgOrder.MfgOrderNo}");
                        if (!_DbContext.RoutingOperation.Any(o => o.RoutingId == routing.RoutingId && o.OperationId == line.OperationId))
                            throw new BusinessException($"工序不属于该制造订单工艺路线：{mfgOrder.MfgOrderNo}");

                        var productId = line.ProductId > 0 ? line.ProductId : mfgOrder.ProductId;
                        var scheduledQty = _DbContext.WorkOrder
                            .Where(m => m.MfgOrderId == mfgOrder.MfgOrderId && m.OperationId == line.OperationId)
                            .Sum(m => m.Qty);
                        var bom = _DbContext.Bom.AsNoTracking()
                            .Include(b => b.BomOutput)
                            .FirstOrDefault(m => m.ProductId == productId && m.BomStatus == BomStatus.Release.ToInt32());
                        var bomOutput = bom?.BomOutput.FirstOrDefault(o => o.ProductId == productId)
                                        ?? bom?.BomOutput.FirstOrDefault();

                        decimal unscheduledQty;
                        if (bomOutput != null && bomOutput.DQuantity != 0)
                            unscheduledQty = mfgOrder.Qty * (bomOutput.NQuantity / bomOutput.DQuantity) - scheduledQty;
                        else
                            unscheduledQty = mfgOrder.Qty - scheduledQty;

                        if (scheduleQty > unscheduledQty)
                            throw new BusinessException(
                                $"制造订单【{mfgOrder.MfgOrderNo}】工序【{line.OperationName}】排产数量 {scheduleQty} 超过可排数量 {unscheduledQty}");

                        var workOrderNo = !string.IsNullOrWhiteSpace(line.WorkOrderNo)
                            ? line.WorkOrderNo.Trim()
                            : _SystemMgmtService.GetOrderNo((int)OrderType.WorkOrder);
                        if (_DbContext.WorkOrder.Any(w => w.WorkOrderNo == workOrderNo))
                            throw new BusinessException($"工单号【{workOrderNo}】已存在");

                        var planStartAt = line.PlanStartAt != default ? line.PlanStartAt : entity.PlanStartAt;
                        var planEndAt = line.PlanEndAt != default ? line.PlanEndAt : entity.PlanEndAt;
                        if (planEndAt != default && planStartAt != default && planEndAt < planStartAt)
                            throw new BusinessException($"工单计划结束时间不能早于开始时间：{workOrderNo}");

                        var lineOpUserId = line.OpUserId > 0 ? line.OpUserId : opUserId;
                        var workOrderDate = line.WorkOrderDate != default ? line.WorkOrderDate : mfgOrder.MfgOrderDate;

                        var now = DateTime.Now;
                        var workOrder = new WorkOrder
                        {
                            MfgOrderId = mfgOrder.MfgOrderId,
                            ProductId = line.ProductId > 0 ? line.ProductId : mfgOrder.ProductId,
                            WorkOrderType = line.WorkOrderType > 0 ? line.WorkOrderType : WorkOrderType.Common.ToInt32(),
                            OperationId = line.OperationId,
                            WorkOrderNo = workOrderNo,
                            WorkOrderStatus = WorkOrderStatus.Scheduled.ToInt32(),
                            WorkOrderDate = workOrderDate,
                            Qty = scheduleQty,
                            PlanStartAt = planStartAt,
                            PlanEndAt = planEndAt,
                            Memo = entity.Memo ?? "",
                            CreatedBy = lineOpUserId,
                            CreatedAt = now,
                            ReviewedBy = lineOpUserId,
                            ReviewedAt = now,
                        };
                        _DbContext.WorkOrder.Add(workOrder);
                        _DbContext.SaveChanges();

                        _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt
                        {
                            WorkCenterId = line.WorkCenterId,
                            WorkOrderId = workOrder.WorkOrderId,
                            RcdStatus = RcdStatus.Active.ToInt32(),
                            RcdTimestamp = now,
                        });
                        _DbContext.SaveChanges();

                        createdWorkOrderIds.Add(workOrder.WorkOrderId);
                    }
                }

                _DbContext.SaveChanges();
                ts.Commit();
                return createdWorkOrderIds;
            }
            catch
            {
                throw;
            }
        }

        public void ScheduleWorkOrderList(List<WorkOrderUnscheduledDto> entities)
        {
            if (entities == null || entities.Count == 0)
                throw new BusinessException("排产数据不能为空");

            using var ts = _DbContext.Database.BeginTransaction();
            try
            {
                foreach (var entity in entities)
                {
                    if (entity == null)
                        throw new BusinessException("排产数据不能为空");
                    if (entity.WorkOrderId <= 0)
                        throw new BusinessException("工单不能为空");
                    if (entity.WorkCenterId <= 0)
                        throw new BusinessException($"工单【{entity.WorkOrderNo}】未指定工作中心");

                    var opUserId = entity.OpUserId > 0 ? entity.OpUserId : 1;
                    if (!_DbContext.User.Any(u => u.UserId == opUserId))
                        throw new BusinessException("操作人不存在");

                    var model = _DbContext.WorkOrder.FirstOrDefault(w => w.WorkOrderId == entity.WorkOrderId)
                        ?? throw new BusinessException($"工单不存在：{entity.WorkOrderId}");

                    if (model.WorkOrderStatus != (int)WorkOrderStatus.Created &&
                        model.WorkOrderStatus != (int)WorkOrderStatus.Suspended)
                        throw new BusinessException($"工单【{model.WorkOrderNo}】不是创建或挂起状态，不可排产下达");

                    if (!_DbContext.WorkCenter.Any(w => w.WorkCenterId == entity.WorkCenterId))
                        throw new BusinessException($"工作中心不存在：{entity.WorkCenterId}");

                    var cpltQty = _DbContext.WorkCpltOrder
                        .Where(m => m.WorkOrderId == model.WorkOrderId)
                        .Sum(m => (decimal?)m.Qty) ?? 0m;
                    var unreportedQty = model.Qty - cpltQty;
                    if (unreportedQty <= 0)
                        throw new BusinessException($"工单【{model.WorkOrderNo}】无未报工数量，不可排产");

                    var scheduleQty = entity.ScheduleQty > 0 ? entity.ScheduleQty : unreportedQty;
                    if (scheduleQty <= 0)
                        throw new BusinessException($"工单【{model.WorkOrderNo}】排产数量无效");
                    if (scheduleQty > unreportedQty)
                        throw new BusinessException(
                            $"工单【{model.WorkOrderNo}】排产数量 {scheduleQty} 超过未报工数量 {unreportedQty}");

                    var planStartAt = entity.PlanStartAt != default ? entity.PlanStartAt : model.PlanStartAt;
                    var planEndAt = entity.PlanEndAt != default ? entity.PlanEndAt : model.PlanEndAt;
                    if (planEndAt != default && planStartAt != default && planEndAt < planStartAt)
                        throw new BusinessException($"工单【{model.WorkOrderNo}】计划结束时间不能早于开始时间");

                    var originalStatus = model.WorkOrderStatus;
                    var remainingQty = unreportedQty - scheduleQty;
                    var now = DateTime.Now;

                    if (cpltQty > 0)
                    {
                        // 原工单按已报工数量完工，并绑定本次选择的工作中心
                        model.Qty = cpltQty;
                        model.WorkOrderStatus = WorkOrderStatus.Completed.ToInt32();
                        BindWorkOrderCenter(model.WorkOrderId, entity.WorkCenterId, now);

                        CreateChildWorkOrder(model, scheduleQty, WorkOrderStatus.Scheduled.ToInt32(),
                            opUserId, now, planStartAt, planEndAt, entity.WorkCenterId);

                        if (remainingQty > 0)
                        {
                            CreateChildWorkOrder(model, remainingQty, originalStatus,
                                opUserId, now, default, default, workCenterId: 0);
                        }
                    }
                    else if (remainingQty > 0)
                    {
                        // 无报工：跳过原单完工；新建下达工单，原单保留为待排余量
                        CreateChildWorkOrder(model, scheduleQty, WorkOrderStatus.Scheduled.ToInt32(),
                            opUserId, now, planStartAt, planEndAt, entity.WorkCenterId);

                        model.Qty = remainingQty;
                    }
                    else
                    {
                        // 无报工且全部排产：直接下达原单
                        model.PlanStartAt = planStartAt;
                        model.PlanEndAt = planEndAt;
                        model.WorkOrderStatus = WorkOrderStatus.Scheduled.ToInt32();
                        model.ReviewedBy = opUserId;
                        model.ReviewedAt = now;
                        BindWorkOrderCenter(model.WorkOrderId, entity.WorkCenterId, now);
                    }

                    _DbContext.SaveChanges();
                }

                ts.Commit();
            }
            catch
            {
                throw;
            }
        }

        private void BindWorkOrderCenter(int workOrderId, int workCenterId, DateTime now)
        {
            var asgmt = _DbContext.WorkOrderCenterAsgmt
                .Where(m => m.WorkOrderId == workOrderId)
                .OrderByDescending(m => m.RcdTimestamp)
                .FirstOrDefault();

            if (asgmt == null)
            {
                _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt
                {
                    WorkCenterId = workCenterId,
                    WorkOrderId = workOrderId,
                    RcdStatus = RcdStatus.Active.ToInt32(),
                    RcdTimestamp = now,
                });
            }
            else if (asgmt.WorkCenterId != workCenterId)
            {
                asgmt.RcdStatus = RcdStatus.Inactive.ToInt32();
                _DbContext.WorkOrderCenterAsgmt.Add(new WorkOrderCenterAsgmt
                {
                    WorkCenterId = workCenterId,
                    WorkOrderId = workOrderId,
                    RcdStatus = RcdStatus.Active.ToInt32(),
                    RcdTimestamp = now,
                });
            }
            else if (asgmt.RcdStatus == RcdStatus.Inactive.ToInt32())
            {
                asgmt.RcdStatus = RcdStatus.Active.ToInt32();
                asgmt.RcdTimestamp = now;
            }
        }

        private void CreateChildWorkOrder(
            WorkOrder source,
            decimal qty,
            int status,
            int opUserId,
            DateTime now,
            DateTime planStartAt,
            DateTime planEndAt,
            int workCenterId)
        {
            var workOrderNo = _SystemMgmtService.GetOrderNo((int)OrderType.WorkOrder);
            if (_DbContext.WorkOrder.Any(w => w.WorkOrderNo == workOrderNo))
                throw new BusinessException($"工单号【{workOrderNo}】已存在");

            var workOrder = new WorkOrder
            {
                MfgOrderId = source.MfgOrderId,
                ProductId = source.ProductId,
                WorkOrderType = source.WorkOrderType,
                OperationId = source.OperationId,
                WorkOrderNo = workOrderNo,
                WorkOrderStatus = status,
                WorkOrderDate = source.WorkOrderDate,
                Qty = qty,
                PlanStartAt = planStartAt,
                PlanEndAt = planEndAt,
                Memo = source.Memo ?? "",
                LinkedWorkOrderId = source.WorkOrderId,
                CreatedBy = opUserId,
                CreatedAt = now,
            };

            if (status == WorkOrderStatus.Scheduled.ToInt32())
            {
                workOrder.ReviewedBy = opUserId;
                workOrder.ReviewedAt = now;
            }

            _DbContext.WorkOrder.Add(workOrder);
            _DbContext.SaveChanges();

            if (workCenterId > 0)
                BindWorkOrderCenter(workOrder.WorkOrderId, workCenterId, now);
        }

        public void SetUnscheduledWorkOrder(List<int> workOrderIds)
        {
            if (workOrderIds == null || workOrderIds.Count == 0)
                throw new BusinessException("工单不能为空");

            using var ts = _DbContext.Database.BeginTransaction();
            try
            {
                foreach (var workOrderId in workOrderIds.Distinct())
                {
                    if (workOrderId <= 0)
                        throw new BusinessException("工单不能为空");

                    var model = _DbContext.WorkOrder.FirstOrDefault(w => w.WorkOrderId == workOrderId)
                        ?? throw new BusinessException($"工单不存在：{workOrderId}");

                    if (model.WorkOrderStatus != (int)WorkOrderStatus.Suspended &&
                        model.WorkOrderStatus != (int)WorkOrderStatus.Scheduled)
                        throw new BusinessException($"工单【{model.WorkOrderNo}】不是下达或挂起状态，不可取消排产");

                    var cpltQty = _DbContext.WorkCpltOrder
                        .Where(m => m.WorkOrderId == workOrderId)
                        .Sum(m => (decimal?)m.Qty) ?? 0m;

                    // 报工数量已覆盖工单数量：直接完工，不走取消排程
                    if (cpltQty >= model.Qty)
                    {
                        model.WorkOrderStatus = WorkOrderStatus.Completed.ToInt32();
                        continue;
                    }

                    if (model.WorkOrderStatus == (int)WorkOrderStatus.Suspended)
                    {
                        var activeAsgmts = _DbContext.WorkOrderCenterAsgmt
                            .Where(m => m.WorkOrderId == workOrderId && m.RcdStatus == RcdStatus.Active.ToInt32())
                            .ToList();
                        foreach (var asgmt in activeAsgmts)
                            asgmt.RcdStatus = RcdStatus.Inactive.ToInt32();

                        model.WorkOrderStatus = WorkOrderStatus.Created.ToInt32();
                    }
                    else
                    {
                        _DbContext.WorkOrderCenterAsgmt.RemoveRange(
                            _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == workOrderId));

                        model.WorkOrderStatus = WorkOrderStatus.Created.ToInt32();
                    }
                }

                _DbContext.SaveChanges();
                ts.Commit();
            }
            catch
            {
                throw;
            }
        }

        #endregion

        #region WorkingSchedule

        public QueryResult<WorkingCalendarDto> GetWorkingCalendar(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkingCalendar.AsNoTracking()
                            join site in _DbContext.Site.AsNoTracking() on a.SiteId equals site.SiteId
                            join dept in _DbContext.Department.AsNoTracking() on a.DeptId equals dept.DeptId
                            select new WorkingCalendarDto
                            {
                                WorkingCalendarId = a.WorkingCalendarId,
                                SiteId = a.SiteId,
                                SiteCode = site.SiteCode,
                                SiteName = site.SiteName,
                                DeptId = a.DeptId,
                                DeptCode = dept.DeptCode,
                                DeptName = dept.DeptName,
                                TargetDate = a.TargetDate,
                                IsWorkDay = a.IsWorkDay,
                                IsLegalHoliday = a.IsLegalHoliday
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SetWorkingCalendar(WorkingCalendarDto dto)
        {
            try
            {
                if (dto == null) throw new BusinessException("工作日历数据不能为空，请检查。");
                if (dto.SiteId <= 0) throw new BusinessException("工厂不能为空，请检查。");
                if (dto.DeptId <= 0) throw new BusinessException("部门不能为空，请检查。");
                if (dto.TargetDate == default) throw new BusinessException("日期不能为空，请检查。");
                if (!_DbContext.Site.Any(x => x.SiteId == dto.SiteId))
                    throw new BusinessException("所选工厂不存在，请检查。");
                if (!_DbContext.Department.Any(x => x.DeptId == dto.DeptId))
                    throw new BusinessException("所选部门不存在，请检查。");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    WorkingCalendar calendar;
                    if (dto.WorkingCalendarId > 0)
                    {
                        calendar = _DbContext.WorkingCalendar.Find(dto.WorkingCalendarId)
                            ?? throw new BusinessException("工作日历不存在，请检查。");
                    }
                    else
                    {
                        calendar = _DbContext.WorkingCalendar
                            .FirstOrDefault(x => x.SiteId == dto.SiteId && x.DeptId == dto.DeptId && x.TargetDate == dto.TargetDate);
                    }

                    if (calendar == null)
                    {
                        calendar = new WorkingCalendar
                        {
                            SiteId = dto.SiteId,
                            DeptId = dto.DeptId,
                            TargetDate = dto.TargetDate,
                            IsWorkDay = dto.IsWorkDay,
                            IsLegalHoliday = dto.IsLegalHoliday
                        };
                        _DbContext.WorkingCalendar.Add(calendar);
                    }
                    else
                    {
                        if ((calendar.SiteId != dto.SiteId || calendar.DeptId != dto.DeptId || calendar.TargetDate != dto.TargetDate) &&
                            _DbContext.WorkingCalendar.Any(x =>
                                x.SiteId == dto.SiteId &&
                                x.DeptId == dto.DeptId &&
                                x.TargetDate == dto.TargetDate &&
                                x.WorkingCalendarId != calendar.WorkingCalendarId))
                            throw new BusinessException("该工厂该部门下该日期已存在工作日历，请检查。");

                        calendar.SiteId = dto.SiteId;
                        calendar.DeptId = dto.DeptId;
                        calendar.TargetDate = dto.TargetDate;
                        calendar.IsWorkDay = dto.IsWorkDay;
                        calendar.IsLegalHoliday = dto.IsLegalHoliday;
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SyncCalendar(int year, int siteId, int deptId)
        {
            try
            {
                if (year < 2000 || year > 2100)
                    throw new BusinessException("年份无效，请检查。");
                if (siteId <= 0) throw new BusinessException("工厂不能为空，请检查。");
                if (deptId <= 0) throw new BusinessException("部门不能为空，请检查。");
                if (!_DbContext.Site.Any(x => x.SiteId == siteId))
                    throw new BusinessException("所选工厂不存在，请检查。");
                if (!_DbContext.Department.Any(x => x.DeptId == deptId))
                    throw new BusinessException("所选部门不存在，请检查。");

                Dictionary<string, TimorHolidayDay> holidayMap;
                using (var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) })
                {
                    client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Scutum.DECA/1.0");
                    var json = client.GetStringAsync($"https://timor.tech/api/holiday/year/{year}").GetAwaiter().GetResult();
                    var response = JsonSerializer.Deserialize<TimorYearResponse>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                    if (response == null)
                        throw new BusinessException("节假日接口返回为空，请检查。");
                    if (response.code != 0)
                        throw new BusinessException($"节假日接口返回错误（code={response.code}）。");
                    holidayMap = response.holiday ?? new Dictionary<string, TimorHolidayDay>();
                }
                var startDate = new DateOnly(year, 1, 1);
                var endDate = new DateOnly(year, 12, 31);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var existingDates = _DbContext.WorkingCalendar
                        .Where(m => m.SiteId == siteId && m.DeptId == deptId && m.TargetDate >= startDate && m.TargetDate <= endDate)
                        .Select(m => m.TargetDate)
                        .ToHashSet();

                    var toAdd = new List<WorkingCalendar>();
                    for (var date = startDate; date <= endDate; date = date.AddDays(1))
                    {
                        if (existingDates.Contains(date))
                            continue;

                        var key = date.ToString("MM-dd");
                        bool isWorkDay, isLegalHoliday;
                        if (holidayMap.TryGetValue(key, out var special))
                        {
                            isWorkDay = !special.holiday;
                            isLegalHoliday = special.holiday;
                        }
                        else
                        {
                            var isWeekend = date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
                            isWorkDay = !isWeekend;
                            isLegalHoliday = false;
                        }
                        toAdd.Add(new WorkingCalendar
                        {
                            SiteId = siteId,
                            DeptId = deptId,
                            TargetDate = date,
                            IsWorkDay = isWorkDay,
                            IsLegalHoliday = isLegalHoliday
                        });
                    }

                    if (toAdd.Count > 0)
                        _DbContext.WorkingCalendar.AddRange(toAdd);

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BusinessException($"同步工作日历失败：{ex.Message}");
            }
        }

        /// <summary>
        /// 取产品已发布工艺路线中 RoutingVersion 最新的一条
        /// </summary>
        private Routing FindLatestReleasedRouting(int productId)
        {
            var releaseStatus = RoutingStatus.Release.ToInt32();
            return _DbContext.Routing.AsNoTracking()
                .Where(m => m.ProductId == productId && m.RoutingStatus == releaseStatus)
                .ToList()
                .OrderByDescending(m => ParseRoutingVersionKey(m.RoutingVersion))
                .ThenByDescending(m => m.RoutingId)
                .FirstOrDefault();
        }

        /// <summary>
        /// 将 RoutingVersion（如 1.0 / 1.9 / 2.0）转为可比较的数值键；无法解析时返回 0。
        /// </summary>
        private static long ParseRoutingVersionKey(string version)
        {
            if (string.IsNullOrWhiteSpace(version))
                return 0;

            var parts = version.Trim().Split('.');
            if (parts.Length >= 2
                && int.TryParse(parts[0], out var major)
                && int.TryParse(parts[1], out var minor))
                return ((long)major * 10000) + minor;

            if (parts.Length == 1 && int.TryParse(parts[0], out major))
                return (long)major * 10000;

            return 0;
        }

        private class TimorYearResponse
        {
            public int code { get; set; }
            public Dictionary<string, TimorHolidayDay> holiday { get; set; }
        }

        private class TimorHolidayDay
        {
            public bool holiday { get; set; }
            public string name { get; set; }
            public string date { get; set; }
        }

        #endregion
    }
}
