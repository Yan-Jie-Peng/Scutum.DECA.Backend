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
    /// 状态：Design / Review / Release / Obsolete（与 BomStatus 取值一致）
    /// </summary>
    public int SamplingPlanStatus { get; set; }

    public string Memo { get; set; }

    public List<SamplingPlanDetailDto> SamplingPlanDetail { get; set; } = new List<SamplingPlanDetailDto>();
}
