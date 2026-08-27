using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

#region 成品产出

/// <summary>
/// 区域时间段成品产出明细（基于已审核 ProdCpltOrder）
/// </summary>
public class FinishedGoodsOutputDto
{
    /// <summary>
    /// 完工单标识
    /// </summary>
    public int ProdCpltOrderId { get; set; }

    /// <summary>
    /// 制造订单标识
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 产品标识
    /// </summary>
    public int ProductId { get; set; }

    /// <summary>
    /// 产品编码
    /// </summary>
    public string ProductCode { get; set; }

    /// <summary>
    /// 产品名称
    /// </summary>
    public string ProductName { get; set; }

    /// <summary>
    /// 区域标识
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 区域编码
    /// </summary>
    public string AreaCode { get; set; }

    /// <summary>
    /// 区域名称
    /// </summary>
    public string AreaName { get; set; }

    /// <summary>
    /// 存储区标识
    /// </summary>
    public int? StorageZoneId { get; set; }

    /// <summary>
    /// 存储区编码
    /// </summary>
    public string StorageZoneCode { get; set; }

    /// <summary>
    /// 存储区名称
    /// </summary>
    public string StorageZoneName { get; set; }
    public string StorageCellName { get; set; }


    /// <summary>
    /// 完工单日期
    /// </summary>
    public DateOnly OrderDate { get; set; }

    /// <summary>
    /// 产出数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 审核人姓名
    /// </summary>
    public string ReviewedByName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}

#endregion

#region MO 物料流水

/// <summary>
/// 制造订单物料使用（叫料/收料/耗料/退料全流水）
/// </summary>
public class MfgOrderMaterialUsageDto
{
    /// <summary>
    /// 制造订单标识
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 物料流水明细列表
    /// </summary>
    public List<MfgOrderMaterialFlowItemDto> FlowItems { get; set; } = new List<MfgOrderMaterialFlowItemDto>();
}

/// <summary>
/// 物料流水明细
/// </summary>
public class MfgOrderMaterialFlowItemDto
{
    /// <summary>
    /// 流水标识
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 流水类型
    /// </summary>
    public int FlowType { get; set; }

    /// <summary>
    /// 流水类型名称
    /// </summary>
    public string FlowTypeName { get; set; }

    /// <summary>
    /// 物料标识
    /// </summary>
    public int InventoryId { get; set; }

    /// <summary>
    /// 物料编码
    /// </summary>
    public string InventoryCode { get; set; }

    /// <summary>
    /// 物料名称
    /// </summary>
    public string InventoryName { get; set; }

    /// <summary>
    /// 批次号
    /// </summary>
    public string BatchNo { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 操作时间
    /// </summary>
    public DateTime OpDateTime { get; set; }

    /// <summary>
    /// 操作人姓名
    /// </summary>
    public string OpUserName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}

#endregion

#region MO 工单

/// <summary>
/// 制造订单关联工单（产出分析视角）
/// </summary>
public class FinishedGoodsWorkOrderDto
{
    /// <summary>
    /// 工单标识
    /// </summary>
    public int WorkOrderId { get; set; }

    /// <summary>
    /// 工单号
    /// </summary>
    public string WorkOrderNo { get; set; }

    /// <summary>
    /// 工单状态
    /// </summary>
    public int WorkOrderStatus { get; set; }

    /// <summary>
    /// 工序标识
    /// </summary>
    public int? OperationId { get; set; }

    /// <summary>
    /// 工序名称
    /// </summary>
    public string OperationName { get; set; }

    /// <summary>
    /// 工序序号
    /// </summary>
    public int? OperationSn { get; set; }

    /// <summary>
    /// 工作中心标识
    /// </summary>
    public int WorkCenterId { get; set; }

    /// <summary>
    /// 工作中心编码
    /// </summary>
    public string WorkCenterCode { get; set; }

    /// <summary>
    /// 工作中心名称
    /// </summary>
    public string WorkCenterName { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal PlanQty { get; set; }

    /// <summary>
    /// 报工数量
    /// </summary>
    public decimal ReportedQty { get; set; }

    /// <summary>
    /// 不良数量
    /// </summary>
    public decimal BadQty { get; set; }

    /// <summary>
    /// 计划开始时间
    /// </summary>
    public DateTime PlanStartAt { get; set; }

    /// <summary>
    /// 计划结束时间
    /// </summary>
    public DateTime PlanEndAt { get; set; }
}

#endregion
