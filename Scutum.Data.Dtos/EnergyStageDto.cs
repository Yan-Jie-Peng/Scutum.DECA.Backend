using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyStageDto
{
    public int EnergyStageId { get; set; }

    public string EnergyStageCode { get; set; }

    public string EnergyStageName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<EnergyStageMeterDto> EnergyStageMeter { get; set; } = new List<EnergyStageMeterDto>();
}
