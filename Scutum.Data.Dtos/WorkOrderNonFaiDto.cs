using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 首件免检工单
/// </summary>
public partial class WorkOrderNonFaiDto
{
    public int Id { get; set; }

    public int WorkOrderId { get; set; }

    public int CreateBy { get; set; }

    public DateTime CreateAt { get; set; }

    public string Memo { get; set; }
}
