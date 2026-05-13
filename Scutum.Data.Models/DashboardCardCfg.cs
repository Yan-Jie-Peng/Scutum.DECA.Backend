using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class DashboardCardCfg
{
    public int DashboardCardCfgId { get; set; }

    public int DashboardCardId { get; set; }

    public int DashboardId { get; set; }

    /// <summary>
    /// 左上角坐标
    /// </summary>
    public int XPoint { get; set; }

    /// <summary>
    /// 右上角坐标
    /// </summary>
    public int YPoint { get; set; }

    /// <summary>
    /// 左下角坐标
    /// </summary>
    public int Width { get; set; }

    /// <summary>
    /// 右下角坐标
    /// </summary>
    public int Height { get; set; }

    public virtual Dashboard Dashboard { get; set; }

    public virtual DashboardCard DashboardCard { get; set; }
}
