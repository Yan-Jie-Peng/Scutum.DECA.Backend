using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 抽样方案 DTO
/// </summary>
public class SamplingPlanDto
{
    public int SamplingPlanId { get; set; }

    public string SamplingPlanNo { get; set; }

    /// <summary>
    /// 状态：SamplingPlanStatus 枚举（设计 / 审核 / 废止）
    /// </summary>
    public int SamplingPlanStatus { get; set; }

    public string Memo { get; set; }

    public int DesignedBy { get; set; }

    public string DesignedByName { get; set; }

    public DateTime DesignedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public string ReviewedByName { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string ObsoletedByName { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    public List<SamplingPlanDetailDto> SamplingPlanDetail { get; set; } = new List<SamplingPlanDetailDto>();
}
