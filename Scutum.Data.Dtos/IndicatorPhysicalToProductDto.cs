using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class IndicatorPhysicalToProductDto
{
    public int IndicatorPhysicalToProductId { get; set; }

    public int IndicatorId { get; set; }

    public string IndicatorName { get; set; }

    public int PhysicalModelType { get; set; }

    public int PhysicalModelId { get; set; }

    public string PhysicalModelName { get; set; }

    public decimal LowestThreshold { get; set; }

    public decimal HighestThreshold { get; set; }

    public virtual IndicatorDto Indicator { get; set; }

    public int ProductId { get; set; }

    public string ProductName { get; set; }

    public virtual InventoryDto Product { get; set; }
}
