using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class AlarmMsgToUser
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public int AlarmMsgHandlerId { get; set; }

    public virtual AlarmMsgHandler AlarmMsgHandler { get; set; }

    public virtual User User { get; set; }
}
