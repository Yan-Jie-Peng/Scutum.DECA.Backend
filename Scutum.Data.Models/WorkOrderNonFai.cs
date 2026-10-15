using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 首件免检工单
/// </summary>
public partial class WorkOrderNonFai
{
    public int Id { get; set; }

    public int WorkOrderId { get; set; }

    public int CreateBy { get; set; }

    public DateTime CreateAt { get; set; }

    public string Memo { get; set; }

    public virtual User CreateByNavigation { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
