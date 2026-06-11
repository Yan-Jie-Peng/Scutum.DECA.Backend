using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ToolingStockRecordDto
{
    public int ToolingStockRecordId { get; set; }

    public int ToolingStockBizType { get; set; }

    public int ToolingId { get; set; }

    public int OperatedBy { get; set; }

    public int StorageZoneId { get; set; }

    public int StorageUnitId { get; set; }

    public int StorageCellId { get; set; }

    public DateTime OperatedTime { get; set; }

    public string Memo { get; set; }
}
