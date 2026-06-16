using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体
/// </summary>
public partial class DigitalEntityDto
{
    /// <summary>
    /// 数字孪生体主键
    /// </summary>
    public int DigitalEntityId { get; set; }

    /// <summary>
    /// 数字孪生体类型 ID
    /// </summary>
    public int DigitalEntityTypeId { get; set; }

    /// <summary>
    /// 数字孪生体类型编号
    /// </summary>
    public string DigitalEntityTypeCode { get; set; }

    /// <summary>
    /// 数字孪生体类型名称
    /// </summary>
    public string DigitalEntityTypeName { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }

    /// <summary>
    /// 参数项集合
    /// </summary>
    public virtual ICollection<DigitalEntityParamItemDto> DigitalEntityParamItem { get; set; } = new List<DigitalEntityParamItemDto>();

    /// <summary>
    /// 属性项集合
    /// </summary>
    public virtual ICollection<DigitalEntityPropItemDto> DigitalEntityPropItem { get; set; } = new List<DigitalEntityPropItemDto>();
}
