using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 检测项目 DTO
/// </summary>
public class InspItemDto
{
    public int InspItemId { get; set; }

    /// <summary>
    /// 检测项类型：InspItemType 枚举
    /// </summary>
    public int InspItemType { get; set; }

    public int ValueType { get; set; }

    public int ValuePrecision { get; set; }

    public string ValueDefault { get; set; }

    public string InspItemCode { get; set; }

    public string InspItemName { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    /// <summary>
    /// 关联的不良原因集合（检测项目可定义多个不良原因）
    /// </summary>
    public List<InspDefectDto> InspItemDefect { get; set; } = new List<InspDefectDto>();
}
