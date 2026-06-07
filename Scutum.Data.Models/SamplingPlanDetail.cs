using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SamplingPlanDetail
{
    public int SamplingPlanDetailId { get; set; }

    public int SamplingPlanId { get; set; }

    /// <summary>
    /// 检验等级：S1＜S2＜S3＜S4；Ⅰ＜Ⅱ＜Ⅲ；Default Ⅱ
    /// </summary>
    public int InspLevel { get; set; }

    /// <summary>
    /// 批量下限
    /// </summary>
    public int LotSizeMin { get; set; }

    /// <summary>
    /// 批量上限
    /// </summary>
    public int LotSizeMax { get; set; }

    /// <summary>
    /// 样本数量
    /// </summary>
    public int SampleSize { get; set; }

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
