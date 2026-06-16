using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 系统模块
/// </summary>
public partial class SystemModuleDto
{
    /// <summary>
    /// 系统模块 ID
    /// </summary>
    public int SystemModuleId { get; set; }

    /// <summary>
    /// 系统模块编码
    /// </summary>
    public string SystemModuleCode { get; set; }

    /// <summary>
    /// 系统模块名称
    /// </summary>
    public string SystemModuleName { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }

    /// <summary>
    /// 系统功能集合
    /// </summary>
    public virtual ICollection<SystemFunctionDto> SystemFunction { get; set; } = new List<SystemFunctionDto>();
}
