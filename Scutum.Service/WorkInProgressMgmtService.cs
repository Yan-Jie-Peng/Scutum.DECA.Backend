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
    /// 在制品管理：线边追溯（按 MO）与工序在制品只读查询。
    /// </summary>
    public class WorkInProgressMgmtService : IWorkInProgressMgmtService
    {
        private readonly ScutumContext _DbContext;

        public WorkInProgressMgmtService(ScutumContext context)
        {
            _DbContext = context;
        }

        public LineSideTraceResultDto GetLineSideTraceByMfgOrderId(int mfgOrderId)
        {
            if (!_DbContext.MfgOrder.AsNoTracking().Any(m => m.MfgOrderId == mfgOrderId))
                throw new BusinessException("制造订单不存在，请检查。");

            var flows = new List<LineSideFlowItem>();

            var reqQuery = _DbContext.MaterialRequirement.AsNoTracking()
                .Where(r => r.MfgOrderId == mfgOrderId);
            flows.AddRange(from r in reqQuery
                           join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                           select new LineSideFlowItem
                           {
                               Id = r.Id,
                               FlowType = (int)LineSideFlowType.Requirement,
                               FlowTypeName = "叫料",
                               MfgOrderId = r.MfgOrderId,
                               InventoryCode = inv.InventoryCode,
                               BatchNo = r.BatchNo ?? "",
                               Qty = r.RequestQty,
                               OpDateTime = r.RequestAt
                           });

            var recvQuery = _DbContext.MaterialRecive.AsNoTracking()
                .Where(r => r.MfgOrderId == mfgOrderId);
            flows.AddRange(from r in recvQuery
                           join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                           select new LineSideFlowItem
                           {
                               Id = r.Id,
                               FlowType = (int)LineSideFlowType.Recive,
                               FlowTypeName = "收料",
                               MfgOrderId = r.MfgOrderId,
                               InventoryCode = inv.InventoryCode,
                               BatchNo = r.BatchNo ?? "",
                               Qty = r.ReceivedQty,
                               OpDateTime = r.ReceivedAt
                           });

            var consQuery = _DbContext.MaterialConsumption.AsNoTracking()
                .Where(r => r.MfgOrderId == mfgOrderId);
            flows.AddRange(from r in consQuery
                           join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                           select new LineSideFlowItem
                           {
                               Id = r.Id,
                               FlowType = (int)LineSideFlowType.Consumption,
                               FlowTypeName = "耗料",
                               MfgOrderId = r.MfgOrderId,
                               InventoryCode = inv.InventoryCode,
                               BatchNo = r.BatchNo ?? "",
                               Qty = r.ConsumedQty,
                               OpDateTime = r.ConsumedAt
                           });

            var retQuery = _DbContext.MaterialReturn.AsNoTracking()
                .Where(r => r.MfgOrderId == mfgOrderId);
            flows.AddRange(from r in retQuery
                           join inv in _DbContext.Inventory.AsNoTracking() on r.InventoryId equals inv.InventoryId
                           select new LineSideFlowItem
                           {
                               Id = r.Id,
                               FlowType = (int)LineSideFlowType.Return,
                               FlowTypeName = "退料",
                               MfgOrderId = r.MfgOrderId,
                               InventoryCode = inv.InventoryCode,
                               BatchNo = r.BatchNo ?? "",
                               Qty = r.ReturnQty,
                               OpDateTime = r.ReturnedAt
                           });

            flows = flows.OrderByDescending(f => f.OpDateTime).ToList();

            var moNo = _DbContext.MfgOrder.AsNoTracking()
                    .Where(m => m.MfgOrderId == mfgOrderId)
                    .Select(m => m.MfgOrderNo)
                    .FirstOrDefault()
                ?? "";

            var result = new LineSideTraceResultDto
            {
                TraceEntryType = "MfgOrderId",
                TraceEntryValue = mfgOrderId.ToString()
            };

            var moNodeId = $"mo:{mfgOrderId}";
            result.Nodes.Add(new LineSideTraceNodeDto
            {
                NodeId = moNodeId,
                NodeType = "MfgOrder",
                Title = moNo,
                SubTitle = $"MO#{mfgOrderId}",
                Detail = "制造订单"
            });

            var moWcMap = (from woca in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                           where woca.RcdStatus == (int)RcdStatus.Active
                           join wo in _DbContext.WorkOrder.AsNoTracking() on woca.WorkOrderId equals wo.WorkOrderId
                           where wo.WorkOrderStatus == (int)WorkOrderStatus.InProcess && wo.MfgOrderId == mfgOrderId
                           select new { wo.MfgOrderId, woca.WorkCenterId }).Distinct().ToList();

            foreach (var link in moWcMap)
            {
                var wcNodeId = $"wc:{link.WorkCenterId}";
                if (!result.Nodes.Any(n => n.NodeId == wcNodeId))
                {
                    var wc = _DbContext.WorkCenter.AsNoTracking().FirstOrDefault(w => w.WorkCenterId == link.WorkCenterId);
                    result.Nodes.Add(new LineSideTraceNodeDto
                    {
                        NodeId = wcNodeId,
                        NodeType = "WorkCenter",
                        Title = wc?.WorkCenterName ?? link.WorkCenterId.ToString(),
                        SubTitle = wc?.WorkCenterCode ?? "",
                        Detail = "工作中心"
                    });
                }

                result.Links.Add(new LineSideTraceLinkDto
                {
                    FromNodeId = $"mo:{link.MfgOrderId}",
                    ToNodeId = wcNodeId,
                    Relation = "在制归属"
                });
            }

            foreach (var flow in flows)
            {
                var flowNodeId = $"flow:{flow.FlowType}:{flow.Id}";
                result.Nodes.Add(new LineSideTraceNodeDto
                {
                    NodeId = flowNodeId,
                    NodeType = "MaterialFlow",
                    Title = flow.FlowTypeName,
                    SubTitle = $"{flow.InventoryCode} / {flow.BatchNo}",
                    Detail = $"数量 {flow.Qty} @ {flow.OpDateTime:yyyy-MM-dd HH:mm}"
                });
                result.Links.Add(new LineSideTraceLinkDto
                {
                    FromNodeId = $"mo:{flow.MfgOrderId}",
                    ToNodeId = flowNodeId,
                    Relation = flow.FlowTypeName
                });
            }

            return result;
        }

        public List<ProductionWipDetailDto> GetProductionWipList(int areaId)
        {
            if (!_DbContext.Area.AsNoTracking().Any(a => a.AreaId == areaId))
                throw new BusinessException("区域不存在，请检查。");

            var inProcessStatus = (int)WorkOrderStatus.InProcess;
            var activeStatus = (int)RcdStatus.Active;

            var query = from woca in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                        where woca.RcdStatus == activeStatus
                        join wo in _DbContext.WorkOrder.AsNoTracking() on woca.WorkOrderId equals wo.WorkOrderId
                        where wo.WorkOrderStatus == inProcessStatus
                        join wc in _DbContext.WorkCenter.AsNoTracking() on woca.WorkCenterId equals wc.WorkCenterId
                        where wc.AreaId == areaId
                        join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId
                        join prod in _DbContext.Inventory.AsNoTracking() on wo.ProductId equals prod.InventoryId
                        join op in _DbContext.RoutingOperation.AsNoTracking() on wo.OperationId equals op.OperationId into opg
                        from op in opg.DefaultIfEmpty()
                        select new ProductionWipDetailDto
                        {
                            WorkOrderId = wo.WorkOrderId,
                            WorkOrderNo = wo.WorkOrderNo,
                            MfgOrderId = wo.MfgOrderId,
                            MfgOrderNo = mo.MfgOrderNo,
                            WorkCenterId = wc.WorkCenterId,
                            WorkCenterCode = wc.WorkCenterCode,
                            WorkCenterName = wc.WorkCenterName,
                            OperationId = wo.OperationId,
                            OperationName = op != null ? op.OperationName : "",
                            OperationSn = op != null ? op.OperationSn : (int?)null,
                            ProductId = wo.ProductId,
                            ProductCode = prod.InventoryCode,
                            ProductName = prod.InventoryName,
                            WorkOrderStatus = wo.WorkOrderStatus,
                            PlanQty = wo.Qty,
                            ReportedQty = _DbContext.WorkCpltOrder.AsNoTracking()
                                .Where(w => w.WorkOrderId == wo.WorkOrderId)
                                .Sum(w => (decimal?)w.Qty) ?? 0,
                            BadQty = _DbContext.WorkCpltOrder.AsNoTracking()
                                .Where(w => w.WorkOrderId == wo.WorkOrderId)
                                .Sum(w => (decimal?)w.BadQty) ?? 0,
                            StartDateTime = wo.StartDateTime,
                            LastReportAt = _DbContext.WorkCpltOrder.AsNoTracking()
                                .Where(w => w.WorkOrderId == wo.WorkOrderId)
                                .Max(w => (DateTime?)w.WorkCpltOrderDate.ToDateTime(TimeOnly.MinValue))
                        };

            return query.ToList().Select(d =>
            {
                d.ProductionWipQty = d.PlanQty - d.ReportedQty;
                return d;
            }).Where(d => d.ProductionWipQty > 0).ToList();
        }

        private sealed class LineSideFlowItem
        {
            public int Id { get; set; }
            public int FlowType { get; set; }
            public string FlowTypeName { get; set; }
            public int MfgOrderId { get; set; }
            public string InventoryCode { get; set; }
            public string BatchNo { get; set; }
            public decimal Qty { get; set; }
            public DateTime OpDateTime { get; set; }
        }
    }
}
