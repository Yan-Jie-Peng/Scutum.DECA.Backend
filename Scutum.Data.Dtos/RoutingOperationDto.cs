using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工序
/// </summary>
public partial class RoutingOperationDto
{
    /// <summary>
    /// 工序主键ID
    /// </summary>
    public int OperationId { get; set; }
    /// <summary>
    /// 工艺路线主键ID
    /// </summary>
    public int RoutingId { get; set; }
    /// <summary>
    /// 执行模式：串行 Sequential / 并行 Parallel
    /// </summary>
    public int OperationExecMode { get; set; }
    /// <summary>
    /// 工序名称
    /// </summary>
    public string OperationName { get; set; }
    /// <summary>
    /// 工序序号
    /// </summary>
    public int OperationSn { get; set; }
    /// <summary>
    /// 安装准备时间
    /// </summary>
    public int SetupTime { get; set; }
    /// <summary>
    /// 卸装时间（秒）
    /// </summary>
    public int TeardownTime { get; set; }
    /// <summary>
    /// 单件加工时间
    /// </summary>
    public int RunTime { get; set; }
    /// <summary>
    /// 单件人工工时
    /// </summary>
    public int LaborTime { get; set; }
    /// <summary>
    /// 标准工时
    /// </summary>
    public int StandardTime { get; set; }
    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
    /// <summary>
    /// 通过Node定义工序与工序之间的关系，并行or串行
    /// </summary>
    public virtual ICollection<RoutingOpNodeDto> RoutingOpNode { get; set; } = new List<RoutingOpNodeDto>();
    ///// <summary>
    ///// 父级工序节点（用于创建/更新时指定当前工序的父工序）
    ///// </summary>
    //public virtual ICollection<RoutingOpNodeDto> RoutingOpNodeParentOp { get; set; } = new List<RoutingOpNodeDto>();
    /// <summary>
    /// 定义工序适用于哪些生产中心
    /// </summary>
    public virtual ICollection<RoutingCenterAsgmtDto> RoutingCenterAsgmt { get; set; } = new List<RoutingCenterAsgmtDto>();
    /// <summary>
    /// 定义工序中包含哪些参数
    /// </summary>
    public virtual ICollection<RoutingParamAsgmtDto> RoutingParamAsgmt { get; set; } = new List<RoutingParamAsgmtDto>();
    /// <summary>
    /// 定义工序下有哪些工步
    /// </summary>
    public virtual ICollection<OperationStepDto> OperationStep { get; set; } = new List<OperationStepDto>();
    /// <summary>
    /// 工序产出
    /// </summary>
    public virtual ICollection<RoutingOutputAsgmtDto> RoutingOutputAsgmt { get; set; } = new List<RoutingOutputAsgmtDto>();
}
/// <summary>
/// 通过Node定义工序与工序之间的关系
/// </summary>
public partial class RoutingOpNodeDto
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 当前工序主键ID
    /// </summary>
    public int CurrentOpId { get; set; }
    /// <summary>
    /// 当前工序名称
    /// </summary>
    public string CurrentOpName { get; set; }
    /// <summary>
    /// 父级工序主键ID
    /// </summary>
    public int ParentOpId { get; set; }
    /// <summary>
    /// 父级工序名称
    /// </summary>
    public string ParentOpName { get; set; }
}
