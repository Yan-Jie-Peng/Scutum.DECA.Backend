using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class StorageColDto
{
    public int StorageColId { get; set; }

    public int StorageUnitId { get; set; }

    public string StorageColName { get; set; }

    public int StorageColIndex { get; set; }

    public virtual StorageUnitDto StorageUnit { get; set; }
}
