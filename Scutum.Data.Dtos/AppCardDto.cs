using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 应用卡片
    /// </summary>
    public partial class AppCardDto
    {
        /// <summary>
        /// 应用卡片主键
        /// </summary>
        public int AppCardId { get; set; }

        /// <summary>
        /// 所属系统模块
        /// </summary>
        public string SystemModule { get; set; }

        /// <summary>
        /// 应用卡片名称
        /// </summary>
        public string AppCardName { get; set; }

        /// <summary>
        /// 应用卡片序号
        /// </summary>
        public int AppCardSN { get; set; }

        /// <summary>
        /// 应用卡片图标
        /// </summary>
        public string AppCardImage { get; set; }

        /// <summary>
        /// 应用卡片地址
        /// </summary>
        public string AppCardAddress { get; set; }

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
