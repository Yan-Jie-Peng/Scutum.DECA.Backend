using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 区域
    /// </summary>
    public partial class AreaDto
    {
        /// <summary>
        /// 区域主键
        /// </summary>
        public int AreaId { get; set; }

        /// <summary>
        /// 工厂 ID
        /// </summary>
        public int SiteId { get; set; }

        /// <summary>
        /// 工厂编号
        /// </summary>
        public string SiteCode { get; set; }

        /// <summary>
        /// 工厂名称
        /// </summary>
        public string SiteName { get; set; }

        /// <summary>
        /// 区域编号
        /// </summary>
        public string AreaCode { get; set; }

        /// <summary>
        /// 区域名称
        /// </summary>
        public string AreaName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int SortNo { get; set; }

        public bool HasWorkCenter { get; set; }
        public bool HasStorageZone { get; set; }
    }
}
