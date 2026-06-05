using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SipProp
{
    public int SipPropId { get; set; }

    public int SipId { get; set; }

    public int PropId { get; set; }

    public bool IsKey { get; set; }

    public string DefaultPropValue { get; set; }

    public virtual Prop Prop { get; set; }

    public virtual Sip Sip { get; set; }
}
