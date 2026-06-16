using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 企业信息
    /// </summary>
    public partial class EnterpriseDto
    {
        /// <summary>
        /// 企业标识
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
        /// 企业徽标
        /// </summary>
        public string EnterpriseLogo { get; set; }

        /// <summary>
        /// 企业标语
        /// </summary>
        public string EnterpriseSlogan { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
