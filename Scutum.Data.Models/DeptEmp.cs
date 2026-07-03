using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 部门员工表
/// </summary>
public partial class DeptEmp
{
    public int Id { get; set; }

    public int DeptId { get; set; }

    public int EmplId { get; set; }

    /// <summary>
    /// 是否主管
    /// </summary>
    public bool IsSupervisor { get; set; }

    public virtual Department Dept { get; set; }

    public virtual Employee Empl { get; set; }
}
