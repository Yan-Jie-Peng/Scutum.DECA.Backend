using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class UnitProcedure
{
    public int UnitProcedureId { get; set; }

    public int WorkUnitId { get; set; }

    public string UnitProcedureName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<RecipeUnitProcedure> RecipeUnitProcedure { get; set; } = new List<RecipeUnitProcedure>();

    public virtual WorkUnit WorkUnit { get; set; }
}
