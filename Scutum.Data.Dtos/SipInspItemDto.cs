namespace Scutum.Data.Dtos;

/// <summary>
/// 质检规程-检测项目 DTO
/// </summary>
public class SipInspItemDto
{
    public int SipInspItemId { get; set; }

    public int SipId { get; set; }

    public int InspItemId { get; set; }

    public string InspItemCode { get; set; }

    public string InspItemName { get; set; }
    public int ValueType { get; set; }
    public int ValuePrecision { get; set; }
    public string ValueDefault { get; set; }

    public int InspItemSn { get; set; }

    public string NominalValue { get; set; }

    public string LslValue { get; set; }

    public string UslValue { get; set; }

    public int InspLevel { get; set; }

    public decimal AqlValue { get; set; }

    public int AcceptPoint { get; set; }

    public int RejectPoint { get; set; }

    public string InspMethodDesc { get; set; }

    public string Memo { get; set; }
    public bool IsSpcItem { get; set; }
}
