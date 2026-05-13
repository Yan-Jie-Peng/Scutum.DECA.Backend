using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 能源计费时段
/// </summary>
public partial class EnergyPricePeriod
{
    public int EnergyPricePeriodId { get; set; }

    public int EnergyPricePropId { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public virtual EnergyPriceProp EnergyPriceProp { get; set; }
}
