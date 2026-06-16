using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备参数项
/// </summary>
public partial class EqParamItemDto
{
    /// <summary>
    /// 参数项标识
    /// </summary>
    public int EqParamItemId { get; set; }

    /// <summary>
    /// 设备标识
    /// </summary>
    public int EqId { get; set; }

    /// <summary>
    /// 设备编码
    /// </summary>
    public string EqCode { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string EqName { get; set; }

    /// <summary>
    /// 参数标识
    /// </summary>
    public int ParamId { get; set; }

    /// <summary>
    /// 参数编码
    /// </summary>
    public string ParamCode { get; set; }

    /// <summary>
    /// 参数名称
    /// </summary>
    public string ParamName { get; set; }

    /// <summary>
    /// 参数分类编码
    /// </summary>
    public string ClassCode { get; set; }

    /// <summary>
    /// 标签标识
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
