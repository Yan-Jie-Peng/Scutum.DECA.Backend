using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public class EqMaintOrderDto
{
    public int EqMaintOrderId { get; set; }

    public string OrderNo { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int EqMaintSpecId { get; set; }

    public string SpecCode { get; set; }

    public string SpecName { get; set; }

    public DateOnly PlanDate { get; set; }

    public int EqMaintOrderStatus { get; set; }

    public int? ExecutorId { get; set; }

    public string ExecutorName { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int CreatedBy { get; set; }

    public string CreatedByName { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public List<EqMaintOrderDetailDto> EqMaintOrderDetail { get; set; } = new List<EqMaintOrderDetailDto>();
}
