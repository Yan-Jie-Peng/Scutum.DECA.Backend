using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkOrderType
{
    public int WorkOrderTypeId { get; set; }

    public string WorkOrderTypeCode { get; set; }

    public string WorkOrderTypeName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<WorkOrder> WorkOrder { get; set; } = new List<WorkOrder>();
}
