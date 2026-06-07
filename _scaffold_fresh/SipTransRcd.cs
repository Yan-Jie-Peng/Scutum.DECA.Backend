using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SipTransRcd
{
    public int Id { get; set; }

    public int SipId { get; set; }

    public int SipStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual Sip Sip { get; set; }
}
