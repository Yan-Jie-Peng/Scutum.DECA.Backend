using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MetricDimDto
{
    public int MetricDimId { get; set; }

    public int MetricId { get; set; }

    public int DimensionId { get; set; }

    public int GranularityId { get; set; }

    public virtual DimensionDto Dimension { get; set; }

    public virtual GranularityDto Granularity { get; set; }

    public virtual MetricDto Metric { get; set; }
}
