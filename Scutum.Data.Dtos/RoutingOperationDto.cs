using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工序
/// </summary>
public partial class RoutingOperationDto
{
    /// <summary>
    /// 工序 ID
    /// </summary>
    public int OperationId { get; set; }

    /// <summary>
    /// 工艺路线 ID
    /// </summary>
    public int RoutingId { get; set; }

    /// <summary>
    /// 工序执行模式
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
    /// 准备时间
    /// </summary>
    public decimal SetupTime { get; set; }

    /// <summary>
    /// 收尾时间
    /// </summary>
    public decimal TeardownTime { get; set; }

    /// <summary>
    /// 运行时间
    /// </summary>
    public decimal RunTime { get; set; }

    /// <summary>
    /// 人工时间
    /// </summary>
    public decimal LaborTime { get; set; }

    /// <summary>
    /// 标准时间
    /// </summary>
    public decimal StandardTime { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 工序节点关系集合
    /// </summary>
    public virtual ICollection<RoutingOpNodeDto> RoutingOpNode { get; set; } = new List<RoutingOpNodeDto>();

    /// <summary>
    /// 工序与生产中心关联集合
    /// </summary>
    public virtual ICollection<RoutingCenterAsgmtDto> RoutingCenterAsgmt { get; set; } = new List<RoutingCenterAsgmtDto>();

    /// <summary>
    /// 工序与参数关联集合
    /// </summary>
    public virtual ICollection<RoutingParamAsgmtDto> RoutingParamAsgmt { get; set; } = new List<RoutingParamAsgmtDto>();

    /// <summary>
    /// 工步集合
    /// </summary>
    public virtual ICollection<OperationStepDto> OperationStep { get; set; } = new List<OperationStepDto>();
}

/// <summary>
/// 工序节点关系
/// </summary>
public partial class RoutingOpNodeDto
{
    /// <summary>
    /// 主键 ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 当前工序 ID
    /// </summary>
    public int CurrentOpId { get; set; }

    /// <summary>
    /// 当前工序名称
    /// </summary>
    public string CurrentOpName { get; set; }

    /// <summary>
    /// 父工序 ID
    /// </summary>
    public int ParentOpId { get; set; }

    /// <summary>
    /// 父工序名称
    /// </summary>
    public string ParentOpName { get; set; }
}
