using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 标记值出现次数统计
/// </summary>
public partial class TagValueToCountDto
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
    /// 出现次数
    /// </summary>
    public int Count {  get; set; }

}
