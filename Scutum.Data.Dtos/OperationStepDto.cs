using System;
using System.Collections.Generic;
using System.Linq;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工步
/// </summary>
public partial class OperationStepDto
{
    /// <summary>
    /// 工步 ID
    /// </summary>
    public int StepId { get; set; }

    /// <summary>
    /// 工序 ID
    /// </summary>
    public int OperationId { get; set; }

    /// <summary>
    /// 工步名称
    /// </summary>
    public string StepName { get; set; }

    /// <summary>
    /// 工步序号
    /// </summary>
    public int StepSn { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 工步指定工具
    /// </summary>
    public virtual ICollection<RoutingToolingAsgmtDto> RoutingToolingAsgmt { get; set; } = new List<RoutingToolingAsgmtDto>();

    /// <summary>
    /// 工步指定工作单元
    /// </summary>
    public virtual ICollection<RoutingUnitAsgmtDto> RoutingUnitAsgmt { get; set; } = new List<RoutingUnitAsgmtDto>();
}
