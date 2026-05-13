using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class IndicatorPhysicalDto
{
    public int IndicatorPhysicalId { get; set; }

    public int IndicatorId { get; set; }

    public string IndicatorName { get; set; }

    public int PhysicalModelType { get; set; }

    public int PhysicalModelId { get; set; }

    public string PhysicalModelName { get; set; }

    public decimal LowestThreshold { get; set; }

    public decimal HighestThreshold { get; set; }

    public virtual IndicatorDto Indicator { get; set; }
}
