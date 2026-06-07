using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MeterSiteAsgmt
{
    public int Id { get; set; }

    public int MeterId { get; set; }

    public int SiteId { get; set; }

    public virtual Meter Meter { get; set; }

    public virtual Site Site { get; set; }
}
