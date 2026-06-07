using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MeterCenterAsgmt
{
    public int Id { get; set; }

    public int MeterId { get; set; }

    public int WorkCenterId { get; set; }

    public virtual Meter Meter { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }
}
