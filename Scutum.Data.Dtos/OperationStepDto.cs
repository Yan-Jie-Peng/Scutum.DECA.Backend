using System;
using System.Collections.Generic;
using System.Linq;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工步
/// </summary>
public partial class OperationStepDto
{
    public int StepId { get; set; }

    public int OperationId { get; set; }

    public string StepName { get; set; }

    public int StepSn { get; set; }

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
