using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DepartmentDto
{
    public int DeptId { get; set; }

    public int OrgId { get; set; }

    public int ParentDeptId { get; set; }

    public string DeptCode { get; set; }

    public string DeptName { get; set; }

    public string Memo { get; set; }
}
