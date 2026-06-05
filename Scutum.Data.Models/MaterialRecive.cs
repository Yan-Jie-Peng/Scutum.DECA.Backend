using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 收料
/// </summary>
public partial class MaterialRecive
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public int MfgOrderId { get; set; }

    public string BatchNo { get; set; }

    public decimal ReceivedQty { get; set; }

    public int ReceivedBy { get; set; }

    public DateTime ReceivedAt { get; set; }

    public string Memo { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual User ReceivedByNavigation { get; set; }
}
