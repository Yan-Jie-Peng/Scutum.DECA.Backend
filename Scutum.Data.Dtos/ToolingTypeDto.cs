using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工装类型
/// </summary>
public partial class ToolingTypeDto
{
    /// <summary>
    /// 工装类型Id
    /// </summary>
    public int ToolingTypeId { get; set; }

    /// <summary>
    /// 工装类型编码
    /// </summary>
    public string ToolingTypeCode { get; set; }

    /// <summary>
    /// 工装类型名称
    /// </summary>
    public string ToolingTypeName { get; set; }

    /// <summary>
    /// 是否管理库存
    /// </summary>
    public bool HasStorage { get; set; }

    /// <summary>
    /// 是否需要上下机
    /// </summary>
    public bool NeedSetup { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
