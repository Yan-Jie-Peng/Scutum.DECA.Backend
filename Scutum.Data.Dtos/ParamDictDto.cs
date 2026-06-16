using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 参数字典项
/// </summary>
public partial class ParamDictDto
{
    /// <summary>
    /// 参数字典主键 ID
    /// </summary>
    public int ParamDictId { get; set; }

    /// <summary>
    /// 参数 ID
    /// </summary>
    public int ParamId { get; set; }

    /// <summary>
    /// 参数字典键
    /// </summary>
    public string ParamKey { get; set; }

    /// <summary>
    /// 参数字典值
    /// </summary>
    public string ParamValue { get; set; }
}
