using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class StorageCell
{
    public int StorageCellId { get; set; }

    public int StorageUnitId { get; set; }

    public string StorageCellName { get; set; }

    public int StorageRowIndexBegin { get; set; }

    public int StorageColIndexBegin { get; set; }

    public int StorageRowIndexEnd { get; set; }

    public int StorageColIndexEnd { get; set; }

    public virtual ICollection<OnsiteCurrentStock> OnsiteCurrentStock { get; set; } = new List<OnsiteCurrentStock>();

    public virtual ICollection<OnsiteStockRecord> OnsiteStockRecord { get; set; } = new List<OnsiteStockRecord>();

    public virtual ICollection<OnsiteStorageMateriaDef> OnsiteStorageMateriaDef { get; set; } = new List<OnsiteStorageMateriaDef>();

    public virtual StorageUnit StorageUnit { get; set; }

    public virtual ICollection<ToolingCurrentStock> ToolingCurrentStock { get; set; } = new List<ToolingCurrentStock>();

    public virtual ICollection<ToolingStockRecord> ToolingStockRecord { get; set; } = new List<ToolingStockRecord>();
}
