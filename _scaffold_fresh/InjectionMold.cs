using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InjectionMold
{
    public int InjectionMoldId { get; set; }

    public int ToolingId { get; set; }

    public int CavityQty { get; set; }

    public int UsefulCavityQty { get; set; }

    public virtual Tooling Tooling { get; set; }
}
