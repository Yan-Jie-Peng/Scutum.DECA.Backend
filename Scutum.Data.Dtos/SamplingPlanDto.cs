using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 抽样方案 DTO
/// </summary>
public class SamplingPlanDto
{
    /// <summary>
    /// 抽样方案 ID
    /// </summary>
    public int SamplingPlanId { get; set; }

    /// <summary>
    /// 抽样方案编号
    /// </summary>
    public string SamplingPlanNo { get; set; }

    /// <summary>
    /// 状态：SamplingPlanStatus 枚举（设计 / 审核 / 废止）
    /// </summary>
    public int SamplingPlanStatus { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 设计人 ID
    /// </summary>
    public int DesignedBy { get; set; }

    /// <summary>
    /// 设计人姓名
    /// </summary>
    public string DesignedByName { get; set; }

    /// <summary>
    /// 设计时间
    /// </summary>
    public DateTime DesignedAt { get; set; }

    /// <summary>
    /// 审核人 ID
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核人姓名
    /// </summary>
    public string ReviewedByName { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 废止人 ID
    /// </summary>
    public int? ObsoletedBy { get; set; }

    /// <summary>
    /// 废止人姓名
    /// </summary>
    public string ObsoletedByName { get; set; }

    /// <summary>
    /// 废止时间
    /// </summary>
    public DateTime? ObsoletedAt { get; set; }

    /// <summary>
    /// 抽样方案明细集合
    /// </summary>
    public List<SamplingPlanDetailDto> SamplingPlanDetail { get; set; } = new List<SamplingPlanDetailDto>();
}
