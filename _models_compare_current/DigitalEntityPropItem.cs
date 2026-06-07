using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class DigitalEntityPropItem
{
    public int DigitalEntityPropItemId { get; set; }

    public int DigitalEntityId { get; set; }

    public int PropId { get; set; }

    public string PropValue { get; set; }

    public virtual DigitalEntity DigitalEntity { get; set; }

    public virtual Prop Prop { get; set; }
}
