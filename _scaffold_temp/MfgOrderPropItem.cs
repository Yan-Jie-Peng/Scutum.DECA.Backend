using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MfgOrderPropItem
{
    public int MfgOrderPropItemId { get; set; }

    public int MfgOrderId { get; set; }

    public int PropId { get; set; }

    public string PropValue { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual Prop Prop { get; set; }
}
