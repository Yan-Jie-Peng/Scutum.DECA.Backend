using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 抽样计划/抽样方案
/// </summary>
public partial class SamplingPlan
{
    public int SamplingPlanId { get; set; }

    public string SamplingPlanNo { get; set; }

    public int SamplingPlanStatus { get; set; }

    /// <summary>
    /// 自定义方案
    /// </summary>
    public bool IsSelfDefine { get; set; }

    /// <summary>
    /// S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ
    /// </summary>
    public int InspLevel { get; set; }

    /// <summary>
    /// 样本数量
    /// </summary>
    public int SamplingSize { get; set; }

    /// <summary>
    /// 抽样间隔类型：0，None，1，Number定量；2，Time定时；Defalult 0
    /// </summary>
    public int SamplingIntervalType { get; set; }

    /// <summary>
    /// 抽检间隔：Defalult 0
    /// </summary>
    public int SamplingInterval { get; set; }

    /// <summary>
    /// 抽样方法描述
    /// </summary>
    public string SamplingMethodDesc { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<SamplingPlanByDefect> SamplingPlanByDefect { get; set; } = new List<SamplingPlanByDefect>();

    public virtual ICollection<SamplingPlanTransRcd> SamplingPlanTransRcd { get; set; } = new List<SamplingPlanTransRcd>();
}
