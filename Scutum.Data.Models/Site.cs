using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 工厂
/// </summary>
public partial class Site
{
    public int SiteId { get; set; }

    public int EnterpriseId { get; set; }

    public string SiteCode { get; set; }

    public string SiteName { get; set; }

    /// <summary>
    /// 经度
    /// </summary>
    public decimal Longitude { get; set; }

    /// <summary>
    /// 纬度
    /// </summary>
    public decimal Latitude { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Area> Area { get; set; } = new List<Area>();

    public virtual Enterprise Enterprise { get; set; }

    public virtual ICollection<LaborSchedule> LaborSchedule { get; set; } = new List<LaborSchedule>();

    public virtual ICollection<MeterSiteAsgmt> MeterSiteAsgmt { get; set; } = new List<MeterSiteAsgmt>();

    public virtual ICollection<MfgOrder> MfgOrder { get; set; } = new List<MfgOrder>();

    public virtual ICollection<ShiftSchedule> ShiftSchedule { get; set; } = new List<ShiftSchedule>();

    public virtual ICollection<WorkingCalendarDef> WorkingCalendarDef { get; set; } = new List<WorkingCalendarDef>();
}
