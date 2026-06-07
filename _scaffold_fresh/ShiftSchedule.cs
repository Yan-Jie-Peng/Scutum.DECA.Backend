using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ShiftSchedule
{
    public int ShiftScheduleId { get; set; }

    public int WorkingCalendarId { get; set; }

    public int SiteId { get; set; }

    public int WorkShiftId { get; set; }

    public bool IsExclusion { get; set; }

    public virtual Site Site { get; set; }

    public virtual WorkShift WorkShift { get; set; }

    public virtual WorkingCalendar WorkingCalendar { get; set; }
}
