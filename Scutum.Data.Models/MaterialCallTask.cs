using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MaterialCallTask
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public int WorkOrderId { get; set; }

    public string CallNo { get; set; }

    /// <summary>
    /// 暂停Pending / 传送Delivering /送达 Delivered / 取消Cancelled
    /// 
    /// </summary>
    public int MaterialCallTaskStatus { get; set; }

    /// <summary>
    /// 需求量
    /// </summary>
    public decimal RequiredQty { get; set; }

    public int RequestedBy { get; set; }

    /// <summary>
    /// 需求时间
    /// </summary>
    public DateTime RequestedAt { get; set; }

    /// <summary>
    /// 送达量
    /// </summary>
    public decimal DeliveredQty { get; set; }

    public int DeliveredBy { get; set; }

    /// <summary>
    /// 送达时间
    /// </summary>
    public DateTime DeliveredAt { get; set; }

    public string Memo { get; set; }

    public virtual User DeliveredByNavigation { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual User RequestedByNavigation { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
