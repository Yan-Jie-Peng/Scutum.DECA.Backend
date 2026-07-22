using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 工序
/// </summary>
public partial class RoutingOperation
{
    public int OperationId { get; set; }

    public int RoutingId { get; set; }

    /// <summary>
    /// Sequential\Parallel
    /// </summary>
    public int OperationExecMode { get; set; }

    public string OperationName { get; set; }

    public int OperationSn { get; set; }

    /// <summary>
    /// 安装时间（秒）
    /// </summary>
    public decimal SetupTime { get; set; }

    /// <summary>
    /// 卸装时间（秒）
    /// </summary>
    public decimal TeardownTime { get; set; }

    /// <summary>
    /// 单件人工工时（秒）
    /// </summary>
    public decimal LaborTime { get; set; }

    /// <summary>
    /// 实际单件加工时间（秒）
    /// </summary>
    public decimal RunTime { get; set; }

    /// <summary>
    /// 理论单件标准工时（秒）
    /// </summary>
    public decimal StandardTime { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<ControlPlanItem> ControlPlanItem { get; set; } = new List<ControlPlanItem>();

    public virtual ICollection<OperationStep> OperationStep { get; set; } = new List<OperationStep>();

    public virtual Routing Routing { get; set; }

    public virtual ICollection<RoutingCenterAsgmt> RoutingCenterAsgmt { get; set; } = new List<RoutingCenterAsgmt>();

    public virtual ICollection<RoutingOpNode> RoutingOpNodeCurrentOp { get; set; } = new List<RoutingOpNode>();

    public virtual ICollection<RoutingOpNode> RoutingOpNodeParentOp { get; set; } = new List<RoutingOpNode>();

    public virtual ICollection<RoutingParamAsgmt> RoutingParamAsgmt { get; set; } = new List<RoutingParamAsgmt>();

    public virtual ICollection<WorkOrder> WorkOrder { get; set; } = new List<WorkOrder>();
}
