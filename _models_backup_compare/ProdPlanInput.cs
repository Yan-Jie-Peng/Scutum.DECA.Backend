using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ProdPlanInput
{
    public int ProdPlanInputId { get; set; }

    public int ProdPlanId { get; set; }

    public int MfgOrderId { get; set; }

    public int Priority { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual ProdPlan ProdPlan { get; set; }
}
