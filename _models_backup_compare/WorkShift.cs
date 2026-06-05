using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkShift
{
    public int WorkShiftId { get; set; }

    public string WorkShiftCode { get; set; }

    public string WorkShiftName { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int IsCrossDay { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<LaborSchedule> LaborSchedule { get; set; } = new List<LaborSchedule>();

    public virtual ICollection<LineEndRecord> LineEndRecord { get; set; } = new List<LineEndRecord>();

    public virtual ICollection<LineShiftSchedule> LineShiftSchedule { get; set; } = new List<LineShiftSchedule>();

    public virtual ICollection<LineStartRecord> LineStartRecord { get; set; } = new List<LineStartRecord>();

    public virtual ICollection<ShiftSchedule> ShiftSchedule { get; set; } = new List<ShiftSchedule>();

    public virtual ICollection<WorkingCalendarDef> WorkingCalendarDef { get; set; } = new List<WorkingCalendarDef>();
}
