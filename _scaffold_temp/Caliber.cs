using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 统计口径
/// </summary>
public partial class Caliber
{
    public int CaliberId { get; set; }

    public int DimensionId { get; set; }

    public string CaliberName { get; set; }

    public virtual Dimension Dimension { get; set; }

    public virtual ICollection<IndicatorDim> IndicatorDim { get; set; } = new List<IndicatorDim>();
}
