using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备点检规程
/// </summary>
public partial class EqInspSpec
{
    public int EqInspSpecId { get; set; }

    public int EqClassId { get; set; }

    public string EqInspSpecCode { get; set; }

    public string EqInspSpecName { get; set; }

    public string EqInspSpecVersion { get; set; }

    public int EqInspSpecStatus { get; set; }

    public int InspCycleType { get; set; }

    public string CycleValue { get; set; }

    public DateTime DesignedAt { get; set; }

    public int DesignedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public int? ReleasedBy { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string Memo { get; set; }

    public virtual User DesignedByNavigation { get; set; }

    public virtual EqClass EqClass { get; set; }

    public virtual ICollection<EqInspItem> EqInspItem { get; set; } = new List<EqInspItem>();

    public virtual ICollection<EqInspOrder> EqInspOrder { get; set; } = new List<EqInspOrder>();

    public virtual User ObsoletedByNavigation { get; set; }

    public virtual User ReleasedByNavigation { get; set; }

    public virtual User ReviewedByNavigation { get; set; }
}
