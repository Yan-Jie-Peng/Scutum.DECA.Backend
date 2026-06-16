namespace Scutum.Data.Dtos;

/// <summary>
/// 控制计划项-缺陷关联 DTO
/// </summary>
public class ControlPlanDefectDto
{
    /// <summary>
    /// 主键
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 缺陷 ID
    /// </summary>
    public int DefectId { get; set; }

    /// <summary>
    /// 缺陷编号
    /// </summary>
    public string DefectCode { get; set; }

    /// <summary>
    /// 缺陷名称
    /// </summary>
    public string DefectName { get; set; }

    /// <summary>
    /// 控制计划项 ID
    /// </summary>
    public int ControlPlanItemId { get; set; }

    /// <summary>
    /// 缺陷严重度：DefectSeverity 枚举
    /// </summary>
    public int DefectSeverity { get; set; }
}
