using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 属性字典项
/// </summary>
public partial class PropDictDto
{
    /// <summary>
    /// 属性字典主键 ID
    /// </summary>
    public int PropDictId { get; set; }

    /// <summary>
    /// 属性 ID
    /// </summary>
    public int PropId { get; set; }

    /// <summary>
    /// 属性字典键
    /// </summary>
    public string PropKey { get; set; }

    /// <summary>
    /// 属性字典值
    /// </summary>
    public string PropValue { get; set; }
}
