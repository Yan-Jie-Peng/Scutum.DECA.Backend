using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SystemRight
{
    public int SystemRightId { get; set; }

    public int SystemFunctionId { get; set; }

    public string SystemRightCode { get; set; }

    public string SystemRightName { get; set; }

    public string Description { get; set; }

    public virtual ICollection<Acl> Acl { get; set; } = new List<Acl>();

    public virtual SystemFunction SystemFunction { get; set; }
}
