using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

#region 成品产出

/// <summary>
/// 区域时间段成品产出明细（基于已审核 ProdCpltOrder）
/// </summary>
public class FinishedGoodsOutputDto
{
    public int ProdCpltOrderId { get; set; }

    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public int StorageZoneId { get; set; }

    public string StorageZoneCode { get; set; }

    public string StorageZoneName { get; set; }

    public DateOnly ProdCpltOrderDate { get; set; }

    public decimal Qty { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string ReviewedByName { get; set; }

    public string Memo { get; set; }
}

#endregion

#region MO 物料流水

/// <summary>
/// 制造订单物料使用（叫料/收料/耗料/退料全流水）
/// </summary>
public class MfgOrderMaterialUsageDto
{
    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public List<MfgOrderMaterialFlowItemDto> FlowItems { get; set; } = new List<MfgOrderMaterialFlowItemDto>();
}

/// <summary>
/// 物料流水明细
/// </summary>
public class MfgOrderMaterialFlowItemDto
{
    public int Id { get; set; }

    public int FlowType { get; set; }

    public string FlowTypeName { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public string BatchNo { get; set; }

    public decimal Qty { get; set; }

    public DateTime OpDateTime { get; set; }

    public string OpUserName { get; set; }

    public string Memo { get; set; }
}

#endregion

#region MO 工单

/// <summary>
/// 制造订单关联工单（产出分析视角）
/// </summary>
public class FinishedGoodsWorkOrderDto
{
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    public int WorkOrderStatus { get; set; }

    public int? OperationId { get; set; }

    public string OperationName { get; set; }

    public int? OperationSn { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public decimal PlanQty { get; set; }

    public decimal ReportedQty { get; set; }

    public decimal BadQty { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }
}

#endregion
