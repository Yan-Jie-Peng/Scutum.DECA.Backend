using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class StorageCol
{
    public int StorageColId { get; set; }

    public int StorageUnitId { get; set; }

    public string StorageColName { get; set; }

    public int StorageColIndex { get; set; }

    public virtual StorageUnit StorageUnit { get; set; }
}
