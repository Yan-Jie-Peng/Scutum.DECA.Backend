using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RoutingCheckpointAsgmt
{
    public int Id { get; set; }

    public int StepId { get; set; }

    public int SipId { get; set; }

    public virtual Sip Sip { get; set; }

    public virtual OperationStep Step { get; set; }
}
