using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class GranularityDto
{
    public int GranularityId { get; set; }

    public int DimensionId { get; set; }

    public string GranularityName { get; set; }

    public virtual DimensionDto Dimension { get; set; }

    public virtual ICollection<IndicatorDimDto> IndicatorDim { get; set; } = new List<IndicatorDimDto>();

    public virtual ICollection<MetricDimDto> MetricDim { get; set; } = new List<MetricDimDto>();
}
