using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EqClass
{
    public int EqClassId { get; set; }

    public string EqClassCode { get; set; }

    public string EqClassName { get; set; }

    public int ParentId { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Eq> Eq { get; set; } = new List<Eq>();
}
