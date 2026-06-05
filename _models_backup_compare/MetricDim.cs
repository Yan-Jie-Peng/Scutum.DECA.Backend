using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 度量的维度及粒度
/// </summary>
public partial class MetricDim
{
    public int MetricDimId { get; set; }

    public int MetricId { get; set; }

    public int DimensionId { get; set; }

    public int GranularityId { get; set; }

    public virtual Dimension Dimension { get; set; }

    public virtual Granularity Granularity { get; set; }

    public virtual Metric Metric { get; set; }
}
