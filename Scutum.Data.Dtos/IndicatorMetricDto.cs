using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class IndicatorMetricDto
{
    public int IndicatorMetricId { get; set; }

    public int MetricId { get; set; }

    public int IndicatorId { get; set; }

    public int StatsMethod { get; set; }

    public string StatsCaliber { get; set; }

    public decimal StatsWeight { get; set; }

    public virtual IndicatorDto Indicator { get; set; }

    public virtual MetricDto Metric { get; set; }
}
