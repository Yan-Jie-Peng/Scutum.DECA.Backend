using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MeterAreaAsgmt
{
    public int Id { get; set; }

    public int MeterId { get; set; }

    public int AreaId { get; set; }

    public virtual Area Area { get; set; }

    public virtual Meter Meter { get; set; }
}
