using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RoutingOpNode
{
    public int Id { get; set; }

    public int CurrentOpId { get; set; }

    public int ParentOpId { get; set; }

    public virtual RoutingOperation CurrentOp { get; set; }

    public virtual RoutingOperation ParentOp { get; set; }
}
