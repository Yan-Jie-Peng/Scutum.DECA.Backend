using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 报警状态
    /// </summary>
    public class AlarmStatusDto
    {
        /// <summary>
        /// 报警标识
        /// </summary>
        public int AlarmId { get; set; }
        /// <summary>
        /// 是否处于报警状态
        /// </summary>
        public bool AlarmOn { get; set; }
        /// <summary>
        /// 报警时间
        /// </summary>
        public DateTime AlarmDateTime { get; set; }
    }
}
