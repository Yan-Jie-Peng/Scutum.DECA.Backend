using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class ReceiveMsgDto
    {
        public int MsgId { get; set; }

        public int MsgType { get; set; }

        public int MsgRsType { get; set; }

        public int MsgGrade { get; set; }

        public int MsgBizTypeId { get; set; }

        public string MsgBizTypeName { get; set; }

        public string MsgTitle { get; set; }

        public string MsgContent { get; set; }

        public int SenderUserId { get; set; }

        public string SenderUserName { get; set; }

        public DateTime SenderDateTime { get; set; }

        public int ReceiveUserId { get; set; }

        public string ReceiveUserName { get; set; }

        public DateTime ReceiveDateTime { get; set; }

        public bool HasRead { get; set; }

        public bool HasDelete { get; set; }
    }
}
