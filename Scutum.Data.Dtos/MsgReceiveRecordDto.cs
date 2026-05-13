using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MsgReceiveRecordDto
{
    public int MsgReceiveRecordId { get; set; }

    public int MsgId { get; set; }

    public int ReceiveUserId { get; set; }

    public DateTime ReceiveDateTime { get; set; }
}
