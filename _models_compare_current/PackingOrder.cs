using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class PackingOrder
{
    public int PackingOrderId { get; set; }

    public string PackingOrderNo { get; set; }

    public int PackingOrderStatus { get; set; }

    public DateTime PackingOrderDate { get; set; }

    public virtual ICollection<PackingOrderDetail> PackingOrderDetail { get; set; } = new List<PackingOrderDetail>();
}
