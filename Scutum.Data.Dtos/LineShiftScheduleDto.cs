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
}
