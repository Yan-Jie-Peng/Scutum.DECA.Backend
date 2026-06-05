using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RecipeProcedure
{
    public int RecipeProcedureId { get; set; }

    public int ProcedureId { get; set; }

    public int ProductId { get; set; }

    public int WorkCenterId { get; set; }

    public string RecipeName { get; set; }

    /// <summary>
    /// 设计Design-审核Review-发布Release-验证Validation-废止Obsolete
    /// </summary>
    public int RecipeStatus { get; set; }

    public string RecipeVersion { get; set; }

    public virtual Procedure Procedure { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual ICollection<RecipeProcedureTransRcd> RecipeProcedureTransRcd { get; set; } = new List<RecipeProcedureTransRcd>();

    public virtual ICollection<RecipeUnitProcedure> RecipeUnitProcedure { get; set; } = new List<RecipeUnitProcedure>();

    public virtual WorkCenter WorkCenter { get; set; }
}
