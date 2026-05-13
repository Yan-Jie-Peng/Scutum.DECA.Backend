using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkingCalendarDto
{
    public int WorkingCalendarId { get; set; }

    public DateOnly TargetDate { get; set; }

    public bool IsLegalHoliday { get; set; }

    public bool IsWorkDay { get; set; }

    public virtual ICollection<LaborScheduleDto> LaborSchedule { get; set; } = new List<LaborScheduleDto>();

    public virtual ICollection<ShiftScheduleDto> ShiftSchedule { get; set; } = new List<ShiftScheduleDto>();
}
