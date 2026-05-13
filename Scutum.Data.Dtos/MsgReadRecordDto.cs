using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MsgReadRecordDto
{
    public int MsgReadRecordId { get; set; }

    public int MsgId { get; set; }

    public DateTime ReadDateTime { get; set; }

    public int ReadUserId { get; set; }
}
