using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 时间
/// </summary>
public partial class Dimension
{
    public int DimensionId { get; set; }

    public string DimensionName { get; set; }

    public virtual ICollection<Caliber> Caliber { get; set; } = new List<Caliber>();

    public virtual ICollection<Granularity> Granularity { get; set; } = new List<Granularity>();

    public virtual ICollection<IndicatorDim> IndicatorDim { get; set; } = new List<IndicatorDim>();

    public virtual ICollection<MetricDim> MetricDim { get; set; } = new List<MetricDim>();
}
