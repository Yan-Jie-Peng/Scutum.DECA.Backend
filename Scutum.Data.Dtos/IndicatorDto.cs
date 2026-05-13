using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class IndicatorDto
{
    public int IndicatorId { get; set; }

    public int SystemModuleId { get; set; }

    public string SystemModuleCode { get; set; }

    public string SystemModuleName { get; set; }

    public string IndicatorName { get; set; }

    public int StatsDataType { get; set; }

    public virtual ICollection<IndicatorDimDto> IndicatorDim { get; set; } = new List<IndicatorDimDto>();

    public virtual ICollection<IndicatorMetricDto> IndicatorMetric { get; set; } = new List<IndicatorMetricDto>();

    public virtual ICollection<IndicatorPhysicalDto> IndicatorPhysical { get; set; } = new List<IndicatorPhysicalDto>();

    public virtual ICollection<IndicatorPhysicalToProductDto> IndicatorPhysicalToProduct { get; set; } = new List<IndicatorPhysicalToProductDto>();
}
