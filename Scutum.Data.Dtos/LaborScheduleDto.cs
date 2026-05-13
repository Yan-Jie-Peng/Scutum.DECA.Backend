using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class LaborScheduleDto
{
    public int LaborScheduleId { get; set; }

    public int WorkingCalendarId { get; set; }

    public int SiteId { get; set; }

    public int WorkShiftId { get; set; }

    public int LaborCount { get; set; }
}
