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

    public virtual ICollection<MfgOrder> MfgOrder { get; set; } = new List<MfgOrder>();
}
