using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class TuningProduct
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public int TuningOrderId { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual TuningOrder TuningOrder { get; set; }
}
