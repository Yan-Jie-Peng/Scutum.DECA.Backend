using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class DigitalEntityPropTmpl
{
    public int DigitalEntityPropTmplId { get; set; }

    public int DigitalEntityTypeId { get; set; }

    public int PropId { get; set; }

    public bool IsKey { get; set; }

    public virtual DigitalEntityType DigitalEntityType { get; set; }

    public virtual Prop Prop { get; set; }
}
