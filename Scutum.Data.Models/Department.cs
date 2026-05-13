using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Department
{
    public int DeptId { get; set; }

    public int OrgId { get; set; }

    public int ParentDeptId { get; set; }

    public string DeptCode { get; set; }

    public string DeptName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<DepartmentSupervisor> DepartmentSupervisor { get; set; } = new List<DepartmentSupervisor>();

    public virtual ICollection<Employee> Employee { get; set; } = new List<Employee>();

    public virtual Organization Org { get; set; }
}
