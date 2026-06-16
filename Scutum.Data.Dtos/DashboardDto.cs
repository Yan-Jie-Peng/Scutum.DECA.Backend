using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 看板
    /// </summary>
    public partial class DashboardDto
    {
        /// <summary>
        /// 看板主键
        /// </summary>
        public int DashboardId { get; set; }

        /// <summary>
        /// 看板类型，预留
        /// </summary>
        public int DashboardType { get; set; }

        /// <summary>
        /// 看板序号
        /// </summary>
        public int DashboardSN { get; set; }

        /// <summary>
        /// 看板名称
        /// </summary>
        public string DashboardName { get; set; }

        /// <summary>
        /// 看板背景
        /// </summary>
        public string BackgroundImage { get; set; }

        /// <summary>
        /// 刷新间隔
        /// </summary>
        public int RefreshInterval { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 看板卡片配置集合
        /// </summary>
        public virtual ICollection<DashboardCardCfgDto> DashboardCardCfg { get; set; } = new List<DashboardCardCfgDto>();
    }
}
