using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RecipeUnitProcedure
{
    public int RecipeUnitProcedureId { get; set; }

    public int RecipeProcedureId { get; set; }

    public int UnitProcedureId { get; set; }

    public int WorkUnitId { get; set; }

    public virtual RecipeProcedure RecipeProcedure { get; set; }

    public virtual UnitProcedure UnitProcedure { get; set; }

    public virtual WorkUnit WorkUnit { get; set; }
}
