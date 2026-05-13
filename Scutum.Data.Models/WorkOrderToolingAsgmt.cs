using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class WorkOrderToolingAsgmt
{
    public int Id { get; set; }

    public int WorkOrderId { get; set; }

    public int ToolingId { get; set; }

    /// <summary>
    /// 1Active有效，0Inactive失效，-1Deleted删除
    /// </summary>
    public int RcdStatus { get; set; }

    public DateTime RcdTimestamp { get; set; }

    public virtual Tooling Tooling { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
