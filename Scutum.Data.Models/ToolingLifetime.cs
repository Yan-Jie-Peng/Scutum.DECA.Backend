using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ToolingLifetime
{
    public int ToolingLifetimeId { get; set; }

    public int ToolingId { get; set; }

    public int StandardWorkTimes { get; set; }

    public int CurrentWorkTimes { get; set; }

    public virtual Tooling Tooling { get; set; }
}
