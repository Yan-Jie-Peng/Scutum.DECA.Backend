using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工作单元指定，Std不指定，Detail指定具体的Center下的
/// </summary>
public partial class RoutingUnitAsgmtDto
{
    public int Id { get; set; }

    public int WorkUnitId { get; set; }

    public int StepId { get; set; }

    public string WorkUnitName { get; set; }
}
