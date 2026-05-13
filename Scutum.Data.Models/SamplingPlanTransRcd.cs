using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SamplingPlanTransRcd
{
    public int Id { get; set; }

    public int SamplingPlanId { get; set; }

    public int SamplingPlanStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual SamplingPlan SamplingPlan { get; set; }
}
