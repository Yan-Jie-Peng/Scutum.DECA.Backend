using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EnergyStageMeter
{
    public int EnergyStageMeterId { get; set; }

    public int EnergyStageId { get; set; }

    public int MeterId { get; set; }

    public virtual EnergyStage EnergyStage { get; set; }

    public virtual Meter Meter { get; set; }
}
