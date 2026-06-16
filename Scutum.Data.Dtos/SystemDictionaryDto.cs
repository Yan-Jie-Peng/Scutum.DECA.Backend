using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 系统字典项
/// </summary>
public class SystemDictionaryDto
{
    /// <summary>
    /// 字典键
    /// </summary>
    public string Key { get; set; }

    /// <summary>
    /// 字典值
    /// </summary>
    public string Value { get; set; }

    /// <summary>
    /// 描述
    /// </summary>
    public string Description { get; set; }
}
