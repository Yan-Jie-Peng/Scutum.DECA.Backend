namespace Scutum.Data.Dtos;

/// <summary>
/// 部门员工关联
/// </summary>
public partial class DeptEmpDto
{
    /// <summary>
    /// 主键
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 部门Id
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 人员Id
    /// </summary>
    public int EmplId { get; set; }

    /// <summary>
    /// 人员工号
    /// </summary>
    public string EmplCode { get; set; }

    /// <summary>
    /// 人员姓名
    /// </summary>
    public string EmplName { get; set; }

    /// <summary>
    /// 是否主管
    /// </summary>
    public bool IsSupervisor { get; set; }
}
