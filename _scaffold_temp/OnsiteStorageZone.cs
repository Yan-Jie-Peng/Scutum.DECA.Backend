using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class OnsiteStorageZone
{
    public int OnsiteStorageZoneId { get; set; }

    public int StorageZoneId { get; set; }

    public bool IsShared { get; set; }

    public int WorkCenterId { get; set; }

    public virtual StorageZone StorageZone { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }
}
