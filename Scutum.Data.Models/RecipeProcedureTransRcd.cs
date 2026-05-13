using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RecipeProcedureTransRcd
{
    public int Id { get; set; }

    public int RecipeProcedureId { get; set; }

    public int RecipeStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual RecipeProcedure RecipeProcedure { get; set; }
}
