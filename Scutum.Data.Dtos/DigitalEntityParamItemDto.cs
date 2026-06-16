using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体参数项
/// </summary>
public partial class DigitalEntityParamItemDto
{
    /// <summary>
    /// 数字孪生体参数项主键
    /// </summary>
    public int DigitalEntityParamItemId { get; set; }

    /// <summary>
    /// 数字孪生体参数类型 ID
    /// </summary>
    public int DigitalEntityParamTypeId { get; set; }

    /// <summary>
    /// 数字孪生体 ID
    /// </summary>
    public int DigitalEntityId { get; set; }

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
    /// 标签 ID
    /// </summary>
    public int TagId { get; set; }

    /// <summary>
    /// 标签名称
    /// </summary>
    public string TagName { get; set; }

    /// <summary>
    /// 标签全名
    /// </summary>
    public string TagFullName { get; set; }

    /// <summary>
    /// 标签当前值
    /// </summary>
    public string TagValue { get; set; }

    /// <summary>
    /// 最后更新时间
    /// </summary>
    public DateTime LastUpdateTime { get; set; }
}
