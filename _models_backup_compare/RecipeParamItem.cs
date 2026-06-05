using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RecipeParamItem
{
    public int RecipeParamItemId { get; set; }

    /// <summary>
    /// Recipe Procedure/Recipe Unit Procedure/Recipe Operation/Recipe Phase
    /// </summary>
    public int RecipeModelType { get; set; }

    /// <summary>
    /// Equipment Unit/Equipment Module/Control Module
    /// </summary>
    public int RecipeModelId { get; set; }

    public int ParamId { get; set; }

    public int TagId { get; set; }

    public string ParamValue { get; set; }

    public virtual Param Param { get; set; }

    public virtual Tag Tag { get; set; }
}
