using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class StorageCellDto
{
    public int StorageCellId { get; set; }

    public int StorageUnitId { get; set; }

    public string StorageCellName { get; set; }

    public int StorageRowIndexBegin { get; set; }

    public int StorageColIndexBegin { get; set; }

    public int StorageRowIndexEnd { get; set; }

    public int StorageColIndexEnd { get; set; }

    public virtual StorageUnitDto StorageUnit { get; set; }
}
