using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MsgRecipientDto
{
    public int MsgRecipientId { get; set; }

    public int MsgId { get; set; }

    public int RecipientId { get; set; }
}
