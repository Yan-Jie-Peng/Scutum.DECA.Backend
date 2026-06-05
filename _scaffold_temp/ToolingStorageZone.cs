using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ToolingStorageZone
{
    public int ToolingStorageZoneId { get; set; }

    public int ToolingTypeId { get; set; }

    public int StorageZoneId { get; set; }

    public virtual StorageZone StorageZone { get; set; }

    public virtual ToolingType ToolingType { get; set; }
}
