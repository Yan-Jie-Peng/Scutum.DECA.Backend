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

    public int InventoryId { get; set; }

    public int SipId { get; set; }

    public decimal Qty { get; set; }

    public decimal QualifiedQty { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<InspOrderItem> InspOrderItem { get; set; } = new List<InspOrderItem>();

    public virtual ICollection<InspOrderPropItem> InspOrderPropItem { get; set; } = new List<InspOrderPropItem>();

    public virtual ICollection<InspOrderToWo> InspOrderToWo { get; set; } = new List<InspOrderToWo>();

    public virtual ICollection<InspOrderTransRcd> InspOrderTransRcd { get; set; } = new List<InspOrderTransRcd>();

    public virtual Inventory Inventory { get; set; }

    public virtual Sip Sip { get; set; }
}
