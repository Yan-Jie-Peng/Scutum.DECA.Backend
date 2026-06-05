using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 产品能耗记录
/// </summary>
public partial class EnergyPdConsRecord
{
    public int EnergyPdConsRecordId { get; set; }

    /// <summary>
    /// Area/Work Center/Storage Zone/*Work Unit/*Equipment Module/Control Module
    /// </summary>
    public int PhysicalModelType { get; set; }

    /// <summary>
    /// Equipment Unit/Equipment Module/Control Module
    /// </summary>
    public int PhysicalModelId { get; set; }

    public int ProductId { get; set; }

    public decimal ProdQty { get; set; }

    public int EnergyId { get; set; }

    public DateTime StatsDate { get; set; }

    public int UnitId { get; set; }

    public decimal StatsValue { get; set; }

    public int DataCategory { get; set; }

    public string DataSource { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public string Memo { get; set; }

    public virtual Energy Energy { get; set; }

    public virtual Inventory Product { get; set; }
}
