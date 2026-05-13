using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MsgDeleteRecord
{
    public int MsgDeleteRecordId { get; set; }

    public int MsgId { get; set; }

    public DateTime DeleteDateTime { get; set; }

    public int DeleteUserId { get; set; }

    public virtual Msg Msg { get; set; }
}
