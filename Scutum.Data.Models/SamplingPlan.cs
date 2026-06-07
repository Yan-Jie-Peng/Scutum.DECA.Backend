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
    /// 设计Design-审核Review-发布Release-废止Obsolete
    /// </summary>
    public int SamplingPlanStatus { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<SamplingPlanDetail> SamplingPlanDetail { get; set; } = new List<SamplingPlanDetail>();
}
