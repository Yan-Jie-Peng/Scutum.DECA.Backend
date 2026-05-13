using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工步指定工具
/// </summary>
public partial class RoutingToolingAsgmtDto
{
    /// <summary>
    /// 主键ID
    /// </summary>
    public int Id { get; set; }
    /// <summary>
    /// 工步ID
    /// </summary>
    public int StepId { get; set; }
    /// <summary>
    /// 工具类型ID
    /// </summary>
    public int ToolingTypeId { get; set; }
    /// <summary>
    /// 工具类型名称
    /// </summary>
    public string ToolingTypeName { get; set; }
    /// <summary>
    /// 工具ID
    /// </summary>
    public int ToolingId { get; set; }
    /// <summary>
    /// 工具名称
    /// </summary>
    public string ToolingName { get; set; }
}
