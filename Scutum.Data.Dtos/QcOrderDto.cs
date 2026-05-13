using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class QcOrderDto
{
    public int QcOrderId { get; set; }

    public DateOnly OrderDate { get; set; }

    public string OrderNo { get; set; }

    public int OrderStatus { get; set; }

    public int InventoryId { get; set; }

    public string InventoryCode { get; set; }

    public string InventoryName { get; set; }

    public int SipId { get; set; }

    public string SipCode { get; set; }

    public string SipName { get; set; }

    public string SipNo { get; set; }

    public decimal Qty { get; set; }

    public string Memo { get; set; }

    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    public virtual ICollection<QcOrderDetailDto> QcOrderDetail { get; set; } = new List<QcOrderDetailDto>();

    public virtual ICollection<QcOrderPropItemDto> QcOrderPropItem { get; set; } = new List<QcOrderPropItemDto>();

}
