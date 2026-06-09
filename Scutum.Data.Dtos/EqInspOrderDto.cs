using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public class EqInspOrderDto
{
    public int EqInspOrderId { get; set; }

    public string OrderNo { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int EqInspSpecId { get; set; }

    public string SpecCode { get; set; }

    public string SpecName { get; set; }

    public DateOnly PlanDate { get; set; }

    public int EqInspOrderStatus { get; set; }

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

    public List<EqInspOrderDetailDto> EqInspOrderDetail { get; set; } = new List<EqInspOrderDetailDto>();
}
