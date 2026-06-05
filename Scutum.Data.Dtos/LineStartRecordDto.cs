using System;

namespace Scutum.Data.Dtos;

public partial class LineStartRecordDto
{
    public int Id { get; set; }

    public int AreaId { get; set; }

    public int WorkShiftId { get; set; }

    public int ScheduleId { get; set; }

    public int LeaderUserId { get; set; }

    public DateTime StartAt { get; set; }

    public bool StaffConfirmed { get; set; }

    public bool EquipmentOk { get; set; }

    public bool MaterialReady { get; set; }

    public string Memo { get; set; }

    public DateTime CreatedAt { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public string WorkShiftCode { get; set; }

    public string WorkShiftName { get; set; }

    public string LeaderUserCode { get; set; }

    public string LeaderUserName { get; set; }

    public DateTime ScheduleDate { get; set; }

    public string WorkGroupName { get; set; }
}
