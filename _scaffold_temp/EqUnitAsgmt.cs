using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EqUnitAsgmt
{
    public int Id { get; set; }

    public int EqId { get; set; }

    public int WorkUnitId { get; set; }

    public bool IsHost { get; set; }

    public virtual Eq Eq { get; set; }

    public virtual WorkUnit WorkUnit { get; set; }
}
