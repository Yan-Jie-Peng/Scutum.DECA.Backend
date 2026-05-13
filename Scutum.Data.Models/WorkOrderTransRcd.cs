using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkOrderTransRcd
{
    public int Id { get; set; }

    public int WorkOrderId { get; set; }

    public int WorkOrderStatus { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
