using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工作单元指定，Std不指定，Detail指定具体的Center下的
/// </summary>
public partial class RoutingUnitAsgmtDto
{
    /// <summary>
    /// 主键 ID
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// 工作单元 ID
    /// </summary>
    public int WorkUnitId { get; set; }

    /// <summary>
    /// 工步 ID
    /// </summary>
    public int StepId { get; set; }

    /// <summary>
    /// 工作单元名称
    /// </summary>
    public string WorkUnitName { get; set; }
}
