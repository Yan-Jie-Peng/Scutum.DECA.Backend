using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ProdPlanOutput
{
    public int ProdPlanOutputId { get; set; }

    public int ProdPlanId { get; set; }

    public int WorkOrderId { get; set; }

    public virtual ProdPlan ProdPlan { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
