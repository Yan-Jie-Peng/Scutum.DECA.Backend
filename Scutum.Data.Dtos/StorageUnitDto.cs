using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class StorageUnitDto
{
    public int StorageUnitId { get; set; }

    public int StorageZoneId { get; set; }

    public string StorageUnitName { get; set; }

    public int StorageRowCount { get; set; }

    public int StorageColCount { get; set; }

    public decimal Depth { get; set; }

    public decimal Width { get; set; }

    public decimal Height { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<StorageCellDto> StorageCell { get; set; } = new List<StorageCellDto>();

    public virtual StorageZoneDto StorageZone { get; set; }
}
