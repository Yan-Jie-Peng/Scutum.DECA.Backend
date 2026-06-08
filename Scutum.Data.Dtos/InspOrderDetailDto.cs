namespace Scutum.Data.Dtos;

/// <summary>
/// 检验单明细 DTO
/// </summary>
public class InspOrderDetailDto
{
    public int InspOrderDetailId { get; set; }

    public int InspOrderId { get; set; }

    /// <summary>
    /// 检测序号
    /// </summary>
    public int InspSn { get; set; }

    /// <summary>
    /// 序列号
    /// </summary>
    public string InventorySn { get; set; }

    public int SipInspItemId { get; set; }

    public int InspItemType { get; set; }

    public string InspItemName { get; set; }

    public int ValueType { get; set; }

    public string InspItemValue { get; set; }

    /// <summary>
    /// 检验结果：InspResult 枚举
    /// </summary>
    public int InspResult { get; set; }
}
