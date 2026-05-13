using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class RecipeParamItemDto
{
    public int RecipeParamItemId { get; set; }

    public int RecipeModelType { get; set; }

    public int RecipeModelId { get; set; }

    public int ParamId { get; set; }

    public string ParamName { get; set; }

    public int TagId { get; set; }

    public string TagName { get; set; }

    public string ParamValue { get; set; }
}
