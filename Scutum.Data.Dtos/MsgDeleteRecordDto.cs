using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MsgDeleteRecordDto
{
    public int MsgDeleteRecordId { get; set; }

    public int MsgId { get; set; }

    public DateTime DeleteDateTime { get; set; }

    public int DeleteUserId { get; set; }
}
