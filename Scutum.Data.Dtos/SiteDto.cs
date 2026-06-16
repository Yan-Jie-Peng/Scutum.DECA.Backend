using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 站点/工厂
    /// </summary>
    public partial class SiteDto
    {
        /// <summary>
        /// 站点 ID
        /// </summary>
        public int SiteId { get; set; }

        /// <summary>
        /// 企业 ID
        /// </summary>
        public int EnterpriseId { get; set; }

        /// <summary>
        /// 企业编码
        /// </summary>
        public string EnterpriseCode { get; set; }

        /// <summary>
        /// 企业名称
        /// </summary>
        public string EnterpriseName { get; set; }

        /// <summary>
        /// 企业简称
        /// </summary>
        public string EnterpriseShortName { get; set; }

        /// <summary>
        /// 站点编码
        /// </summary>
        public string SiteCode { get; set; }

        /// <summary>
        /// 站点名称
        /// </summary>
        public string SiteName { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public decimal Longitude { get; set; }

        /// <summary>
        /// 纬度
        /// </summary>
        public decimal Latitude { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
