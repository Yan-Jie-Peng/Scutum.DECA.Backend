using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 工步
/// </summary>
public partial class OperationStep
{
    public int StepId { get; set; }

    public int OperationId { get; set; }

    public string StepName { get; set; }

    public int StepSn { get; set; }

    public string Memo { get; set; }

    public virtual RoutingOperation Operation { get; set; }

    public virtual ICollection<RoutingCheckpointAsgmt> RoutingCheckpointAsgmt { get; set; } = new List<RoutingCheckpointAsgmt>();

    public virtual ICollection<RoutingInputAsgmt> RoutingInputAsgmt { get; set; } = new List<RoutingInputAsgmt>();

    public virtual ICollection<RoutingToolingAsgmt> RoutingToolingAsgmt { get; set; } = new List<RoutingToolingAsgmt>();

    public virtual ICollection<RoutingUnitAsgmt> RoutingUnitAsgmt { get; set; } = new List<RoutingUnitAsgmt>();

    public virtual ICollection<WorkInstruction> WorkInstruction { get; set; } = new List<WorkInstruction>();
}
