using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class AlarmDto
    {
        public int AlarmId { get; set; }

        public int AlarmSourceId { get; set; }

        public int AlarmSourceType { get; set; }

        public string AlarmSourceName { get; set; }

        public string Memo { get; set; }

        public int AlarmType { get; set; }

        public int CountDuration { get; set; }

        public virtual ICollection<AlarmIoHandlerDto> AlarmIoHandler { get; set; } = new List<AlarmIoHandlerDto>();

        public virtual ICollection<AlarmMsgHandlerDto> AlarmMsgHandler { get; set; } = new List<AlarmMsgHandlerDto>();

        public virtual ICollection<AlarmPolicyDto> AlarmPolicy { get; set; } = new List<AlarmPolicyDto>();

        public ParamAlarmSettingDto ParamAlarmSetting { get; set; }

        public AndonAlarmSettingDto AndonAlarmSetting { get; set; }
    }
}
