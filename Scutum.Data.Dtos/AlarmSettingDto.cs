using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 报警设置
    /// </summary>
    public class AlarmSettingDto
    {
        /// <summary>
        /// 报警 ID
        /// </summary>
        public int AlarmId { get; set; }

        /// <summary>
        /// 比较方式
        /// </summary>
        public int CompareMethod { get; set; }

        /// <summary>
        /// 报警阈值
        /// </summary>
        public string Threshold { get; set; }

        /// <summary>
        /// 标签 ID
        /// </summary>
        public int TagId { get; set; }

        /// <summary>
        /// IO 输出处理配置集合
        /// </summary>
        public virtual ICollection<AlarmIoHandlerDto> AlarmIoHandler { get; set; } = new List<AlarmIoHandlerDto>();

        /// <summary>
        /// 消息通知处理配置集合
        /// </summary>
        public virtual ICollection<AlarmMsgHandlerDto> AlarmMsgHandler { get; set; } = new List<AlarmMsgHandlerDto>();
    }
}
