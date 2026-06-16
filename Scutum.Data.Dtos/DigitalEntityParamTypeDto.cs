using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体参数类型
/// </summary>
public partial class DigitalEntityParamTypeDto
{
    /// <summary>
    /// 数字孪生体参数类型主键
    /// </summary>
    public int DigitalEntityParamTypeId { get; set; }

    /// <summary>
    /// 数字孪生体参数类型编号
    /// </summary>
    public string DigitalEntityParamTypeCode { get; set; }

    /// <summary>
    /// 数字孪生体参数类型名称
    /// </summary>
    public string DigitalEntityParamTypeName { get; set; }

    /// <summary>
    /// 数字孪生体参数类型图标
    /// </summary>
    public string DigitalEntityParamTypeIcon { get; set; }

    /// <summary>
    /// 参数分类集合
    /// </summary>
    public virtual ICollection<DigitalEntityParamClassDto> DigitalEntityParamClass { get; set; } = new List<DigitalEntityParamClassDto>();

    /// <summary>
    /// 参数模板集合
    /// </summary>
    public virtual ICollection<DigitalEntityParamTmplDto> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmplDto>();
}
