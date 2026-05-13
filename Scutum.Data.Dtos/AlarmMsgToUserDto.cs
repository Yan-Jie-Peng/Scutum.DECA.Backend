using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class AlarmMsgToUserDto
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string UserCode { get; set; }

        public string UserName { get; set; }

        public int AlarmMsgHandlerId { get; set; }
    }
}
