using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class SupplierDto
{
    public int SupplierId { get; set; }

    public string SupplierCode { get; set; }

    public string SupplierName { get; set; }

    public string SupplierShortName { get; set; }

    public int SupplierType { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EnergyPriceDto> EnergyPrice { get; set; } = new List<EnergyPriceDto>();
}
