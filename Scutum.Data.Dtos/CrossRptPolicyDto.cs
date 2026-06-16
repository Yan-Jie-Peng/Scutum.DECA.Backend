using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 交叉上报策略
    /// </summary>
    public class CrossRptPolicyDto
    {
        /// <summary>
        /// 交叉上报策略主键
        /// </summary>
        public int CrossRptPolicyId { get; set; }

        /// <summary>
        /// 报警策略 ID
        /// </summary>
        public int AlarmPolicyId { get; set; }

        /// <summary>
        /// 用户 ID
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// 用户编号
        /// </summary>
        public string UserCode { get; set; }

        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }
    }
}
