using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MaterialRecive
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public int WorkOrderId { get; set; }

    public decimal ReceivedQty { get; set; }

    public int ReceivedBy { get; set; }

    public DateTime ReceivedAt { get; set; }

    public string Memo { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual User ReceivedByNavigation { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
