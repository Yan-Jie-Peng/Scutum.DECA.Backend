using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 看板卡片
    /// </summary>
    public partial class DashboardCardDto
    {
        /// <summary>
        /// 看板卡片主键
        /// </summary>
        public int DashboardCardId { get; set; }

        /// <summary>
        /// 系统版本
        /// </summary>
        public int SystemEdition { get; set; }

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
        /// 是否可见
        /// </summary>
        public bool IsVisible { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
