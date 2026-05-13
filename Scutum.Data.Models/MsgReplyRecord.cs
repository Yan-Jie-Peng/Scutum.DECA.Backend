using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MsgReplyRecord
{
    public int MsgReplyRecordId { get; set; }

    public int OriginalMsgId { get; set; }

    public int MsgId { get; set; }

    public DateTime ReplyDateTime { get; set; }

    public int ReplyUserId { get; set; }

    public virtual Msg Msg { get; set; }

    public virtual Msg OriginalMsg { get; set; }
}
