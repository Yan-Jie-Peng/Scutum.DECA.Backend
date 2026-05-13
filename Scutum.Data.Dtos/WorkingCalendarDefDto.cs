using System;

namespace Scutum.Data.Dtos;

public partial class WorkingCalendarDefDto
{
    public int WorkingCalendarDefId { get; set; }

    public int WorkShiftId { get; set; }

    public string WorkShiftName { get; set; }

    public int SiteId { get; set; }

    public string SiteName { get; set; }

    public int LaborCount { get; set; }

    public DateOnly EffectiveDate { get; set; }
}
