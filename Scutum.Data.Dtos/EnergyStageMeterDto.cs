using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EnergyStageMeterDto
{
    public int EnergyStageMeterId { get; set; }

    public int EnergyStageId { get; set; }

    public string EnergyStageCode { get; set; }

    public string EnergyStageName { get; set; }

    public int MeterId { get; set; }
}
