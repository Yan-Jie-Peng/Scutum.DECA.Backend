using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 退料
/// </summary>
public partial class MaterialReturn
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public int MfgOrderId { get; set; }

    public string BatchNo { get; set; }

    public decimal ReturnQty { get; set; }

    public string ReturnReason { get; set; }

    public int ReturnedBy { get; set; }

    public DateTime ReturnedAt { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual User ReturnedByNavigation { get; set; }
}
