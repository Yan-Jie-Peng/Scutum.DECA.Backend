using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// Process Tooling Assignment加工工具指定
/// </summary>
public partial class RoutingToolingAsgmt
{
    public int Id { get; set; }

    public int StepId { get; set; }

    public int ToolingTypeId { get; set; }

    public int ToolingId { get; set; }

    public virtual OperationStep Step { get; set; }

    public virtual Tooling Tooling { get; set; }

    public virtual ToolingType ToolingType { get; set; }
}
