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

    public decimal Qty { get; set; }

    public decimal BadQty { get; set; }

    /// <summary>
    /// 创建者
    /// </summary>
    public int CreatedBy { get; set; }

    /// <summary>
    /// 创建时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 审核人
    /// </summary>
    public int? ReviewedBy { get; set; }

    /// <summary>
    /// 审核时间
    /// </summary>
    public DateTime? ReviewedAt { get; set; }

    public string Memo { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
