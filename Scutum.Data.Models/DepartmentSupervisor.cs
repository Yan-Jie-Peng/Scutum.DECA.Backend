using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class DepartmentSupervisor
{
    public int DeptSupervisorId { get; set; }

    public int DeptId { get; set; }

    public int EmplId { get; set; }

    public virtual Department Dept { get; set; }

    public virtual Employee Empl { get; set; }
}
