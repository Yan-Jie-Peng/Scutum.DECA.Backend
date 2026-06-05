using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 工作单元指定，Std不指定，Detail指定具体的Center下的
/// </summary>
public partial class RoutingUnitAsgmt
{
    public int Id { get; set; }

    public int WorkUnitId { get; set; }

    public int StepId { get; set; }

    public virtual OperationStep Step { get; set; }

    public virtual WorkUnit WorkUnit { get; set; }
}
