using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 报警配置
    /// </summary>
    public class AlarmDto
    {
        /// <summary>
        /// 报警主键
        /// </summary>
        public int AlarmId { get; set; }

        /// <summary>
        /// 报警源 ID
        /// </summary>
        public int AlarmSourceId { get; set; }

        /// <summary>
        /// 报警源类型（Param、KPI、Andon）
        /// </summary>
        public int AlarmSourceType { get; set; }

        /// <summary>
        /// 报警源名称
        /// </summary>
        public string AlarmSourceName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 报警类型（OneTime、Continuous）
        /// </summary>
        public int AlarmType { get; set; }

        /// <summary>
        /// 持续计数时长
        /// </summary>
        public int CountDuration { get; set; }

        /// <summary>
        /// IO 输出处理配置集合
        /// </summary>
        public virtual ICollection<AlarmIoHandlerDto> AlarmIoHandler { get; set; } = new List<AlarmIoHandlerDto>();

        /// <summary>
        /// 消息通知处理配置集合
        /// </summary>
        public virtual ICollection<AlarmMsgHandlerDto> AlarmMsgHandler { get; set; } = new List<AlarmMsgHandlerDto>();

        /// <summary>
        /// 报警策略集合
        /// </summary>
        public virtual ICollection<AlarmPolicyDto> AlarmPolicy { get; set; } = new List<AlarmPolicyDto>();

        /// <summary>
        /// 参数报警设置
        /// </summary>
        public ParamAlarmSettingDto ParamAlarmSetting { get; set; }

        /// <summary>
        /// 安灯报警设置
        /// </summary>
        public AndonAlarmSettingDto AndonAlarmSetting { get; set; }
    }
}
