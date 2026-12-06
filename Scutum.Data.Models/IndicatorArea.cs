using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 指标适用区域
/// </summary>
public partial class IndicatorArea
{
    public int Id { get; set; }

    public int IndicatorId { get; set; }

    public int AreaId { get; set; }

    public virtual Area Area { get; set; }

    public virtual Indicator Indicator { get; set; }
}
