using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class StorageUnitDto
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

    public virtual ICollection<StorageCellDto> StorageCell { get; set; } = new List<StorageCellDto>();

    public virtual ICollection<StorageColDto> StorageCol { get; set; } = new List<StorageColDto>();

    public virtual ICollection<StorageRowDto> StorageRow { get; set; } = new List<StorageRowDto>();

    public virtual StorageZoneDto StorageZone { get; set; }
}
