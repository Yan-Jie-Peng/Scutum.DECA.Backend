using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MsgRecipient
{
    public int MsgRecipientId { get; set; }

    public int MsgId { get; set; }

    public int RecipientId { get; set; }

    public virtual Msg Msg { get; set; }
}
