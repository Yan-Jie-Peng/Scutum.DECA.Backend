using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SamplingPlanByDefect
{
    public int SamplingPlanDetailId { get; set; }

    public int SamplingPlanId { get; set; }

    /// <summary>
    /// 缺陷等级：1，致命缺陷（不允许），2，主要缺陷（2.5），3，次要缺陷（4.0）
    /// </summary>
    public int InspDefectSeverity { get; set; }

    /// <summary>
    /// Acceptable Quality Limit
    /// </summary>
    public decimal AqlValue { get; set; }

    /// <summary>
    /// Ac接受限
    /// </summary>
    public int AcceptPoint { get; set; }

    /// <summary>
    /// Re拒收限
    /// </summary>
    public int RejectPoint { get; set; }

    public virtual SamplingPlan SamplingPlan { get; set; }
}
