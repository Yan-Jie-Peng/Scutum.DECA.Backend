using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class StorageRowDto
{
    public int StorageRowId { get; set; }

    public int StorageUnitId { get; set; }

    public string StorageRowName { get; set; }

    public int StorageRowIndex { get; set; }

    public virtual StorageUnitDto StorageUnit { get; set; }
}
