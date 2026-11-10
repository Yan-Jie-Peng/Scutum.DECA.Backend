using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备保养规程
/// </summary>
public partial class EqMaintSpec
{
    public int EqMaintSpecId { get; set; }

    public int EqClassId { get; set; }

    public string EqMaintSpecCode { get; set; }

    public string EqMaintSpecName { get; set; }

    public string EqMaintSpecVersion { get; set; }

    public int EqMaintSpecStatus { get; set; }

    public int MaintCycleType { get; set; }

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

    public virtual ICollection<EqMaintItem> EqMaintItem { get; set; } = new List<EqMaintItem>();

    public virtual ICollection<EqMaintOrder> EqMaintOrder { get; set; } = new List<EqMaintOrder>();

    public virtual User ObsoletedByNavigation { get; set; }

    public virtual User ReleasedByNavigation { get; set; }

    public virtual User ReviewedByNavigation { get; set; }
}
