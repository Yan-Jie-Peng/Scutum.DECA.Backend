using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class StorageZone
{
    public int StorageZoneId { get; set; }

    public int AreaId { get; set; }

    public string StorageZoneCode { get; set; }

    public string StorageZoneName { get; set; }

    public bool HasStorageUnit { get; set; }

    public bool IsDisable { get; set; }

    public string Memo { get; set; }
    public int StorageType { get; set; }

    public virtual Area Area { get; set; }

    public virtual ICollection<OnsiteCurrentStock> OnsiteCurrentStock { get; set; } = new List<OnsiteCurrentStock>();

    public virtual ICollection<OnsiteStockRecord> OnsiteStockRecord { get; set; } = new List<OnsiteStockRecord>();

    public virtual ICollection<OnsiteStorageMateriaDef> OnsiteStorageMateriaDef { get; set; } = new List<OnsiteStorageMateriaDef>();

    public virtual ICollection<OnsiteStorageZone> OnsiteStorageZone { get; set; } = new List<OnsiteStorageZone>();

    public virtual ICollection<ProdCpltOrder> ProdCpltOrder { get; set; } = new List<ProdCpltOrder>();

    public virtual ICollection<StorageUnit> StorageUnit { get; set; } = new List<StorageUnit>();

    public virtual ICollection<ToolingCurrentStock> ToolingCurrentStock { get; set; } = new List<ToolingCurrentStock>();

    public virtual ICollection<ToolingStockRecord> ToolingStockRecord { get; set; } = new List<ToolingStockRecord>();

    public virtual ICollection<ToolingStorageZone> ToolingStorageZone { get; set; } = new List<ToolingStorageZone>();
}
