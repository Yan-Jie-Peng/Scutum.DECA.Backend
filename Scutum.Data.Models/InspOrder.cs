using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 检验单
/// </summary>
public partial class InspOrder
{
    public int InspOrderId { get; set; }

    public DateOnly InspOrderDate { get; set; }

    public string InspOrderNo { get; set; }

    /// <summary>
    /// 生成Generate、制单Create、审核Review
    /// </summary>
    public int InspOrderStatus { get; set; }

    public string SourceType { get; set; }

    public int SourceId { get; set; }

    /// <summary>
    /// IQC, IPQC, FQC, OQC​
    /// </summary>
    public int ControlPlanStage { get; set; }

    public int? SipId { get; set; }

    /// <summary>
    /// 检测产品
    /// </summary>
    public int InventoryId { get; set; }

    /// <summary>
    /// 产品批次
    /// </summary>
    public string BatchNo { get; set; }

    public string ErpInspOrderNo { get; set; }

    /// <summary>
    /// 检测数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public decimal QualifiedQty { get; set; }

    /// <summary>
    /// 生成时间
    /// </summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>
    /// 生成人
    /// </summary>
    public int GeneratedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public string Memo { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public int InspType { get; set; }

    public int InspResult { get; set; }

    public int? JudgedBy { get; set; }

    public string MachineNo { get; set; }

    public string Technician { get; set; }

    public DateTime? JudgedAt { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual User GeneratedByNavigation { get; set; }

    public virtual ICollection<InspOrderDefectDetail> InspOrderDefectDetail { get; set; } = new List<InspOrderDefectDetail>();

    public virtual ICollection<InspOrderDetail> InspOrderDetail { get; set; } = new List<InspOrderDetail>();

    public virtual Inventory Inventory { get; set; }

    public virtual User JudgedByNavigation { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual Sip Sip { get; set; }
}
