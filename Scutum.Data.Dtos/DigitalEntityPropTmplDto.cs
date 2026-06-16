using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体属性模板
/// </summary>
public partial class DigitalEntityPropTmplDto
{
    /// <summary>
    /// 数字孪生体属性模板主键
    /// </summary>
    public int DigitalEntityPropTmplId { get; set; }

    /// <summary>
    /// 数字孪生体类型 ID
    /// </summary>
    public int DigitalEntityTypeId { get; set; }

    /// <summary>
    /// 属性 ID
    /// </summary>
    public int PropId { get; set; }

    /// <summary>
    /// 是否关键属性
    /// </summary>
    public bool IsKey { get; set; }

    /// <summary>
    /// 数字孪生体类型
    /// </summary>
    public virtual DigitalEntityTypeDto DigitalEntityType { get; set; }

    /// <summary>
    /// 属性定义
    /// </summary>
    public virtual PropDto Prop { get; set; }
}
