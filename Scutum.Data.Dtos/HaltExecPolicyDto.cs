using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 停机执行策略
    /// </summary>
    public class HaltExecPolicyDto
    {
        /// <summary>
        /// 停机执行策略标识
        /// </summary>
        public int HaltExecPolicyId { get; set; }

        /// <summary>
        /// 报警策略标识
        /// </summary>
        public int AlarmPolicyId { get; set; }

        /// <summary>
        /// 标签标识
        /// </summary>
        public int TagId { get; set; }

        /// <summary>
        /// 标签全名
        /// </summary>
        public string TagFullName { get; set; }

        /// <summary>
        /// 标签值
        /// </summary>
        public string TagValue { get; set; }
    }
}
