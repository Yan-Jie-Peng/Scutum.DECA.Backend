namespace Scutum.Data.Dtos;

/// <summary>
/// 检验单明细 DTO
/// </summary>
public class InspOrderDetailDto
{
    /// <summary>
    /// 检验明细标识
    /// </summary>
    public int InspOrderDetailId { get; set; }

    /// <summary>
    /// 检验单标识
    /// </summary>
    public int InspOrderId { get; set; }

    /// <summary>
    /// 检测序号
    /// </summary>
    public int InspSn { get; set; }

    /// <summary>
    /// 序列号
    /// </summary>
    public string InventorySn { get; set; }

    /// <summary>
    /// 检验规程项标识
    /// </summary>
    public int SipInspItemId { get; set; }

    /// <summary>
    /// 检验项类型
    /// </summary>
    public int InspItemType { get; set; }

    /// <summary>
    /// 检验项名称
    /// </summary>
    public string InspItemName { get; set; }

    /// <summary>
    /// 值类型
    /// </summary>
    public int ValueType { get; set; }

    /// <summary>
    /// 检验项实测值
    /// </summary>
    public string InspItemValue { get; set; }

    /// <summary>
    /// 检验结果：InspResult 枚举
    /// </summary>
    public int InspResult { get; set; }
}
