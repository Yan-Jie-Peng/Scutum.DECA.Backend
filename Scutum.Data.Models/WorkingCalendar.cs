using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkingCalendar
{
    public int WorkingCalendarId { get; set; }

    public DateOnly TargetDate { get; set; }

    public bool IsLegalHoliday { get; set; }

    public bool IsWorkDay { get; set; }

    public virtual ICollection<LaborSchedule> LaborSchedule { get; set; } = new List<LaborSchedule>();

    public virtual ICollection<ShiftSchedule> ShiftSchedule { get; set; } = new List<ShiftSchedule>();
}
