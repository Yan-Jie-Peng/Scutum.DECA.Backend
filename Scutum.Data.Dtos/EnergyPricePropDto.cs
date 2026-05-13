using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyPricePropDto
{
    public int EnergyPricePropId { get; set; }

    public int EnergyId { get; set; }

    public string EnergyCode { get; set; }

    public string EnergyName { get; set; }

    public bool HasPricePeriod { get; set; }

    public string EnergyPricePropName { get; set; }

    public string Description { get; set; }

    public virtual ICollection<EnergyPricePeriodDto> EnergyPricePeriod { get; set; } = new List<EnergyPricePeriodDto>();
}

public partial class EnergyPricePeriodDto
{
    public int EnergyPricePeriodId { get; set; }

    public int EnergyPricePropId { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }
}
