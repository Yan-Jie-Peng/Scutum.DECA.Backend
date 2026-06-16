using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工装类型允许的存储库区
/// </summary>
public partial class ToolingStorageZoneDto
{
    /// <summary>
    /// 工装存储库区主键 ID
    /// </summary>
    public int ToolingStorageZoneId { get; set; }

    /// <summary>
    /// 工装类型 ID
    /// </summary>
    public int ToolingTypeId { get; set; }

    /// <summary>
    /// 存储库区 ID
    /// </summary>
    public int StorageZoneId { get; set; }

    /// <summary>
    /// 存储库区编码
    /// </summary>
    public string StorageZoneCode { get; set; }

    /// <summary>
    /// 存储库区名称
    /// </summary>
    public string StorageZoneName { get; set; }
}
