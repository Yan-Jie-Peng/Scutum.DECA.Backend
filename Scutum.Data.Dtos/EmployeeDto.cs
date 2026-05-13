using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EmployeeDto
{
    public int EmplId { get; set; }

    public int DeptId { get; set; }

    public string EmplCode { get; set; }

    public string EmplName { get; set; }

    public string Memo { get; set; }
}
