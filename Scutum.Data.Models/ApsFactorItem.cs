using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ApsFactorItem
{
    public int ApsFactorItemId { get; set; }

    public int ProductionPlanId { get; set; }

    public int Priority { get; set; }

    public int ApsFactor { get; set; }

    public virtual ProdPlan ProductionPlan { get; set; }
}
