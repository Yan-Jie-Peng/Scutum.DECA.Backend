namespace Scutum.Data.Dtos;

/// <summary>
/// 检测项目-不良原因关联 DTO
/// </summary>
public class InspItemDefectDto
{
    public int Id { get; set; }

    public int InspItemId { get; set; }

    public int InspDefectId { get; set; }
}
