namespace Scutum.Data.Dtos;

/// <summary>
/// 设备故障类型
/// </summary>
public class EqFailureDto
{
    /// <summary>
    /// 设备故障标识
    /// </summary>
    public int EqFailureId { get; set; }

    /// <summary>
    /// 设备分类标识
    /// </summary>
    public int EqClassId { get; set; }

    /// <summary>
    /// 设备分类编码
    /// </summary>
    public string EqClassCode { get; set; }

    /// <summary>
    /// 设备分类名称
    /// </summary>
    public string EqClassName { get; set; }

    /// <summary>
    /// 故障编码
    /// </summary>
    public string EqFailureCode { get; set; }

    /// <summary>
    /// 故障名称
    /// </summary>
    public string EqFailureName { get; set; }

    /// <summary>
    /// 故障严重等级
    /// </summary>
    public int EqFailureSeverity { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
