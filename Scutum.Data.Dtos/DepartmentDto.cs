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

    /// <summary>
    /// ERP内置账号
    /// </summary>
    public string ErpInnerUser { get; set; }

    /// <summary>
    /// 关联车间
    /// </summary>
    public IList<DeptAreaDto> DeptArea { get; set; } = new List<DeptAreaDto>();

    /// <summary>
    /// 关联人员
    /// </summary>
    public IList<DeptEmpDto> DeptEmp { get; set; } = new List<DeptEmpDto>();
}
