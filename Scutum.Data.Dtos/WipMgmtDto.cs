using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

#region 线边追溯

/// <summary>
/// 线边追溯结果
/// </summary>
public class LineSideTraceResultDto
{
    /// <summary>
    /// 追溯入口类型：MfgOrderId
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
    /// MfgOrder / WorkCenter / MaterialFlow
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
