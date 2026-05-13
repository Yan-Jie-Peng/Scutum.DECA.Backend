using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class RoutingInputAsgmt
{
    public int Id { get; set; }

    public int StepId { get; set; }

    public int MaterialId { get; set; }

    public decimal NQuantity { get; set; }

    public decimal DQuantity { get; set; }

    public virtual Inventory Material { get; set; }

    public virtual OperationStep Step { get; set; }
}
