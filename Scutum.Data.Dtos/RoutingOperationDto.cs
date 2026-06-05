using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工序
/// </summary>
public partial class RoutingOperationDto
{
    public int OperationId { get; set; }

    public int RoutingId { get; set; }

    public int OperationExecMode { get; set; }

    public string OperationName { get; set; }

    public int OperationSn { get; set; }

    public int SetupTime { get; set; }

    public int TeardownTime { get; set; }

    public int RunTime { get; set; }

    public int LaborTime { get; set; }

    public int StandardTime { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<RoutingOpNodeDto> RoutingOpNode { get; set; } = new List<RoutingOpNodeDto>();

    public virtual ICollection<RoutingCenterAsgmtDto> RoutingCenterAsgmt { get; set; } = new List<RoutingCenterAsgmtDto>();

    public virtual ICollection<RoutingParamAsgmtDto> RoutingParamAsgmt { get; set; } = new List<RoutingParamAsgmtDto>();

    public virtual ICollection<OperationStepDto> OperationStep { get; set; } = new List<OperationStepDto>();
}

/// <summary>
/// 工序节点关系
/// </summary>
public partial class RoutingOpNodeDto
{
    public int Id { get; set; }

    public int CurrentOpId { get; set; }

    public string CurrentOpName { get; set; }

    public int ParentOpId { get; set; }

    public string ParentOpName { get; set; }
}
