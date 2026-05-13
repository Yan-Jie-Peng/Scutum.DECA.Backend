namespace Scutum.Data.Dtos;

/// <summary>
/// 质检单属性项 DTO
/// </summary>
public class InspOrderPropItemDto
{
    public int InspOrderPropItemId { get; set; }

    public int InspOrderId { get; set; }

    public int PropId { get; set; }

    public string PropCode { get; set; }

    public string PropName { get; set; }

    public string PropValue { get; set; }
}
