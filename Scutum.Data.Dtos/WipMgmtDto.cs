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

    /// <summary>
    /// 追溯节点列表
    /// </summary>
    public List<LineSideTraceNodeDto> Nodes { get; set; } = new List<LineSideTraceNodeDto>();

    /// <summary>
    /// 追溯关系边列表
    /// </summary>
    public List<LineSideTraceLinkDto> Links { get; set; } = new List<LineSideTraceLinkDto>();
}

/// <summary>
/// 追溯节点
/// </summary>
public class LineSideTraceNodeDto
{
    /// <summary>
    /// 节点Id
    /// </summary>
    public string NodeId { get; set; }

    /// <summary>
    /// MfgOrder / WorkCenter / MaterialFlow
    /// </summary>
    public string NodeType { get; set; }

    /// <summary>
    /// 标题
    /// </summary>
    public string Title { get; set; }

    /// <summary>
    /// 副标题
    /// </summary>
    public string SubTitle { get; set; }

    /// <summary>
    /// 详情
    /// </summary>
    public string Detail { get; set; }
}

/// <summary>
/// 追溯关系边
/// </summary>
public class LineSideTraceLinkDto
{
    /// <summary>
    /// 起始节点Id
    /// </summary>
    public string FromNodeId { get; set; }

    /// <summary>
    /// 目标节点Id
    /// </summary>
    public string ToNodeId { get; set; }

    /// <summary>
    /// 关系类型
    /// </summary>
    public string Relation { get; set; }
}

#endregion

#region 工序在制品

/// <summary>
/// 工序在制品明细（按执行中工单）
/// </summary>
public class ProductionWipDetailDto
{
    /// <summary>
    /// 工单Id
    /// </summary>
    public int WorkOrderId { get; set; }

    /// <summary>
    /// 工单号
    /// </summary>
    public string WorkOrderNo { get; set; }

    /// <summary>
    /// 制造订单Id
    /// </summary>
    public int MfgOrderId { get; set; }

    /// <summary>
    /// 制造订单号
    /// </summary>
    public string MfgOrderNo { get; set; }

    /// <summary>
    /// 工作中心Id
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
    /// 工序Id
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
    /// 产品Id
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
    /// 工单状态
    /// </summary>
    public int WorkOrderStatus { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal PlanQty { get; set; }

    /// <summary>
    /// 已报工数量
    /// </summary>
    public decimal ReportedQty { get; set; }

    /// <summary>
    /// 不良数量
    /// </summary>
    public decimal BadQty { get; set; }

    /// <summary>
    /// 工序在制品 = PlanQty − ReportedQty
    /// </summary>
    public decimal ProductionWipQty { get; set; }

    /// <summary>
    /// 计划开始时间
    /// </summary>
    public DateTime? PlanStartAt { get; set; }

    /// <summary>
    /// 最后报工时间
    /// </summary>
    public DateTime? LastReportAt { get; set; }
}

#endregion
