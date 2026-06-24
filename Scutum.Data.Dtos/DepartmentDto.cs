using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 部门
/// </summary>
public partial class DepartmentDto
{
    /// <summary>
    /// 部门Id
    /// </summary>
    public int DeptId { get; set; }

    /// <summary>
    /// 部门编码
    /// </summary>
    public string DeptCode { get; set; }

    /// <summary>
    /// 部门名称
    /// </summary>
    public string DeptName { get; set; }

    /// <summary>
    /// 上级部门Id
    /// </summary>
    public int ParentId { get; set; }

    /// <summary>
    /// 上级部门名称
    /// </summary>
    public string ParentName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
