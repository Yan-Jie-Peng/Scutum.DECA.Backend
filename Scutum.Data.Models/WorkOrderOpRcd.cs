using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 工单操作记录：Start→InProcess，Suspend→Suspended，Resume→InProcess，Close→Closed
/// </summary>
public partial class WorkOrderOpRcd
{
    public int Id { get; set; }

    public int WorkOrderId { get; set; }

    /// <summary>
    /// 启动1=Start，挂起2=Suspend，恢复3=Resume，4关闭4=Close
    /// </summary>
    public int OpType { get; set; }

    public int OpUserId { get; set; }

    public DateTime OpDateTime { get; set; }

    public string Memo { get; set; }

    public virtual User OpUser { get; set; }

    public virtual WorkOrder WorkOrder { get; set; }
}
