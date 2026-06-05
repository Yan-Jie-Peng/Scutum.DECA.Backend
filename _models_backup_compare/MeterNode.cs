using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MeterNode
{
    public int Id { get; set; }

    public int CurrentMeterId { get; set; }

    public int ParentMeterId { get; set; }

    public virtual Meter CurrentMeter { get; set; }

    public virtual Meter ParentMeter { get; set; }
}
