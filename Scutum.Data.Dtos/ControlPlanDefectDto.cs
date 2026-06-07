namespace Scutum.Data.Dtos;

/// <summary>
/// 控制计划项-缺陷关联 DTO
/// </summary>
public class ControlPlanDefectDto
{
    public int Id { get; set; }

    public int DefectId { get; set; }

    public string DefectCode { get; set; }

    public string DefectName { get; set; }

    public int ControlPlanItemId { get; set; }

    /// <summary>
    /// 缺陷严重度：DefectSeverity 枚举
    /// </summary>
    public int DefectSeverity { get; set; }
}
