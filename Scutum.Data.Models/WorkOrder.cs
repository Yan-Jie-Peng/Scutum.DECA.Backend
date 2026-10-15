using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkOrder
{
    public int WorkOrderId { get; set; }

    public int MfgOrderId { get; set; }

    public int? OperationId { get; set; }

    public int ProductId { get; set; }

    public DateOnly WorkOrderDate { get; set; }

    public string WorkOrderNo { get; set; }

    /// <summary>
    /// 工单状态：创建Created、下达Scheduled、进行InProcess、挂起Suspended 、关闭Closed 
    /// </summary>
    public int WorkOrderStatus { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal Qty { get; set; }

    public DateTime PlanStartAt { get; set; }

    public DateTime PlanEndAt { get; set; }

    public string Memo { get; set; }

    public int WorkOrderType { get; set; }

    public int? LinkedWorkOrderId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int? ClosedBy { get; set; }

    public virtual User ClosedByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual RoutingOperation Operation { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual ICollection<WorkCpltOrder> WorkCpltOrder { get; set; } = new List<WorkCpltOrder>();

    public virtual ICollection<WorkOrderCenterAsgmt> WorkOrderCenterAsgmt { get; set; } = new List<WorkOrderCenterAsgmt>();

    public virtual ICollection<WorkOrderOpRcd> WorkOrderOpRcd { get; set; } = new List<WorkOrderOpRcd>();

    public virtual ICollection<WorkOrderToolingAsgmt> WorkOrderToolingAsgmt { get; set; } = new List<WorkOrderToolingAsgmt>();

    public virtual ICollection<WorkOrderUserAsgmt> WorkOrderUserAsgmt { get; set; } = new List<WorkOrderUserAsgmt>();

    public virtual ICollection<WorkOrderNonFai> WorkOrderNonFai { get; set; } = new List<WorkOrderNonFai>();
}
