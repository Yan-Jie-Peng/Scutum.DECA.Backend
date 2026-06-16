using Scutum.Data.Dtos;
using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 计量单位
    /// </summary>
    public partial class UnitDto
    {
        /// <summary>
        /// 单位Id
        /// </summary>
        public int UnitId { get; set; }

        /// <summary>
        /// 单位组Id
        /// </summary>
        public int UnitGroupId { get; set; }

        /// <summary>
        /// 单位组编码
        /// </summary>
        public string UnitGroupCode { get; set; }

        /// <summary>
        /// 单位组名称
        /// </summary>
        public string UnitGroupName { get; set; }

        /// <summary>
        /// 单位编码
        /// </summary>
        public string UnitCode { get; set; }

        /// <summary>
        /// 单位名称
        /// </summary>
        public string UnitName { get; set; }

        /// <summary>
        /// 是否基本单位
        /// </summary>
        public bool IsBasicUnit { get; set; }

        /// <summary>
        /// 换算率
        /// </summary>
        public decimal ExchangeRate { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
