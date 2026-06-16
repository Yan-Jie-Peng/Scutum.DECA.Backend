using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 参数范围项
/// </summary>
public partial class ParamRangeDto
{
    /// <summary>
    /// 参数范围主键 ID
    /// </summary>
    public int ParamRangeId { get; set; }

    /// <summary>
    /// 参数 ID
    /// </summary>
    public int ParamId { get; set; }

    /// <summary>
    /// 参数范围键
    /// </summary>
    public string ParamKey { get; set; }

    /// <summary>
    /// 标准值
    /// </summary>
    public string ParamStdValue { get; set; }

    /// <summary>
    /// 最小值
    /// </summary>
    public string ParamMinValue { get; set; }

    /// <summary>
    /// 最大值
    /// </summary>
    public string ParamMaxValue { get; set; }
}
