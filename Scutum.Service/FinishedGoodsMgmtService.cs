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
    /// 成品管理：区域时间段成品产出查询，及按 MO 钻取物料与工单（只读）。
    /// </summary>
    public class FinishedGoodsMgmtService : IFinishedGoodsMgmtService
    {
        private readonly ScutumContext _DbContext;

        public FinishedGoodsMgmtService(ScutumContext context)
        {
            _DbContext = context;
        }

        public List<FinishedGoodsOutputDto> GetFinishedGoodsOutputList(
            int areaId,
            DateTime beginDateTime,
            DateTime endDateTime,
            int? productId = null)
        {
            if (!_DbContext.Area.AsNoTracking().Any(a => a.AreaId == areaId))
                throw new BusinessException("区域不存在，请检查。");

            if (beginDateTime > endDateTime)
                throw new BusinessException("开始时间不能晚于结束时间。");

            var beginDate = DateOnly.FromDateTime(beginDateTime);
            var endDate = DateOnly.FromDateTime(endDateTime);

            var query = from a in _DbContext.ProdCpltOrder.Include(m => m.StorageZone).Include(m => m.StorageCell).AsNoTracking()
                        where a.AreaId == areaId
                              && a.ReviewedAt != null
                              && a.OrderDate >= beginDate
                              && a.OrderDate <= endDate
                        join b in _DbContext.MfgOrder.AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                        join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                        join d in _DbContext.Area.AsNoTracking() on a.AreaId equals d.AreaId
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruGrp
                        from ru in ruGrp.DefaultIfEmpty()
                        where productId == null || a.ProductId == productId.Value
                        orderby a.OrderDate descending, a.ProdCpltOrderId descending
                        select new FinishedGoodsOutputDto
                        {
                            ProdCpltOrderId = a.ProdCpltOrderId,
                            MfgOrderId = a.MfgOrderId,
                            MfgOrderNo = b.MfgOrderNo,
                            ProductId = a.ProductId,
                            ProductCode = c.InventoryCode,
                            ProductName = c.InventoryName,
                            AreaId = a.AreaId,
                            AreaCode = d.AreaCode,
                            AreaName = d.AreaName,
                            StorageZoneId = a.StorageZoneId,
                            StorageZoneCode = a.StorageZone == null ? "" : a.StorageZone.StorageZoneCode,
                            StorageZoneName = a.StorageZone == null ? "" : a.StorageZone.StorageZoneName,
                            StorageCellName = a.StorageCell == null ? "" : a.StorageCell.StorageCellName,
                            OrderDate = a.OrderDate,
                            Qty = a.Qty,
                            ReviewedAt = a.ReviewedAt,
                            ReviewedByName = ru != null ? ru.UserName : "",
                            Memo = a.Memo,
                        };

            return query.ToList();
        }

        public MfgOrderMaterialUsageDto GetMfgOrderMaterialUsage(int mfgOrderId)
        {
            var mo = _DbContext.MfgOrder.AsNoTracking()
                .Where(m => m.MfgOrderId == mfgOrderId)
                .Select(m => new { m.MfgOrderId, m.MfgOrderNo })
                .FirstOrDefault();

            if (mo == null)
                throw new BusinessException("制造订单不存在，请检查。");

            var flows = new List<MfgOrderMaterialFlowItemDto>();

            flows.AddRange(from r in _DbContext.MaterialRequirement.AsNoTracking().Where(x => x.MfgOrderId == mfgOrderId)
                           join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                           join u in _DbContext.User.AsNoTracking() on r.RequestBy equals u.UserId into ug
                           from u in ug.DefaultIfEmpty()
                           select new MfgOrderMaterialFlowItemDto
                           {
                               Id = r.Id,
                               FlowType = (int)LineSideFlowType.Requirement,
                               FlowTypeName = "叫料",
                               InventoryId = r.InventoryId,
                               InventoryCode = inv.InventoryCode,
                               InventoryName = inv.InventoryName,
                               BatchNo = r.BatchNo ?? "",
                               Qty = r.RequestQty,
                               OpDateTime = r.RequestAt,
                               OpUserName = u != null ? u.UserName : "",
                               Memo = r.Memo
                           });

            flows.AddRange(from r in _DbContext.MaterialRecive.AsNoTracking().Where(x => x.MfgOrderId == mfgOrderId)
                           join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                           join u in _DbContext.User.AsNoTracking() on r.ReceivedBy equals u.UserId into ug
                           from u in ug.DefaultIfEmpty()
                           select new MfgOrderMaterialFlowItemDto
                           {
                               Id = r.Id,
                               FlowType = (int)LineSideFlowType.Recive,
                               FlowTypeName = "收料",
                               InventoryId = r.InventoryId,
                               InventoryCode = inv.InventoryCode,
                               InventoryName = inv.InventoryName,
                               BatchNo = r.BatchNo ?? "",
                               Qty = r.ReceivedQty,
                               OpDateTime = r.ReceivedAt,
                               OpUserName = u != null ? u.UserName : "",
                               Memo = r.Memo
                           });

            flows.AddRange(from r in _DbContext.MaterialConsumption.AsNoTracking().Where(x => x.MfgOrderId == mfgOrderId)
                           join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                           join u in _DbContext.User.AsNoTracking() on r.ConsumedBy equals u.UserId into ug
                           from u in ug.DefaultIfEmpty()
                           select new MfgOrderMaterialFlowItemDto
                           {
                               Id = r.Id,
                               FlowType = (int)LineSideFlowType.Consumption,
                               FlowTypeName = "耗料",
                               InventoryId = r.InventoryId,
                               InventoryCode = inv.InventoryCode,
                               InventoryName = inv.InventoryName,
                               BatchNo = r.BatchNo ?? "",
                               Qty = r.ConsumedQty,
                               OpDateTime = r.ConsumedAt,
                               OpUserName = u != null ? u.UserName : "",
                               Memo = r.Memo
                           });

            flows.AddRange(from r in _DbContext.MaterialReturn.AsNoTracking().Where(x => x.MfgOrderId == mfgOrderId)
                           join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                           join u in _DbContext.User.AsNoTracking() on r.ReturnedBy equals u.UserId into ug
                           from u in ug.DefaultIfEmpty()
                           select new MfgOrderMaterialFlowItemDto
                           {
                               Id = r.Id,
                               FlowType = (int)LineSideFlowType.Return,
                               FlowTypeName = "退料",
                               InventoryId = r.InventoryId,
                               InventoryCode = inv.InventoryCode,
                               InventoryName = inv.InventoryName,
                               BatchNo = r.BatchNo ?? "",
                               Qty = r.ReturnQty,
                               OpDateTime = r.ReturnedAt,
                               OpUserName = u != null ? u.UserName : "",
                               Memo = r.ReturnReason
                           });

            return new MfgOrderMaterialUsageDto
            {
                MfgOrderId = mo.MfgOrderId,
                MfgOrderNo = mo.MfgOrderNo,
                FlowItems = flows.OrderByDescending(f => f.OpDateTime).ToList()
            };
        }

        public List<FinishedGoodsWorkOrderDto> GetWorkOrderListByMfgOrderId(int mfgOrderId)
        {
            if (!_DbContext.MfgOrder.AsNoTracking().Any(m => m.MfgOrderId == mfgOrderId))
                throw new BusinessException("制造订单不存在，请检查。");

            var activeStatus = (int)RcdStatus.Active;

            var query = from wo in _DbContext.WorkOrder.AsNoTracking()
                        where wo.MfgOrderId == mfgOrderId
                        join woca in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                            on new { wo.WorkOrderId, RcdStatus = activeStatus }
                            equals new { woca.WorkOrderId, woca.RcdStatus } into wocaGrp
                        from woca in wocaGrp.DefaultIfEmpty()
                        join wc in _DbContext.WorkCenter.AsNoTracking() on woca.WorkCenterId equals wc.WorkCenterId into wcGrp
                        from wc in wcGrp.DefaultIfEmpty()
                        join op in _DbContext.RoutingOperation.AsNoTracking() on wo.OperationId equals op.OperationId into opg
                        from op in opg.DefaultIfEmpty()
                        select new FinishedGoodsWorkOrderDto
                        {
                            WorkOrderId = wo.WorkOrderId,
                            WorkOrderNo = wo.WorkOrderNo,
                            WorkOrderStatus = wo.WorkOrderStatus,
                            OperationId = wo.OperationId,
                            OperationName = op != null ? op.OperationName : "",
                            OperationSn = op != null ? op.OperationSn : (int?)null,
                            WorkCenterId = wc != null ? wc.WorkCenterId : 0,
                            WorkCenterCode = wc != null ? wc.WorkCenterCode : "",
                            WorkCenterName = wc != null ? wc.WorkCenterName : "",
                            PlanQty = wo.Qty,
                            ReportedQty = _DbContext.WorkCpltOrder.AsNoTracking()
                                .Where(w => w.WorkOrderId == wo.WorkOrderId)
                                .Sum(w => (decimal?)w.Qty) ?? 0,
                            BadQty = _DbContext.WorkCpltOrder.AsNoTracking()
                                .Where(w => w.WorkOrderId == wo.WorkOrderId)
                                .Sum(w => (decimal?)w.BadQty) ?? 0,
                            PlanStartAt = wo.PlanStartAt,
                            PlanEndAt = wo.PlanEndAt
                        };

            return query.ToList()
                .OrderBy(w => w.OperationSn ?? int.MaxValue)
                .ThenBy(w => w.WorkOrderId)
                .ToList();
        }
    }
}
