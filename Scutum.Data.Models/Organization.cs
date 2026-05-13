using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Organization
{
    public int OrgId { get; set; }

    /// <summary>
    /// Enum:Individual,Enterprise
    /// </summary>
    public int OrgType { get; set; }

    public string OrgCode { get; set; }

    public string OrgName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Department> Department { get; set; } = new List<Department>();
}
