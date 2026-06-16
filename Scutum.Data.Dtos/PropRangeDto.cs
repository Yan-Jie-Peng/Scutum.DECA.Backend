using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 属性范围项
/// </summary>
public partial class PropRangeDto
{
    /// <summary>
    /// 属性范围主键 ID
    /// </summary>
    public int PropRangeId { get; set; }

    /// <summary>
    /// 属性 ID
    /// </summary>
    public int PropId { get; set; }

    /// <summary>
    /// 属性范围键
    /// </summary>
    public string PropKey { get; set; }

    /// <summary>
    /// 标准值
    /// </summary>
    public string PropStdValue { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    public string PropMinValue { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    public string PropMaxValue { get; set; }
}
