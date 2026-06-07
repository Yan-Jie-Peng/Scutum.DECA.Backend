using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class StorageCellDto
{
    public int StorageCellId { get; set; }

    public int StorageUnitId { get; set; }

    public string StorageCellName { get; set; }

    public int StorageTopIndex { get; set; }

    public int StorageLeftIndex { get; set; }

    public int StorageRightIndex { get; set; }

    public int StorageBottomIndex { get; set; }

    public virtual StorageUnitDto StorageUnit { get; set; }
}
