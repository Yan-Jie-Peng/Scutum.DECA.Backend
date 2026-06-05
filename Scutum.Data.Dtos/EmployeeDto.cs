using System;

namespace Scutum.Data.Dtos;

public partial class EmployeeDto
{
    public int EmplId { get; set; }

    public string EmplCode { get; set; }

    public string EmplName { get; set; }

    public int EmpStatus { get; set; }

    public int EmpContractType { get; set; }

    public int? EmpUserId { get; set; }

    public DateTime? TerminatedAt { get; set; }

    public string Memo { get; set; }

    public string UserCode { get; set; }

    public string UserName { get; set; }
}
