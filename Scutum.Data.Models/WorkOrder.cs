using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkOrder
{
    public int WorkOrderId { get; set; }

    public int MfgOrderId { get; set; }

    public int WorkOrderTypeId { get; set; }

    public int? OperationId { get; set; }

    public int ProductId { get; set; }

    public DateOnly WorkOrderDate { get; set; }

    public string WorkOrderNo { get; set; }

    public int WorkOrderStatus { get; set; }

    /// <summary>
    /// 计划数量
    /// </summary>
    public decimal Qty { get; set; }

    public DateTime StartDateTime { get; set; }

    public DateTime EndDateTime { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<InspOrderToWo> InspOrderToWo { get; set; } = new List<InspOrderToWo>();

    public virtual ICollection<MaterialReqDetail> MaterialReqDetail { get; set; } = new List<MaterialReqDetail>();

    public virtual MfgOrder MfgOrder { get; set; }

    public virtual RoutingOperation Operation { get; set; }

    public virtual ICollection<ProdPlanOutput> ProdPlanOutput { get; set; } = new List<ProdPlanOutput>();

    public virtual Inventory Product { get; set; }

    public virtual ICollection<WorkCpltOrder> WorkCpltOrder { get; set; } = new List<WorkCpltOrder>();

    public virtual ICollection<WorkOrderCenterAsgmt> WorkOrderCenterAsgmt { get; set; } = new List<WorkOrderCenterAsgmt>();

    public virtual ICollection<WorkOrderToolingAsgmt> WorkOrderToolingAsgmt { get; set; } = new List<WorkOrderToolingAsgmt>();

    public virtual ICollection<WorkOrderTransRcd> WorkOrderTransRcd { get; set; } = new List<WorkOrderTransRcd>();

    public virtual WorkOrderType WorkOrderType { get; set; }
}
