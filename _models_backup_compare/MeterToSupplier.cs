using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MeterToSupplier
{
    public int Id { get; set; }

    public int MeterId { get; set; }

    public int SupplierId { get; set; }

    public virtual Meter Meter { get; set; }

    public virtual Supplier Supplier { get; set; }
}
