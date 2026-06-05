using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 电（尖峰谷平），蒸汽（一次、二次），水(自来水一次、软水二次、纯水二次)
/// </summary>
public partial class EnergyPriceProp
{
    public int EnergyPricePropId { get; set; }

    public int EnergyId { get; set; }

    public string EnergyPricePropName { get; set; }

    public bool HasPricePeriod { get; set; }

    public string Description { get; set; }

    public virtual Energy Energy { get; set; }

    public virtual ICollection<EnergyPrice> EnergyPrice { get; set; } = new List<EnergyPrice>();

    public virtual ICollection<EnergyPricePeriod> EnergyPricePeriod { get; set; } = new List<EnergyPricePeriod>();
}
