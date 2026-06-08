using System;

namespace Scutum.Data.Dtos;

public partial class WorkingCalendarDto
{
    public int WorkingCalendarId { get; set; }

    public int SiteId { get; set; }

    public string SiteCode { get; set; }

    public string SiteName { get; set; }

    public DateOnly TargetDate { get; set; }

    public bool IsLegalHoliday { get; set; }

    public bool IsWorkDay { get; set; }
}
