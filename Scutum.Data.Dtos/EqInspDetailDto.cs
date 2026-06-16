namespace Scutum.Data.Dtos;

/// <summary>
/// 设备点检单明细
/// </summary>
public class EqInspDetailDto
{
    /// <summary>
    /// 点检明细标识
    /// </summary>
    public int EqInspDetailId { get; set; }

    /// <summary>
    /// 点检单标识
    /// </summary>
    public int EqInspOrderId { get; set; }

    /// <summary>
    /// 点检项标识
    /// </summary>
    public int EqInspItemId { get; set; }

    /// <summary>
    /// 点检项序号
    /// </summary>
    public int EqInspItemSn { get; set; }

    /// <summary>
    /// 点检项名称
    /// </summary>
    public string EqInspItemName { get; set; }

    /// <summary>
    /// 值类型
    /// </summary>
    public int ValueType { get; set; }

    /// <summary>
    /// 值精度
    /// </summary>
    public int ValuePrecision { get; set; }

    /// <summary>
    /// 标准值
    /// </summary>
    public string NominalValue { get; set; }

    /// <summary>
    /// 下限值
    /// </summary>
    public string LslValue { get; set; }

    /// <summary>
    /// 上限值
    /// </summary>
    public string UslValue { get; set; }

    /// <summary>
    /// 是否必填
    /// </summary>
    public bool IsRequired { get; set; }

    /// <summary>
    /// 点检实测值
    /// </summary>
    public string EqInspValue { get; set; }

    /// <summary>
    /// 点检结果
    /// </summary>
    public int EqInspResult { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Remark { get; set; }
}
