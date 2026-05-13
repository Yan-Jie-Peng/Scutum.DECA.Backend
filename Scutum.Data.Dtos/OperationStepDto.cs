using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工步
/// </summary>
public partial class OperationStepDto
{
    /// <summary>
    /// 工步主键ID
    /// </summary>
    public int StepId { get; set; }

    /// <summary>
    /// 工序主键ID
    /// </summary>
    public int OperationId { get; set; }

    /// <summary>
    /// 生产单元ID
    /// </summary>
    public int WorkUnitId { get; set; }

    /// <summary>
    /// 生产单元名称
    /// </summary>
    public string WorkUnitName { get; set; }

    /// <summary>
    /// 工步名称
    /// </summary>
    public string StepName { get; set; }

    /// <summary>
    /// 步骤号
    /// </summary>
    public int StepSn { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 工作说明书
    /// </summary>
    public virtual ICollection<WorkInstructionDto> WorkInstruction { get; set; } = new List<WorkInstructionDto>();

    /// <summary>
    /// 工步指定投料
    /// </summary>
    public virtual ICollection<RoutingInputAsgmtDto> RoutingInputAsgmt { get; set; } = new List<RoutingInputAsgmtDto>();

    /// <summary>
    /// 工步指定工具
    /// </summary>
    public virtual ICollection<RoutingToolingAsgmtDto> RoutingToolingAsgmt { get; set; } = new List<RoutingToolingAsgmtDto>();

    /// <summary>
    /// 工步指定质检SIP
    /// </summary>
    public virtual ICollection<RoutingCheckpointAsgmtDto> RoutingCheckpointAsgmt { get; set; } = new List<RoutingCheckpointAsgmtDto>();
}
