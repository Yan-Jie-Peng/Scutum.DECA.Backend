using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class PackingOrderDetail
{
    public int PackingOrderDetailId { get; set; }

    public int PackingOrderId { get; set; }

    public int MfgOrderId { get; set; }

    public decimal Qty { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual PackingOrder PackingOrder { get; set; }
}
