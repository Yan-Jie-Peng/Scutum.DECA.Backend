using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 安灯类型
    /// </summary>
    public class AndonTypeDto
    {
        /// <summary>
        /// 安灯类型主键
        /// </summary>
        public int AndonTypeId { get; set; }

        /// <summary>
        /// 安灯类型编号
        /// </summary>
        public string AndonTypeCode { get; set; }

        /// <summary>
        /// 安灯类型名称
        /// </summary>
        public string AndonTypeName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
