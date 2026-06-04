using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 区域
/// </summary>
public partial class Area
{
    public int AreaId { get; set; }

    public int SiteId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<AreaDayAgg> AreaDayAgg { get; set; } = new List<AreaDayAgg>();

    public virtual ICollection<MeterAreaAsgmt> MeterAreaAsgmt { get; set; } = new List<MeterAreaAsgmt>();

    public virtual ICollection<MfgOrder> MfgOrder { get; set; } = new List<MfgOrder>();

    public virtual Site Site { get; set; }

    public virtual ICollection<StorageZone> StorageZone { get; set; } = new List<StorageZone>();

    public virtual ICollection<WorkCenter> WorkCenter { get; set; } = new List<WorkCenter>();
}
