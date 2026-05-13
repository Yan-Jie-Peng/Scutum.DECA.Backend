using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 质检单-检测项目结果 DTO
/// </summary>
public class InspOrderItemDto
{
    public int InspOrderItemId { get; set; }

    public int InspOrderId { get; set; }

    public int InspItemId { get; set; }

    public string InspItemCode { get; set; }

    public string InspItemName { get; set; }

    public string InspItemValue { get; set; }

    /// <summary>
    /// 0未检，1合格，-1不合格
    /// </summary>
    public int InspResult { get; set; }

    /// <summary>
    /// 不合格时的不良原因及数量
    /// </summary>
    public List<InspOrderDefectDto> InspOrderDefect { get; set; } = new List<InspOrderDefectDto>();
}
