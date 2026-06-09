namespace Scutum.Data.Dtos;

/// <summary>
/// 抽样方案明细 DTO
/// </summary>
public class SamplingPlanDetailDto
{
    public int SamplingPlanDetailId { get; set; }

    public int SamplingPlanId { get; set; }

    /// <summary>
    /// 检验等级：InspLevel 枚举（S-1～S-4；Ⅰ～Ⅲ，默认 Ⅱ）
    /// </summary>
    public int InspLevel { get; set; }

    public int LotSizeMin { get; set; }

    public int LotSizeMax { get; set; }

    public int SampleSize { get; set; }

    public decimal AqlValue { get; set; }

    public int AcceptPoint { get; set; }

    public int RejectPoint { get; set; }
}
