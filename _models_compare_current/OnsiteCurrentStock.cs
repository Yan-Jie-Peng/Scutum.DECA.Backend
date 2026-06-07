using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class OnsiteCurrentStock
{
    public int OnsiteCurrentStockId { get; set; }

    public int MaterialId { get; set; }

    public int StorageZoneId { get; set; }

    public int StorageUnitId { get; set; }

    public int StorageCellId { get; set; }

    public string BatchNo { get; set; }

    public int Qty { get; set; }

    public virtual Inventory Material { get; set; }

    public virtual StorageCell StorageCell { get; set; }

    public virtual StorageUnit StorageUnit { get; set; }

    public virtual StorageZone StorageZone { get; set; }
}
