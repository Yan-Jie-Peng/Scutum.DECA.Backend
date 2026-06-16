using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// 标记历史值
/// </summary>
public partial class TagValueDto
{
    /// <summary>
    /// 时间戳
    /// </summary>
    public DateTime Timestamp { get; set; }

    /// <summary>
    /// 标记Id
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 标记值
    /// </summary>
    public string TagValue { get; set; }
}
