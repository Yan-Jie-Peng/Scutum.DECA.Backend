using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 工装出入库记录
/// </summary>
public partial class ToolingStockRecordDto
{
    /// <summary>
    /// 工装库存记录Id
    /// </summary>
    public int ToolingStockRecordId { get; set; }

    /// <summary>
    /// 工装库存业务类型
    /// </summary>
    public int ToolingStockBizType { get; set; }

    /// <summary>
    /// 工装Id
    /// </summary>
    public int ToolingId { get; set; }

    /// <summary>
    /// 工装编码
    /// </summary>
    public string ToolingCode { get; set; }

    /// <summary>
    /// 工装名称
    /// </summary>
    public string ToolingName { get; set; }

    /// <summary>
    /// 操作人Id
    /// </summary>
    public int OperatedBy { get; set; }

    /// <summary>
    /// 操作人姓名
    /// </summary>
    public string OperatedByName { get; set; }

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
    /// 操作时间
    /// </summary>
    public DateTime OperatedAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
    public int AreaId { get; set; }

    public string AreaCode { get; set; }

    public string AreaName { get; set; }
}
