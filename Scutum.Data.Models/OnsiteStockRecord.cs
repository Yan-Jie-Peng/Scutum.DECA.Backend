using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 出入库记录
/// </summary>
public partial class OnsiteStockRecord
{
    public int OnsiteStockRecordId { get; set; }

    public int OnsiteStockBizType { get; set; }

    public int StorageZoneId { get; set; }

    public int StorageUnitId { get; set; }

    public int StorageCellId { get; set; }

    public int MaterialId { get; set; }

    public string BatchNo { get; set; }

    public decimal Qty { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public string Memo { get; set; }

    public virtual Inventory Material { get; set; }

    public virtual ICollection<MaterialReqToOsr> MaterialReqToOsr { get; set; } = new List<MaterialReqToOsr>();

    public virtual StorageCell StorageCell { get; set; }

    public virtual StorageUnit StorageUnit { get; set; }

    public virtual StorageZone StorageZone { get; set; }
}
