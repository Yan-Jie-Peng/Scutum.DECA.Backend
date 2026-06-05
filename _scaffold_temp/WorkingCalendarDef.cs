using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkingCalendarDef
{
    public int WorkingCalendarDefId { get; set; }

    public int SiteId { get; set; }

    public int WorkShiftId { get; set; }

    public int LaborCount { get; set; }

    public DateOnly EffectiveDate { get; set; }

    public virtual Site Site { get; set; }

    public virtual WorkShift WorkShift { get; set; }
}
