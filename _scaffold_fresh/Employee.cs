using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Employee
{
    public int EmplId { get; set; }

    public string EmplCode { get; set; }

    public string EmplName { get; set; }

    /// <summary>
    /// 在职Active​；试用Probation​；离职Terminated
    /// </summary>
    public int EmpStatus { get; set; }

    /// <summary>
    /// 正式​Regular​；劳务派遣​Dispatched；实习生​Intern；外包​Outsourced​；
    /// </summary>
    public int EmpContractType { get; set; }

    public int? EmpUserId { get; set; }

    public DateTime? TerminatedAt { get; set; }

    public string Memo { get; set; }

    public virtual User EmpUser { get; set; }

    public virtual ICollection<WorkGroupLabor> WorkGroupLabor { get; set; } = new List<WorkGroupLabor>();
}
