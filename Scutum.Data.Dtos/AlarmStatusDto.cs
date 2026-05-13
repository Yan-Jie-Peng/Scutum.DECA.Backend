using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class AlarmStatusDto
    {
        public int AlarmId { get; set; }
        public bool AlarmOn { get; set; }
        public DateTime AlarmDateTime { get; set; }
    }
}
