using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体参数分类
/// </summary>
public partial class DigitalEntityParamClassDto
{
    /// <summary>
    /// 数字孪生体参数分类主键
    /// </summary>
    public int DigitalEntityParamClassId { get; set; }

    /// <summary>
    /// 数字孪生体参数类型 ID
    /// </summary>
    public int DigitalEntityParamTypeId { get; set; }

    /// <summary>
    /// 数字孪生体参数分类编号
    /// </summary>
    public string DigitalEntityParamClassCode { get; set; }

    /// <summary>
    /// 数字孪生体参数分类名称
    /// </summary>
    public string DigitalEntityParamClassName { get; set; }

    /// <summary>
    /// 数字孪生体参数分类图标
    /// </summary>
    public string DigitalEntityParamClassIcon { get; set; }

    /// <summary>
    /// 参数属性集合
    /// </summary>
    public virtual ICollection<DigitalEntityParamAttrDto> DigitalEntityParamAttr { get; set; } = new List<DigitalEntityParamAttrDto>();

    /// <summary>
    /// 参数分组集合
    /// </summary>
    public virtual ICollection<DigitalEntityParamGroupDto> DigitalEntityParamGroup { get; set; } = new List<DigitalEntityParamGroupDto>();

    /// <summary>
    /// 参数模板集合
    /// </summary>
    public virtual ICollection<DigitalEntityParamTmplDto> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmplDto>();

    /// <summary>
    /// 参数类型
    /// </summary>
    public virtual DigitalEntityParamTypeDto DigitalEntityParamType { get; set; }
}
