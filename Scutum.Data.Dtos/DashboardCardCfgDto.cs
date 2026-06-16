using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 看板卡片配置
    /// </summary>
    public partial class DashboardCardCfgDto
    {
        /// <summary>
        /// 看板卡片配置主键
        /// </summary>
        public int DashboardCardCfgId { get; set; }

        /// <summary>
        /// 看板卡片 ID
        /// </summary>
        public int DashboardCardId { get; set; }

        /// <summary>
        /// 卡片名称
        /// </summary>
        public string CardName { get; set; }

        /// <summary>
        /// 卡片地址
        /// </summary>
        public string CardAddress { get; set; }

        /// <summary>
        /// 卡片序号
        /// </summary>
        public int CardSN { get; set; }

        /// <summary>
        /// 卡片图标
        /// </summary>
        public string CardImage { get; set; }

        /// <summary>
        /// 看板 ID
        /// </summary>
        public int DashboardId { get; set; }

        /// <summary>
        /// 卡片 X 坐标
        /// </summary>
        public int XPoint { get; set; }

        /// <summary>
        /// 卡片 Y 坐标
        /// </summary>
        public int YPoint { get; set; }

        /// <summary>
        /// 卡片宽度
        /// </summary>
        public int Width { get; set; }

        /// <summary>
        /// 卡片高度
        /// </summary>
        public int Height { get; set; }
    }
}
