using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class BomOutput
{
    public int BomOutputId { get; set; }

    public int BomId { get; set; }

    public int ProductId { get; set; }

    /// <summary>
    /// Byproduct副产品/Coproduct联产品
    /// </summary>
    public int ProductType { get; set; }

    public decimal NQuantity { get; set; }

    public decimal DQuantity { get; set; }

    public string Memo { get; set; }

    public virtual Bom Bom { get; set; }

    public virtual Inventory Product { get; set; }
}
