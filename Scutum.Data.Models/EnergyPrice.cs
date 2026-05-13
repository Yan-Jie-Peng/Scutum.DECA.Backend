using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EnergyPrice
{
    public int EnergyPriceId { get; set; }

    public int EnergyId { get; set; }

    public int SupplierId { get; set; }

    public int EnergyPricePropId { get; set; }

    public decimal Price { get; set; }

    public string Memo { get; set; }

    public virtual Energy Energy { get; set; }

    public virtual EnergyPriceProp EnergyPriceProp { get; set; }

    public virtual Supplier Supplier { get; set; }
}
