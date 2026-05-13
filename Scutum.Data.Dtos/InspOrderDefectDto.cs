namespace Scutum.Data.Dtos;

/// <summary>
/// 质检单-不合格项不良原因及数量 DTO
/// </summary>
public class InspOrderDefectDto
{
    public int InspOrderDefectId { get; set; }

    public int InspOrderItemId { get; set; }

    public int InspDefectId { get; set; }

    public string InspDefectCode { get; set; }

    public string InspDefectName { get; set; }

    public decimal InspDefectQty { get; set; }
}
