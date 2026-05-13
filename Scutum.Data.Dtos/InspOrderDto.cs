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
    /// 状态：InspOrderStatus 枚举（创建/检验/待评审/完成/关闭）
    /// </summary>
    public int InspOrderStatus { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public int SipId { get; set; }

    public string SipCode { get; set; }

    public string SipName { get; set; }

    /// <summary>
    /// 来自质检规程（Sip）的检验类型：InspType 枚举
    /// </summary>
    public int InspType { get; set; }

    /// <summary>
    /// 对应工单（通过 InspOrderToWo 关联）
    /// </summary>
    public int WorkOrderId { get; set; }

    /// <summary>
    /// 工单号（WorkOrderNo）
    /// </summary>
    public string WorkOrderNo { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public decimal Qty { get; set; }

    public decimal QualifiedQty { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public string OpUserName { get; set; }

    public DateTime OpDateTime { get; set; }

    /// <summary>
    /// 质检单属性
    /// </summary>
    public List<InspOrderPropItemDto> InspOrderPropItem { get; set; } = new List<InspOrderPropItemDto>();

    /// <summary>
    /// 检测项目结果
    /// </summary>
    public List<InspOrderItemDto> InspOrderItem { get; set; } = new List<InspOrderItemDto>();
}
