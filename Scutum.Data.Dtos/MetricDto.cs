using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MetricDto
{
    public int MetricId { get; set; }

    public string MetricName { get; set; }

    public int StatsDataType { get; set; }

    public virtual ICollection<IndicatorMetricDto> IndicatorMetric { get; set; } = new List<IndicatorMetricDto>();

    public virtual ICollection<MetricDimDto> MetricDim { get; set; } = new List<MetricDimDto>();
}
