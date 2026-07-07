using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 产线开班
/// </summary>
public partial class LineStartRecord
{
    public int Id { get; set; }

    public int ScheduleId { get; set; }

    public int AreaId { get; set; }

    public int WorkShiftId { get; set; }

    public int LeaderUserId { get; set; }

    /// <summary>
    /// 开班时间
    /// </summary>
    public DateTime StartAt { get; set; }

    /// <summary>
    /// 人员确认
    /// </summary>
    public bool IsStaffConfirmed { get; set; }

    /// <summary>
    /// 设备确认
    /// </summary>
    public bool IsEquipmentOk { get; set; }

    /// <summary>
    /// 物料确认
    /// </summary>
    public bool IsMaterialReady { get; set; }

    public string Memo { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Area Area { get; set; }

    public virtual User LeaderUser { get; set; }

    public virtual ICollection<LineEndRecord> LineEndRecord { get; set; } = new List<LineEndRecord>();

    public virtual LineShiftSchedule Schedule { get; set; }

    public virtual WorkShift WorkShift { get; set; }
}
