namespace Scutum.Data.Dtos;

/// <summary>
/// 质检规程-检测项目 DTO
/// </summary>
public class SipInspItemDto
{
    /// <summary>
    /// 检测项目 ID
    /// </summary>
    public int SipInspItemId { get; set; }

    /// <summary>
    /// 质检规程 ID
    /// </summary>
    public int SipId { get; set; }

    /// <summary>
    /// 检测项类型：InspItemType 枚举
    /// </summary>
    public int InspItemType { get; set; }

    /// <summary>
    /// 检测项序号
    /// </summary>
    public int InspItemSn { get; set; }

    /// <summary>
    /// 检测项名称
    /// </summary>
    public string InspItemName { get; set; }

    /// <summary>
    /// 值类型：InspValueType 枚举
    /// </summary>
    public int ValueType { get; set; }

    /// <summary>
    /// 值精度
    /// </summary>
    public int ValuePrecision { get; set; }

    /// <summary>
    /// 默认值
    /// </summary>
    public string ValueDefault { get; set; }

    /// <summary>
    /// 规格说明
    /// </summary>
    public string Specification { get; set; }

    /// <summary>
    /// 测量设备
    /// </summary>
    public string MeasurementDevice { get; set; }

    /// <summary>
    /// 标称值
    /// </summary>
    public string NominalValue { get; set; }

    /// <summary>
    /// 下限值（LSL）
    /// </summary>
    public string LslValue { get; set; }

    /// <summary>
    /// 上限值（USL）
    /// </summary>
    public string UslValue { get; set; }

    /// <summary>
    /// 单位符号
    /// </summary>
    public string UnitSymbol { get; set; }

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

    /// <summary>
    /// 检验方法描述
    /// </summary>
    public string InspMethodDesc { get; set; }

    /// <summary>
    /// 是否为 SPC 检测项
    /// </summary>
    public bool IsSpcItem { get; set; }

    public bool IsKey { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
