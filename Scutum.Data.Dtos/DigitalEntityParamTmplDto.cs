using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体参数模板
/// </summary>
public partial class DigitalEntityParamTmplDto
{
    /// <summary>
    /// 数字孪生体参数模板主键
    /// </summary>
    public int DigitalEntityParamTmplId { get; set; }

    /// <summary>
    /// 数字孪生体类型 ID
    /// </summary>
    public int DigitalEntityTypeId { get; set; }

    /// <summary>
    /// 数字孪生体参数类型 ID
    /// </summary>
    public int DigitalEntityParamTypeId { get; set; }

    /// <summary>
    /// 数字孪生体参数分类 ID
    /// </summary>
    public int DigitalEntityParamClassId { get; set; }

    /// <summary>
    /// 数字孪生体参数分组 ID
    /// </summary>
    public int DigitalEntityParamGroupId { get; set; }

    /// <summary>
    /// 数字孪生体参数属性 ID
    /// </summary>
    public int DigitalEntityParamAttrId { get; set; }

    /// <summary>
    /// 参数 ID
    /// </summary>
    public int ParamId { get; set; }

    /// <summary>
    /// 参数编号
    /// </summary>
    public string ParamCode { get; set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    public string ParamName { get; set; }

    /// <summary>
    /// 是否关键参数
    /// </summary>
    public bool IsKey { get; set; }
}
