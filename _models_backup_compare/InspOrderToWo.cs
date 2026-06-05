using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InspOrderToWo
{
    public int Id { get; set; }

    public int InspOrderId { get; set; }

    public int WorkOrderId { get; set; }

    public virtual InspOrder InspOrder { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
