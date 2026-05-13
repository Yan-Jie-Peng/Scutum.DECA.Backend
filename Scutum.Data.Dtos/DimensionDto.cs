using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DimensionDto
{
    public int DimensionId { get; set; }

    public string DimensionName { get; set; }

    public virtual ICollection<GranularityDto> Granularity { get; set; } = new List<GranularityDto>();

    public virtual ICollection<IndicatorDimDto> IndicatorDim { get; set; } = new List<IndicatorDimDto>();

    public virtual ICollection<MetricDimDto> MetricDim { get; set; } = new List<MetricDimDto>();
}
