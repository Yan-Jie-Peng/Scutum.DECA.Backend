using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

#region 线边仓总览

/// <summary>
/// 工厂级线边仓概览
/// </summary>
public class LineSideOverviewDto
{
    /// <summary>
    /// 工厂 Id
    /// </summary>
    public int SiteId { get; set; }

    /// <summary>
    /// 统计范围内工作中心数量
    /// </summary>
    public int WorkCenterCount { get; set; }

    /// <summary>
    /// 线边物料种类数（去重 InventoryId）
    /// </summary>
    public int MaterialKindCount { get; set; }

    /// <summary>
    /// 线边现有量合计
    /// </summary>
    public decimal LineSideTotalQty { get; set; }

    /// <summary>
    /// 待收叫料量合计（按 MO+物料汇总）
    /// </summary>
    public decimal PendingReceiveTotalQty { get; set; }

    /// <summary>
    /// 存在负库存或数据异常的工作中心数
    /// </summary>
    public int AbnormalWorkCenterCount { get; set; }

    /// <summary>
    /// 统计时间
    /// </summary>
    public DateTime StatAt { get; set; }
}

/// <summary>
/// 工作中心线边仓汇总（看板卡片，与工序在制品分接口查询）
/// </summary>
public class WorkCenterLineSideSummaryDto
{
    public int WorkCenterId { get; set; }

    public int AreaId { get; set; }

    public string AreaName { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    /// <summary>
    /// 关联在制制造订单数
    /// </summary>
    public int ActiveMfgOrderCount { get; set; }

    /// <summary>
    /// 线边物料种类数
    /// </summary>
    public int MaterialKindCount { get; set; }

    /// <summary>
    /// 线边现有量 = 收料 − 耗料 − 退料
    /// </summary>
    public decimal LineSideTotalQty { get; set; }

    /// <summary>
    /// 待收叫料量 = 叫料累计 − 收料累计（按 MO+物料）
    /// </summary>
    public decimal PendingReceiveQty { get; set; }

    /// <summary>
    /// 是否存在负线边库存
    /// </summary>
    public bool HasNegativeBalance { get; set; }

    /// <summary>
    /// 统计时间
    /// </summary>
    public DateTime StatAt { get; set; }
}

#endregion

#region 线边仓明细

/// <summary>
/// 线边仓库存平衡明细（按 MO + 物料 + 批次）
/// </summary>
public class LineSideBalanceDto
{
    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    /// <summary>
    /// 批次号，空串表示未区分批次
    /// </summary>
    public string BatchNo { get; set; }

    /// <summary>
    /// 叫料累计（MO+物料维度，同 MO+物料下各批次行相同）
    /// </summary>
    public decimal RequestQty { get; set; }

    public decimal ReceivedQty { get; set; }

    public decimal ConsumedQty { get; set; }

    public decimal ReturnedQty { get; set; }

    /// <summary>
    /// 待收量 = RequestQty − 同 MO+物料收料累计
    /// </summary>
    public decimal PendingReceiveQty { get; set; }

    /// <summary>
    /// 线边现有量 = ReceivedQty − ConsumedQty − ReturnedQty（本批次）
    /// </summary>
    public decimal LineSideQty { get; set; }

    public DateTime? LastReceiveAt { get; set; }

    public DateTime? LastConsumeAt { get; set; }
}

#endregion

#region 线边流水

/// <summary>
/// 线边仓统一流水记录
/// </summary>
public class LineSideFlowRecordDto
{
    public int Id { get; set; }

    /// <summary>
    /// 流水类型，参见 LineSideFlowType
    /// </summary>
    public int FlowType { get; set; }

    public string FlowTypeName { get; set; }

    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public string BatchNo { get; set; }

    public decimal Qty { get; set; }

    /// <summary>
    /// 耗料方式，仅 FlowType=Consumption 时有值
    /// </summary>
    public int? ConsumptionMode { get; set; }

    public int OpUserId { get; set; }

    public string OpUserName { get; set; }

