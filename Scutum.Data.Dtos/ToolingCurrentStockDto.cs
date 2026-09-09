using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工装当前库存
/// </summary>
public partial class ToolingCurrentStockDto
{
    /// <summary>
    /// 工装当前库存Id
    /// </summary>
    public int ToolingCurrentStockId { get; set; }

    /// <summary>
    /// 工装Id
    /// </summary>
    public int ToolingId { get; set; }

    public string ToolingCode { get; set; }

    public string ToolingName { get; set; }

    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }

    /// <summary>
    /// 存储区域Id
    /// </summary>
    public int StorageZoneId { get; set; }

    /// <summary>
    /// 存储区域编码
    /// </summary>
    public string StorageZoneCode { get; set; }

    /// <summary>
    /// 存储区域名称
    /// </summary>
    public string StorageZoneName { get; set; }

    /// <summary>
    /// 存储单元Id
    /// </summary>
    public int StorageUnitId { get; set; }

    /// <summary>
    /// 存储单元名称
    /// </summary>
    public string StorageUnitName { get; set; }

    /// <summary>
    /// 存储货位Id
    /// </summary>
    public int StorageCellId { get; set; }

    /// <summary>
    /// 存储货位名称
    /// </summary>
    public string StorageCellName { get; set; }

    /// <summary>
    /// 数量
    /// </summary>
    public int Qty { get; set; }
}
