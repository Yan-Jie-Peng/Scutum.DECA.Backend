using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体属性项
/// </summary>
public partial class DigitalEntityPropItemDto
{
    /// <summary>
    /// 数字孪生体属性项主键
    /// </summary>
    public int DigitalEntityPropItemId { get; set; }

    /// <summary>
    /// 数字孪生体 ID
    /// </summary>
    public int DigitalEntityId { get; set; }

    /// <summary>
    /// 属性 ID
    /// </summary>
    public int PropId { get; set; }

    /// <summary>
    /// 属性编号
    /// </summary>
    public string PropCode { get; set; }

    /// <summary>
    /// 属性名称
    /// </summary>
    public string PropName { get; set; }

    /// <summary>
    /// 属性值
    /// </summary>
    public string PropValue { get; set; }
}
