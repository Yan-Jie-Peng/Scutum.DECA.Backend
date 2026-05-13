using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class MsgReplyRecordDto
    {
        public int MsgReplyRecordId { get; set; }

        public int OriginalMsgId { get; set; }

        public int MsgId { get; set; }

        public DateTime ReplyDateTime { get; set; }

        public int ReplyUserId { get; set; }

        public string ReplyTitle { get; set; }

        public string ReplyContent { get; set; }
    }
}
