using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 现场存储区域
/// </summary>
public partial class OnsiteStorageZoneDto
{
    /// <summary>
    /// 现场存储区域主键 ID
    /// </summary>
    public int OnsiteStorageZoneId { get; set; }

    /// <summary>
    /// 存储区域 ID
    /// </summary>
    public int StorageZoneId { get; set; }

    /// <summary>
    /// 是否共享
    /// </summary>
    public bool IsShared { get; set; }

    /// <summary>
    /// 工作中心 ID
    /// </summary>
    public int WorkCenterId { get; set; }
}
