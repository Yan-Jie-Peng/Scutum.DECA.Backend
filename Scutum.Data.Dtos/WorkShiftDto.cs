using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkShiftDto
{
    public int WorkShiftId { get; set; }

    public string WorkShiftCode { get; set; }

    public string WorkShiftName { get; set; }

    public TimeOnly StartTime { get; set; }

    public TimeOnly EndTime { get; set; }

    public int IsCrossDay { get; set; }

    public string Memo { get; set; }
}
