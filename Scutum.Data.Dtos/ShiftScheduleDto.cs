using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ShiftScheduleDto
{
    public int ShiftScheduleId { get; set; }

    public int WorkingCalendarId { get; set; }

    public int WorkShiftId { get; set; }

    public int SiteId { get; set; }

    public bool IsExclusion { get; set; }
}
