using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 设备标签模板
/// </summary>
public partial class DeviceTagTmplDto
{
    /// <summary>
    /// 设备标签模板主键
    /// </summary>
    public int DeviceTagTmplId { get; set; }

    /// <summary>
    /// 设备类型 ID
    /// </summary>
    public int DeviceTypeId { get; set; }

    /// <summary>
    /// 标签类型
    /// </summary>
    public int TagType { get; set; }

    /// <summary>
    /// 标签名称
    /// </summary>
    public string TagName { get; set; }

    /// <summary>
    /// 标签主题
    /// </summary>
    public string TagTopic { get; set; }

    /// <summary>
    /// 标签地址
    /// </summary>
    public string TagAddress { get; set; }

    /// <summary>
    /// 计算方式
    /// </summary>
    public int CalcMethod { get; set; }

    /// <summary>
    /// 计算表达式
    /// </summary>
    public string CalcExpression { get; set; }

    /// <summary>
    /// 读写类型
    /// </summary>
    public int RwType { get; set; }

    /// <summary>
    /// 值类型
    /// </summary>
    public int ValueType { get; set; }

    /// <summary>
    /// 默认值
    /// </summary>
    public string DefaultValue { get; set; }

    /// <summary>
    /// 上传方式
    /// </summary>
    public int UploadMethod { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
