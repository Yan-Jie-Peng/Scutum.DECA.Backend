using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ToolingCurrentStock
{
    public int ToolingCurrentStockId { get; set; }

    public int ToolingId { get; set; }

    public int StorageZoneId { get; set; }

    public int StorageUnitId { get; set; }

    public int StorageCellId { get; set; }

    public int Qty { get; set; }

    public virtual StorageCell StorageCell { get; set; }

    public virtual StorageUnit StorageUnit { get; set; }

    public virtual StorageZone StorageZone { get; set; }

    public virtual Tooling Tooling { get; set; }
}
