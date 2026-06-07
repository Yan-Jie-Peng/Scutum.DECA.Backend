using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkCpltOrderDto
{
    public int WorkCpltOrderId { get; set; }

    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; }

    public int ProductId { get; set; }

    public string ProductCode { get; set; }

    public string ProductName { get; set; }

    public string ProductModelNo { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public DateOnly WorkCpltOrderDate { get; set; }

    public decimal Qty { get; set; }

    public decimal BadQty { get; set; }

    public int CreatedBy { get; set; }

    public string CreatedByName { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public string ReviewedByName { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public string OpUserName { get; set; }

    public DateTime OpDateTime { get; set; }
}
