using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkUnit
{
    public int WorkUnitId { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkUnitCode { get; set; }

    public string WorkUnitName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EqUnitAsgmt> EqUnitAsgmt { get; set; } = new List<EqUnitAsgmt>();

    public virtual ICollection<RecipeUnitProcedure> RecipeUnitProcedure { get; set; } = new List<RecipeUnitProcedure>();

    public virtual ICollection<RoutingUnitAsgmt> RoutingUnitAsgmt { get; set; } = new List<RoutingUnitAsgmt>();

    public virtual ICollection<UnitProcedure> UnitProcedure { get; set; } = new List<UnitProcedure>();

    public virtual WorkCenter WorkCenter { get; set; }
}
