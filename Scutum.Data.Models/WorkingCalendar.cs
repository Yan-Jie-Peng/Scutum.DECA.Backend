using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkingCalendar
{
    public int WorkingCalendarId { get; set; }

    public int SiteId { get; set; }

    public int DeptId { get; set; }

    public DateOnly TargetDate { get; set; }

    /// <summary>
    /// 是否法定节假日
    /// </summary>
    public bool IsLegalHoliday { get; set; }

    /// <summary>
    /// 是否工作日
    /// </summary>
    public bool IsWorkDay { get; set; }

    public virtual Department Dept { get; set; }

    public virtual Site Site { get; set; }
}
