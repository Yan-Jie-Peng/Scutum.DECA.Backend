using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体参数属性
/// </summary>
public partial class DigitalEntityParamAttrDto
{
    /// <summary>
    /// 数字孪生体参数属性主键
    /// </summary>
    public int DigitalEntityParamAttrId { get; set; }

    /// <summary>
    /// 数字孪生体参数分类 ID
    /// </summary>
    public int DigitalEntityParamClassId { get; set; }

    /// <summary>
    /// 数字孪生体参数属性编号
    /// </summary>
    public string DigitalEntityParamAttrCode { get; set; }

    /// <summary>
    /// 数字孪生体参数属性名称
    /// </summary>
    public string DigitalEntityParamAttrName { get; set; }

    /// <summary>
    /// 数字孪生体参数属性图标
    /// </summary>
    public string DigitalEntityParamAttrIcon { get; set; }

    /// <summary>
    /// 参数模板集合
    /// </summary>
    public virtual ICollection<DigitalEntityParamTmplDto> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmplDto>();
}
