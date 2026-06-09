using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 抽样方案
/// </summary>
public partial class SamplingPlan
{
    public int SamplingPlanId { get; set; }

    public string SamplingPlanNo { get; set; }

    /// <summary>
    /// 设计Design-审核Review-废止Obsolete
    /// </summary>
    public int SamplingPlanStatus { get; set; }

    public DateTime DesignedAt { get; set; }

    public int DesignedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string Memo { get; set; }

    public virtual User DesignedByNavigation { get; set; }

    public virtual User ObsoletedByNavigation { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual ICollection<SamplingPlanDetail> SamplingPlanDetail { get; set; } = new List<SamplingPlanDetail>();
}
