using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 产线结班
/// </summary>
public partial class LineEndRecord
{
    public int Id { get; set; }

    public int StartRecordId { get; set; }

    public int AreaId { get; set; }

    public int WorkShiftId { get; set; }

    public int LeaderUserId { get; set; }

    /// <summary>
    /// 结班时间
    /// </summary>
    public DateTime EndAt { get; set; }

    /// <summary>
    /// 班次总结
    /// 
    /// </summary>
    public string ShiftSummary { get; set; }

    /// <summary>
    /// 问题记录
    /// </summary>
    public string IssueNotes { get; set; }

    public string Memo { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Area Area { get; set; }

    public virtual User LeaderUser { get; set; }

    public virtual LineStartRecord StartRecord { get; set; }

    public virtual WorkShift WorkShift { get; set; }
}
