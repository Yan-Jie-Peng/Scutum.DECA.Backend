using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 出入库记���
/// </summary>
public partial class ToolingStockRecord
{
    public int ToolingStockRecordId { get; set; }

    /// <summary>
    /// 初始、入库、出库
    /// </summary>
    public int ToolingStockBizType { get; set; }

    public int ToolingId { get; set; }

    public int StorageZoneId { get; set; }

    public int StorageUnitId { get; set; }

    public int StorageCellId { get; set; }

    public int OperatedBy { get; set; }

    public DateTime OperatedTime { get; set; }

    public string Memo { get; set; }

    public virtual User OperatedByNavigation { get; set; }

    public virtual StorageCell StorageCell { get; set; }

    public virtual StorageUnit StorageUnit { get; set; }

    public virtual StorageZone StorageZone { get; set; }

    public virtual Tooling Tooling { get; set; }
}
