using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class DashboardCard
{
    public int DashboardCardId { get; set; }

    /// <summary>
    /// ESS\STD\PRO
    /// </summary>
    public int SystemEdition { get; set; }

    /// <summary>
    /// 卡片序号
    /// </summary>
    public int CardSN { get; set; }

    /// <summary>
    /// 卡片名称
    /// </summary>
    public string CardName { get; set; }

    public string CardImage { get; set; }

    public string CardAddress { get; set; }

    public bool IsVisible { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<DashboardCardCfg> DashboardCardCfg { get; set; } = new List<DashboardCardCfg>();
}
