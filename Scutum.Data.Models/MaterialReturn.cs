using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MaterialReturn
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public int WorkOrderId { get; set; }

    public decimal ReturnQty { get; set; }

    public string ReturnReason { get; set; }

    public int UserId { get; set; }

    public DateTime ReturnedAt { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual User User { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
