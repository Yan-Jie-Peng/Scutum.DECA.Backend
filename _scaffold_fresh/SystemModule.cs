using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SystemModule
{
    public int SystemModuleId { get; set; }

    public string SystemModuleCode { get; set; }

    public string SystemModuleName { get; set; }

    public string Description { get; set; }

    public virtual ICollection<Indicator> Indicator { get; set; } = new List<Indicator>();

    public virtual ICollection<NavItem> NavItem { get; set; } = new List<NavItem>();

    public virtual ICollection<SystemFunction> SystemFunction { get; set; } = new List<SystemFunction>();
}
