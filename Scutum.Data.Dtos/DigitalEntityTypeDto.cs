using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 数字孪生体类型
/// </summary>
public partial class DigitalEntityTypeDto
{
    /// <summary>
    /// 数字孪生体类型主键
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
    /// 数字孪生体类型图标
    /// </summary>
    public string DigitalEntityTypeIcon { get; set; }

    /// <summary>
    /// 数字孪生体业务类型
    /// </summary>
    public int DigitalEntityBizType { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

}
