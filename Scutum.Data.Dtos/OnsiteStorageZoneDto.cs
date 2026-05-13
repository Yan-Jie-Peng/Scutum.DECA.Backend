using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class OnsiteStorageZoneDto
{
    public int OnsiteStorageZoneId { get; set; }

    public int StorageZoneId { get; set; }

    public bool IsShared { get; set; }

    public int WorkCenterId { get; set; }
}
