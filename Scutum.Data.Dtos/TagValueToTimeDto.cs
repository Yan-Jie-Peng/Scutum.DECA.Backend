using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 标记值持续时间段
/// </summary>
public partial class TagValueToTimeDto
{
    /// <summary>
    /// 标记Id
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 标记值
    /// </summary>
    public string TagValue { get; set; }

    /// <summary>
    /// 开始时间
    /// </summary>
    public DateTime BeginTime { get; set; }

    /// <summary>
    /// 结束时间
    /// </summary>
    public DateTime? EndTime { get; set; }

}
