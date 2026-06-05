using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 工作中心指定，Std可以多个，Detail只可以一个
/// </summary>
public partial class RoutingCenterAsgmt
{
    public int Id { get; set; }

    public int WorkCenterId { get; set; }

    public int OperationId { get; set; }

    public virtual RoutingOperation Operation { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }
}
