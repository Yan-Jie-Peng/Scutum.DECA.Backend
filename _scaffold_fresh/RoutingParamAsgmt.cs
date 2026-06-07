using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RoutingParamAsgmt
{
    public int Id { get; set; }

    public int ParamId { get; set; }

    public string ParamValue { get; set; }

    public int OperationId { get; set; }

    public virtual RoutingOperation Operation { get; set; }

    public virtual Param Param { get; set; }
}
