using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 班组
/// </summary>
public partial class WorkGroupDto
{
    /// <summary>
    /// 班组Id
    /// </summary>
    public int WorkGroupId { get; set; }

    /// <summary>
    /// 班组编码
    /// </summary>
    public string WorkGroupCode { get; set; }

    /// <summary>
    /// 班组名称
    /// </summary>
    public string WorkGroupName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
