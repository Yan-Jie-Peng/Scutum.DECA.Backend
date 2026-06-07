using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class StorageRow
{
    public int StorageRowId { get; set; }

    public int StorageUnitId { get; set; }

    public string StorageRowName { get; set; }

    public int StorageRowIndex { get; set; }

    public virtual StorageUnit StorageUnit { get; set; }
}
