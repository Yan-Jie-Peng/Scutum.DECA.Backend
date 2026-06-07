namespace Scutum.Data.Dtos;

/// <summary>
/// 质检规程-检测项目 DTO
/// </summary>
public class SipInspItemDto
{
    public int SipInspItemId { get; set; }

    public int SipId { get; set; }

    /// <summary>
    /// 检测项类型：InspItemType 枚举
    /// </summary>
    public int InspItemType { get; set; }

    public int InspItemSn { get; set; }

    public string InspItemName { get; set; }

    /// <summary>
    /// 值类型：InspValueType 枚举
    /// </summary>
    public int ValueType { get; set; }

    public int ValuePrecision { get; set; }

    public string ValueDefault { get; set; }

    public string Specification { get; set; }

    public string MeasurementDevice { get; set; }

    public string NominalValue { get; set; }

    public string LslValue { get; set; }

    public string UslValue { get; set; }

    public decimal AqlValue { get; set; }

    public int AcceptPoint { get; set; }

    public int RejectPoint { get; set; }

    public string InspMethodDesc { get; set; }

    public bool IsSpcItem { get; set; }

    public string Memo { get; set; }
}
