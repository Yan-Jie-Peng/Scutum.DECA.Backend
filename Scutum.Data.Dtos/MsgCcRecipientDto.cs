using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MsgCcRecipientDto
{
    public int MsgCcRecipientId { get; set; }

    public int MsgId { get; set; }

    public int RecipientId { get; set; }
}
