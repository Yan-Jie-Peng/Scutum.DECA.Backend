using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ToolingCurrentStockDto
{
    public int ToolingCurrentStockId { get; set; }

    public int ToolingId { get; set; }

    public int StorageZoneId { get; set; }

    public int StorageUnitId { get; set; }

    public int StorageCellId { get; set; }

    public int Qty { get; set; }
}
