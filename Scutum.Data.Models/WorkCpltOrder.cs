using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkCpltOrder
{
    public int WorkCpltOrderId { get; set; }

    public int WorkOrderId { get; set; }

    public int ProductId { get; set; }

    public int WorkCenterId { get; set; }

    public DateOnly WorkCpltOrderDate { get; set; }

    public int WorkCpltOrderStatus { get; set; }

    public decimal Qty { get; set; }

    public decimal BadQty { get; set; }

    public string Memo { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }

    public virtual ICollection<WorkCpltOrderTransRcd> WorkCpltOrderTransRcd { get; set; } = new List<WorkCpltOrderTransRcd>();

    public virtual WorkOrder WorkOrder { get; set; }
}
