namespace Scutum.Data.Dtos;

/// <summary>
/// 抽样方案明细 DTO
/// </summary>
public class SamplingPlanDetailDto
{
    public int SamplingPlanDetailId { get; set; }

    public int SamplingPlanId { get; set; }

    /// <summary>
    /// 检验等级
    /// </summary>
    public int InspLevel { get; set; }

    public int LotSizeMin { get; set; }

    public int LotSizeMax { get; set; }

    public int SampleSize { get; set; }

    public decimal AqlValue { get; set; }

    public int AcceptPoint { get; set; }

    public int RejectPoint { get; set; }
}
