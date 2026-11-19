using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Department
{
    public int DeptId { get; set; }

    public string DeptCode { get; set; }

    public string DeptName { get; set; }

    public int ParentId { get; set; }

    public string Memo { get; set; }

    public string ErpInnerUser { get; set; }

    public virtual ICollection<Eq> Eq { get; set; } = new List<Eq>();

    public virtual ICollection<DeptArea> DeptArea { get; set; } = new List<DeptArea>();

    public virtual ICollection<DeptEmp> DeptEmp { get; set; } = new List<DeptEmp>();

    public virtual ICollection<MfgOrder> MfgOrder { get; set; } = new List<MfgOrder>();
    public virtual ICollection<User> User { get; set; } = new List<User>();

    public virtual ICollection<WorkingCalendar> WorkingCalendar { get; set; } = new List<WorkingCalendar>();
}
