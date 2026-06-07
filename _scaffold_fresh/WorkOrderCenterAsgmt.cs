using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkOrderCenterAsgmt
{
    public int Id { get; set; }

    public int WorkCenterId { get; set; }

    public int WorkOrderId { get; set; }

    /// <summary>
    /// 1Active有效，0Inactive失效，-1Deleted删除
    /// </summary>
    public int RcdStatus { get; set; }

    public DateTime RcdTimestamp { get; set; }

    public virtual WorkCenter WorkCenter { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
