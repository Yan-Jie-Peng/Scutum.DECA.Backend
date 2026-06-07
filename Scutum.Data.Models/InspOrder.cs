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

    public int InspOrderStatus { get; set; }

    public string SourceType { get; set; }

    public int SourceId { get; set; }

    /// <summary>
    /// IQC, IPQC, FQC, OQC​
    /// </summary>
    public int ControlPlanStage { get; set; }

    public int SipId { get; set; }

    /// <summary>
    /// 检测产品
    /// </summary>
    public int InventoryId { get; set; }

    /// <summary>
    /// 产品批次
    /// </summary>
    public string BatchNo { get; set; }

    /// <summary>
    /// 检测数量
    /// </summary>
    public decimal Qty { get; set; }

    /// <summary>
    /// 合格数量
    /// </summary>
    public decimal QualifiedQty { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<InspOrderDetail> InspOrderDetail { get; set; } = new List<InspOrderDetail>();

    public virtual ICollection<InspOrderTransRcd> InspOrderTransRcd { get; set; } = new List<InspOrderTransRcd>();

    public virtual Inventory Inventory { get; set; }

    public virtual Sip Sip { get; set; }
}
