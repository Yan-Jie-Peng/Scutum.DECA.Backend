using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public class EqMaintOrderDto
{
    public int EqMaintOrderId { get; set; }

    public string OrderNO { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int EqMaintSpecId { get; set; }

    public string EqMaintSpecCode { get; set; }

    public string EqMaintSpecName { get; set; }

    public DateOnly PlanDate { get; set; }

    public int EqMaintOrderStatus { get; set; }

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

    public List<EqMaintOrderDetailDto> EqMaintOrderDetail { get; set; } = new List<EqMaintOrderDetailDto>();
}
