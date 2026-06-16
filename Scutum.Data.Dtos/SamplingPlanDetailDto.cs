namespace Scutum.Data.Dtos;

/// <summary>
/// 抽样方案明细 DTO
/// </summary>
public class SamplingPlanDetailDto
{
    /// <summary>
    /// 抽样方案明细 ID
    /// </summary>
    public int SamplingPlanDetailId { get; set; }

    /// <summary>
    /// 抽样方案 ID
    /// </summary>
    public int SamplingPlanId { get; set; }

    /// <summary>
    /// 检验等级：InspLevel 枚举（S-1～S-4；Ⅰ～Ⅲ，默认 Ⅱ）
    /// </summary>
    public int InspLevel { get; set; }

    /// <summary>
    /// 批量最小值
    /// </summary>
    public int LotSizeMin { get; set; }

    /// <summary>
    /// 批量最大值
    /// </summary>
    public int LotSizeMax { get; set; }

    /// <summary>
    /// 样本数量
    /// </summary>
    public int SampleSize { get; set; }

    /// <summary>
    /// AQL 值
    /// </summary>
    public decimal AqlValue { get; set; }

    /// <summary>
    /// 接收数（Ac）
    /// </summary>
    public int AcceptPoint { get; set; }

    /// <summary>
    /// 拒收数（Re）
    /// </summary>
    public int RejectPoint { get; set; }
}
