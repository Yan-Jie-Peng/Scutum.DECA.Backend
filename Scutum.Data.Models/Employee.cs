using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Employee
{
    public int EmplId { get; set; }

    public int DeptId { get; set; }

    public string EmplCode { get; set; }

    public string EmplName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<DepartmentSupervisor> DepartmentSupervisor { get; set; } = new List<DepartmentSupervisor>();

    public virtual Department Dept { get; set; }

    public virtual ICollection<EmployeeUser> EmployeeUser { get; set; } = new List<EmployeeUser>();
}
