using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Dashboard
{
    public int DashboardId { get; set; }

    /// <summary>
    /// 看板类型，预留
    /// </summary>
    public int DashboardType { get; set; }

    public int DashboardSN { get; set; }

    /// <summary>
    /// 看板名称
    /// </summary>
    public string DashboardName { get; set; }

    /// <summary>
    /// 看板背景
    /// </summary>
    public string BackgroundImage { get; set; }

    public int RefreshInterval { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<DashboardCardCfg> DashboardCardCfg { get; set; } = new List<DashboardCardCfg>();
}
