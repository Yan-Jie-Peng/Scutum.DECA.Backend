using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 报警源
/// </summary>
public partial class AlarmSourceDto
{
    /// <summary>
    /// 报警源主键
    /// </summary>
    public int AlarmSourceId { get; set; }

    /// <summary>
    /// 报警源类型（Param、KPI、Andon）
    /// </summary>
    public int AlarmSourceType { get; set; }

    /// <summary>
    /// 报警源名称
    /// </summary>
    public string AlarmSourceName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
