using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InspOrderPropItem
{
    public int InspOrderPropItemId { get; set; }

    public int InspOrderId { get; set; }

    public int PropId { get; set; }

    public string PropValue { get; set; }

    public virtual InspOrder InspOrder { get; set; }

    public virtual Prop Prop { get; set; }
}
