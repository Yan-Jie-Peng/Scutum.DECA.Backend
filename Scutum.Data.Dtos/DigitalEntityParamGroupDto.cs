using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体参数分组
/// </summary>
public partial class DigitalEntityParamGroupDto
{
    /// <summary>
    /// 数字孪生体参数分组主键
    /// </summary>
    public int DigitalEntityParamGroupId { get; set; }

    /// <summary>
    /// 数字孪生体参数分类 ID
    /// </summary>
    public int DigitalEntityParamClassId { get; set; }

    /// <summary>
    /// 数字孪生体参数分组编号
    /// </summary>
    public string DigitalEntityParamGroupCode { get; set; }

    /// <summary>
    /// 数字孪生体参数分组名称
    /// </summary>
    public string DigitalEntityParamGroupName { get; set; }

    /// <summary>
    /// 数字孪生体参数分组图标
    /// </summary>
    public string DigitalEntityParamGroupIcon { get; set; }

    /// <summary>
    /// 参数分类
    /// </summary>
    public virtual DigitalEntityParamClassDto DigitalEntityParamClass { get; set; }

    /// <summary>
    /// 参数模板集合
    /// </summary>
    public virtual ICollection<DigitalEntityParamTmplDto> DigitalEntityParamTmpl { get; set; } = new List<DigitalEntityParamTmplDto>();
}
