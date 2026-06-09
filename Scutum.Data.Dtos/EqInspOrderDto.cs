using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public class EqInspOrderDto
{
    public int EqInspOrderId { get; set; }

    public string OrderNO { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int EqInspSpecId { get; set; }

    public string EqInspSpecCode { get; set; }

    public string EqInspSpecName { get; set; }

    public DateOnly PlanDate { get; set; }

    public int EqInspOrderStatus { get; set; }

    public int? OperatorId { get; set; }

    public string OperatorName { get; set; }

    public DateTime? StartedAt { get; set; }

    public DateTime? CompletedAt { get; set; }

    public DateTime? ClosedAt { get; set; }

    public int CreatedBy { get; set; }

    public string CreatedByName { get; set; }

    public DateTime CreatedAt { get; set; }

    public string Memo { get; set; }

    public int OpUserId { get; set; }

    public List<EqInspDetailDto> EqInspDetail { get; set; } = new List<EqInspDetailDto>();
}
