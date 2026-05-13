using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MfgOrderPropTmpl
{
    public int MfgOrderPropTmplId { get; set; }

    public int MfgOrderTypeId { get; set; }

    public int PropId { get; set; }

    public string Memo { get; set; }

    public virtual MfgOrderType MfgOrderType { get; set; }

    public virtual Prop Prop { get; set; }
}
