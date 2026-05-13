using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyPriceDto
{
    public int EnergyPriceId { get; set; }

    public int EnergyId { get; set; }

    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public int SupplierId { get; set; }

    public string SupplierCode { get; set; }

    public string SupplierName { get; set; }

    public int EnergyPricePropId { get; set; }

    public decimal Price { get; set; }

    public string Memo { get; set; }
}
