using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class StorageUnit
{
    public int StorageUnitId { get; set; }

    public int StorageZoneId { get; set; }

    public string StorageUnitCode { get; set; }

    public string StorageUnitName { get; set; }

    public int StorageRowCount { get; set; }

    public int StorageColCount { get; set; }

    public decimal Depth { get; set; }

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<OnsiteCurrentStock> OnsiteCurrentStock { get; set; } = new List<OnsiteCurrentStock>();

    public virtual ICollection<OnsiteStockRecord> OnsiteStockRecord { get; set; } = new List<OnsiteStockRecord>();

    public virtual ICollection<OnsiteStorageMateriaDef> OnsiteStorageMateriaDef { get; set; } = new List<OnsiteStorageMateriaDef>();

    public virtual ICollection<StorageCell> StorageCell { get; set; } = new List<StorageCell>();

    public virtual ICollection<StorageCol> StorageCol { get; set; } = new List<StorageCol>();

    public virtual ICollection<StorageRow> StorageRow { get; set; } = new List<StorageRow>();

    public virtual StorageZone StorageZone { get; set; }

    public virtual ICollection<ToolingCurrentStock> ToolingCurrentStock { get; set; } = new List<ToolingCurrentStock>();

    public virtual ICollection<ToolingStockRecord> ToolingStockRecord { get; set; } = new List<ToolingStockRecord>();
}
