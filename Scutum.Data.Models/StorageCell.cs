using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class StorageCell
{
    public int StorageCellId { get; set; }

    public int StorageUnitId { get; set; }

    public string StorageCellName { get; set; }

    public int StorageTopIndex { get; set; }

    public int StorageLeftIndex { get; set; }

    public int StorageRightIndex { get; set; }

    public int StorageBottomIndex { get; set; }

    public virtual ICollection<OnsiteCurrentStock> OnsiteCurrentStock { get; set; } = new List<OnsiteCurrentStock>();

    public virtual ICollection<OnsiteStockRecord> OnsiteStockRecord { get; set; } = new List<OnsiteStockRecord>();

    public virtual ICollection<OnsiteStorageMateriaDef> OnsiteStorageMateriaDef { get; set; } = new List<OnsiteStorageMateriaDef>();

    public virtual ICollection<ProdCpltOrder> ProdCpltOrder { get; set; } = new List<ProdCpltOrder>();

    public virtual StorageUnit StorageUnit { get; set; }

    public virtual ICollection<ToolingCurrentStock> ToolingCurrentStock { get; set; } = new List<ToolingCurrentStock>();

    public virtual ICollection<ToolingStockRecord> ToolingStockRecord { get; set; } = new List<ToolingStockRecord>();
}
