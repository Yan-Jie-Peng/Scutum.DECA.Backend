using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MfgOrder
{
    public int MfgOrderId { get; set; }

    public int MfgOrderTypeId { get; set; }

    public int SiteId { get; set; }

    /// <summary>
    /// 产品订单号：来源于ERP，用于Mo关联
    /// </summary>
    public string ProdOrderNo { get; set; }

    public string MfgOrderNo { get; set; }

    /// <summary>
    /// MES 内部订单状态：100=创建、200=下达、210=进行、300=完工、310=入库、400=关闭
    /// </summary>
    public int MfgOrderStatus { get; set; }

    /// <summary>
    /// ERP 订单状态：1=创建、2=发行、3=备料、4=发料、5=进行、6=完工、7=入库、8=关闭（由 ERP 入站维护）
    /// </summary>
    public int ErpStatus { get; set; }

    public DateOnly MfgOrderDate { get; set; }

    public int ProductId { get; set; }

    public decimal Qty { get; set; }

    /// <summary>
    /// 计划开始
    /// </summary>
    public DateTime PlanStartAt { get; set; }

    /// <summary>
    /// 计划结束
    /// </summary>
    public DateTime PlanEndAt { get; set; }

    public string Memo { get; set; }

    public int AreaId { get; set; }

    public DateTime CreatedAt { get; set; }

    public int CreatedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int? ClosedBy { get; set; }

    public int DeptId { get; set; }

    public virtual Area Area { get; set; }

    public virtual User ClosedByNavigation { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual Department Dept { get; set; }

    public virtual ICollection<MaterialConsumption> MaterialConsumption { get; set; } = new List<MaterialConsumption>();

    public virtual ICollection<MaterialRecive> MaterialRecive { get; set; } = new List<MaterialRecive>();

    public virtual ICollection<MaterialRequirement> MaterialRequirement { get; set; } = new List<MaterialRequirement>();

    public virtual ICollection<MaterialReturn> MaterialReturn { get; set; } = new List<MaterialReturn>();

    public virtual MfgOrderType MfgOrderType { get; set; }

    public virtual ICollection<PackingOrderDetail> PackingOrderDetail { get; set; } = new List<PackingOrderDetail>();

    public virtual ICollection<ProdCpltOrder> ProdCpltOrder { get; set; } = new List<ProdCpltOrder>();

    public virtual Inventory Product { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual Site Site { get; set; }

    public virtual ICollection<WorkOrder> WorkOrder { get; set; } = new List<WorkOrder>();
}
