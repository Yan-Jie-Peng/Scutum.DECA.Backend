using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 质检单 DTO
/// </summary>
public class InspOrderDto
{
    public int InspOrderId { get; set; }

    public DateOnly InspOrderDate { get; set; }

    public string InspOrderNo { get; set; }

    /// <summary>
    /// 状态：InspOrderStatus 枚举（创建 Create / 审核 Review）
    /// </summary>
    public int InspOrderStatus { get; set; }

    public string SourceType { get; set; }

    public int SourceId { get; set; }

    /// <summary>
    /// 来源单号（查询展示，如工单号/制令单号）
    /// </summary>
    public string SourceNo { get; set; }

    /// <summary>
    /// 控制计划阶段：ControlPlanStage 枚举
    /// </summary>
    public int ControlPlanStage { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    /// <summary>
    /// 产品批次
    /// </summary>
    public string BatchNo { get; set; }

    public int SipId { get; set; }

    public string SipName { get; set; }

    /// <summary>
    /// 来自质检规程（Sip）的检验类型：InspType 枚举
    /// </summary>
    public int InspType { get; set; }

    public decimal Qty { get; set; }

    public decimal QualifiedQty { get; set; }

    public string Memo { get; set; }

    public int CreatedBy { get; set; }

    public string CreatedByName { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public string ReviewedByName { get; set; }

    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 检验明细
    /// </summary>
    public List<InspOrderDetailDto> InspOrderDetail { get; set; } = new List<InspOrderDetailDto>();
}
