using System;

namespace Scutum.Data.Dtos;

public partial class LineShiftScheduleDto
{
    public int Id { get; set; }

    public int AreaId { get; set; }

    public int WorkShiftId { get; set; }

    public int WorkGroupId { get; set; }

    public DateTime ScheduleDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public string WorkShiftCode { get; set; }

    public string WorkShiftName { get; set; }

    public string WorkGroupCode { get; set; }

    public string WorkGroupName { get; set; }

    public string CreatedByUserName { get; set; }

    /// <summary>
    /// 开班运行状态，见 <see cref="Core.LineShiftRunStatus"/>
    /// </summary>
    public int ShiftRunStatus { get; set; }

    public int StartRecordId { get; set; }

    public int EndRecordId { get; set; }

    public DateTime StartAt { get; set; }

    public int StartLeaderUserId { get; set; }

    public string StartLeaderUserCode { get; set; }

    public string StartLeaderUserName { get; set; }

    public DateTime EndAt { get; set; }

    public int EndLeaderUserId { get; set; }

    public string EndLeaderUserCode { get; set; }

    public string EndLeaderUserName { get; set; }
}
