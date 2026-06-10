using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 作业规程
/// </summary>
public partial class Sop
{
    public int SopId { get; set; }

    public int ProductId { get; set; }

    public string SopName { get; set; }

    /// <summary>
    /// 设计Design-审核Review-发布Release-废止Obsolete
    /// </summary>
    public int SopStatus { get; set; }

    public string SopVersion { get; set; }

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

    public virtual User ObsoletedByNavigation { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual User ReleasedByNavigation { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual ICollection<WorkInstruction> WorkInstruction { get; set; } = new List<WorkInstruction>();
}
