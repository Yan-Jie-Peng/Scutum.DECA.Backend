using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class RecipeUnitProcedureDto
{
    public int RecipeUnitProcedureId { get; set; }

    public int RecipeProcedureId { get; set; }

    public int UnitProcedureId { get; set; }

    public string UnitProcedureName { get; set; }

    public int WorkUnitId { get; set; }

    public string WorkUnitCode { get; set; }

    public string WorkUnitName { get; set; }
}
