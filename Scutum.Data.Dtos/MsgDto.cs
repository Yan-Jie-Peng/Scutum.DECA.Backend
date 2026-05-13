using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public class MsgDto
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

        public virtual IList<MsgReceiveRecordDto> MsgReceiveRecord { get; set; } = new List<MsgReceiveRecordDto>();
    }
}
