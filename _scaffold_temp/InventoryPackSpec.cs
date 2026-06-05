using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InventoryPackSpec
{
    public int InventoryPackSpecId { get; set; }

    public int InventoryId { get; set; }

    public int PackLevel { get; set; }

    public int PackUnit { get; set; }

    public decimal NetQty { get; set; }

    public decimal GrossQty { get; set; }

    public decimal Depth { get; set; }

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public virtual Inventory Inventory { get; set; }
}
