using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class AlarmSettingDto
    {
        public int AlarmId { get; set; }
        public int CompareMethod { get; set; }
        public string Threshold { get; set; }
        public int TagId { get; set; }
        public virtual ICollection<AlarmIoHandlerDto> AlarmIoHandler { get; set; } = new List<AlarmIoHandlerDto>();
        public virtual ICollection<AlarmMsgHandlerDto> AlarmMsgHandler { get; set; } = new List<AlarmMsgHandlerDto>();
    }
}
