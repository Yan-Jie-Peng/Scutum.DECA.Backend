using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MsgReadRecord
{
    public int MsgReadRecordId { get; set; }

    public int MsgId { get; set; }

    public DateTime ReadDateTime { get; set; }

    public int ReadUserId { get; set; }

    public virtual Msg Msg { get; set; }
}