    public DateTime OpDateTime { get; set; }

    public string Memo { get; set; }
}

/// <summary>
/// 待收叫料明细（叫料累计大于收料累计）
/// </summary>
public class PendingRequirementDto
{
    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public decimal RequestQty { get; set; }

    public decimal ReceivedQty { get; set; }

    public decimal PendingReceiveQty { get; set; }

    public DateTime? LastRequestAt { get; set; }
}

#endregion

#region 线边追溯

/// <summary>
/// 线边追溯结果
/// </summary>
public class LineSideTraceResultDto
{
    /// <summary>
    /// 追溯入口类型：BatchNo / MfgOrderId / WorkCenterId
    /// </summary>
    public string TraceEntryType { get; set; }

    /// <summary>
    /// 追溯入口值
    /// </summary>
    public string TraceEntryValue { get; set; }

    public List<LineSideTraceNodeDto> Nodes { get; set; } = new List<LineSideTraceNodeDto>();

    public List<LineSideTraceLinkDto> Links { get; set; } = new List<LineSideTraceLinkDto>();
}

/// <summary>
/// 追溯节点
/// </summary>
public class LineSideTraceNodeDto
{
    public string NodeId { get; set; }

    /// <summary>
    /// Batch / MfgOrder / WorkOrder / Operation / WorkCenter / MaterialFlow
    /// </summary>
    public string NodeType { get; set; }

    public string Title { get; set; }

    public string SubTitle { get; set; }

    public string Detail { get; set; }
}

/// <summary>
/// 追溯关系边
/// </summary>
public class LineSideTraceLinkDto
{
    public string FromNodeId { get; set; }

    public string ToNodeId { get; set; }

    public string Relation { get; set; }
}

#endregion

#region 工序在制品

/// <summary>
/// 工厂级工序在制品概览
/// </summary>
public class ProductionWipOverviewDto
{
    public int SiteId { get; set; }

    public int WorkCenterCount { get; set; }

    public int InProcessWorkOrderCount { get; set; }

    /// <summary>
    /// 工序在制品数量合计
    /// </summary>
    public decimal ProductionWipTotalQty { get; set; }

    /// <summary>
    /// 不良在制合计
    /// </summary>
    public decimal BadWipTotalQty { get; set; }

    public DateTime StatAt { get; set; }
}

/// <summary>
/// 工作中心工序在制品汇总（与线边仓分接口查询）
/// </summary>
public class WorkCenterProductionWipSummaryDto
{
    public int WorkCenterId { get; set; }

    public int AreaId { get; set; }

    public string AreaName { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    /// <summary>
    /// 执行中工单数
    /// </summary>
    public int InProcessWorkOrderCount { get; set; }

    /// <summary>
    /// 计划数量合计
    /// </summary>
    public decimal PlanQty { get; set; }

    /// <summary>
    /// 已报工良品合计
    /// </summary>
    public decimal ReportedQty { get; set; }

    /// <summary>
    /// 不良品合计
    /// </summary>
    public decimal BadQty { get; set; }

    /// <summary>
    /// 工序在制品 = 计划量 − 已报工良品
    /// </summary>
    public decimal ProductionWipQty { get; set; }

    public DateTime StatAt { get; set; }
}

/// <summary>
/// 工序在制品明细（按执行中工单）
/// </summary>
public class ProductionWipDetailDto
{
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    public int MfgOrderId { get; set; }

    public string MfgOrderNo { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public int? OperationId { get; set; }

    public string OperationName { get; set; }

    public int? OperationSn { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public int WorkOrderStatus { get; set; }

    public decimal PlanQty { get; set; }

    public decimal ReportedQty { get; set; }

    public decimal BadQty { get; set; }

    /// <summary>
    /// 工序在制品 = PlanQty − ReportedQty
    /// </summary>
    public decimal ProductionWipQty { get; set; }

    public DateTime? StartDateTime { get; set; }

    public DateTime? LastReportAt { get; set; }
}

#endregion
