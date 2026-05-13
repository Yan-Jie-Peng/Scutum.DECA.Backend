using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ProdPlan
{
    public int ProdPlanId { get; set; }

    public string ProdPlanNo { get; set; }

    public DateOnly ProdPlanDate { get; set; }

    public string Memo { get; set; }

    public int LastUpdatedBy { get; set; }

    public DateTime LastUpdatedDateTime { get; set; }

    public virtual ICollection<ApsFactorItem> ApsFactorItem { get; set; } = new List<ApsFactorItem>();

    public virtual ICollection<ProdPlanInput> ProdPlanInput { get; set; } = new List<ProdPlanInput>();

    public virtual ICollection<ProdPlanOutput> ProdPlanOutput { get; set; } = new List<ProdPlanOutput>();
}
