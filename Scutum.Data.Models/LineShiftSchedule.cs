using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 产线排班
/// </summary>
public partial class LineShiftSchedule
{
    public int Id { get; set; }

    public int AreaId { get; set; }

    public DateOnly ScheduleDate { get; set; }

    public int WorkShiftId { get; set; }

    public int WorkGroupId { get; set; }

    /// <summary>
    /// 人员数量
    /// </summary>
    public int LaborCount { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public virtual Area Area { get; set; }

    public virtual ICollection<LineStartRecord> LineStartRecord { get; set; } = new List<LineStartRecord>();

    public virtual WorkGroup WorkGroup { get; set; }

    public virtual WorkShift WorkShift { get; set; }
}
