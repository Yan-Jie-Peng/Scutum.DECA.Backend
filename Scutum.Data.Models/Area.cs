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

    public int SortNo { get; set; }

    public virtual ICollection<DeptArea> DeptArea { get; set; } = new List<DeptArea>();

    public virtual ICollection<IndicatorArea> IndicatorArea { get; set; } = new List<IndicatorArea>();

    public virtual ICollection<LineEndRecord> LineEndRecord { get; set; } = new List<LineEndRecord>();

    public virtual ICollection<LineShiftSchedule> LineShiftSchedule { get; set; } = new List<LineShiftSchedule>();

    public virtual ICollection<LineStartRecord> LineStartRecord { get; set; } = new List<LineStartRecord>();

    public virtual ICollection<MfgOrder> MfgOrder { get; set; } = new List<MfgOrder>();

    public virtual ICollection<ProdCpltOrder> ProdCpltOrder { get; set; } = new List<ProdCpltOrder>();

    public virtual Site Site { get; set; }

    public virtual ICollection<StorageZone> StorageZone { get; set; } = new List<StorageZone>();

    public virtual ICollection<WorkCenter> WorkCenter { get; set; } = new List<WorkCenter>();
}
