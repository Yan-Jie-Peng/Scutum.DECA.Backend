using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MsgReceiveRecord
{
    public int MsgReceiveRecordId { get; set; }

    public int MsgId { get; set; }

    public int ReceiveUserId { get; set; }

    public DateTime ReceiveDateTime { get; set; }

    public virtual Msg Msg { get; set; }
}
