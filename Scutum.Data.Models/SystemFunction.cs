using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SystemFunction
{
    public int SystemFunctionId { get; set; }

    public int SystemModuleId { get; set; }

    public string SystemFunctionCode { get; set; }

    public string SystemFunctionName { get; set; }

    public string Description { get; set; }

    public virtual ICollection<NavItem> NavItem { get; set; } = new List<NavItem>();

    public virtual SystemModule SystemModule { get; set; }

    public virtual ICollection<SystemRight> SystemRight { get; set; } = new List<SystemRight>();
}
