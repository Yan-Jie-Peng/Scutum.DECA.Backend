using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class AndonAlarmSettingDto
    {
        public int AndonAlarmSettingId { get; set; }

        public int AlarmSourceId { get; set; }

        public int AlarmSourceType { get; set; }

        public string AlarmSourceName { get; set; }

        public int AlarmId { get; set; }

        public int AlarmType { get; set; }

        public int CountDuration { get; set; }

        public string Memo { get; set; }

        public int ParamSource { get; set; }

        public int ParamSourceId { get; set; }

        public int ParamDigitalEntityId { get; set; }

        public string ParamSourceName { get; set; }

        public int ParamId { get; set; }

        public string ParamCode { get; set; }

        public string ParamName { get; set; }

        public int CompareMethod { get; set; }

        public string Threshold { get; set; }

        public int AndonTypeId { get; set; }

        public string AndonTypeName { get; set; }

        public int TagId { get; set; }
    }
}
