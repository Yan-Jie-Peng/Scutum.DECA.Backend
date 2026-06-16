using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 安灯报警设置
    /// </summary>
    public class AndonAlarmSettingDto
    {
        /// <summary>
        /// 安灯报警设置标识
        /// </summary>
        public int AndonAlarmSettingId { get; set; }

        /// <summary>
        /// 报警来源标识
        /// </summary>
        public int AlarmSourceId { get; set; }

        /// <summary>
        /// 报警来源类型
        /// </summary>
        public int AlarmSourceType { get; set; }

        /// <summary>
        /// 报警来源名称
        /// </summary>
        public string AlarmSourceName { get; set; }

        /// <summary>
        /// 报警标识
        /// </summary>
        public int AlarmId { get; set; }

        /// <summary>
        /// 报警类型
        /// </summary>
        public int AlarmType { get; set; }

        /// <summary>
        /// CountDuration
        /// </summary>
        public int CountDuration { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 参数来源
        /// </summary>
        public int ParamSource { get; set; }

        /// <summary>
        /// 参数来源标识
        /// </summary>
        public int ParamSourceId { get; set; }

        /// <summary>
        /// 参数DigitalEntity标识
        /// </summary>
        public int ParamDigitalEntityId { get; set; }

        /// <summary>
        /// 参数来源名称
        /// </summary>
        public string ParamSourceName { get; set; }

        /// <summary>
        /// 参数标识
        /// </summary>
        public int ParamId { get; set; }

        /// <summary>
        /// 参数编号
        /// </summary>
        public string ParamCode { get; set; }

        /// <summary>
        /// 参数名称
        /// </summary>
        public string ParamName { get; set; }

        /// <summary>
        /// Compare方式
        /// </summary>
        public int CompareMethod { get; set; }

        /// <summary>
        /// Threshold
        /// </summary>
        public string Threshold { get; set; }

        /// <summary>
        /// 安灯Type标识
        /// </summary>
        public int AndonTypeId { get; set; }

        /// <summary>
        /// 安灯Type名称
        /// </summary>
        public string AndonTypeName { get; set; }

        /// <summary>
        /// 标签标识
        /// </summary>
        public int TagId { get; set; }
    }
}
