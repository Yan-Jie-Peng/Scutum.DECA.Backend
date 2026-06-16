using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 存储单元
/// </summary>
public partial class StorageUnitDto
{
    /// <summary>
    /// 存储单元 ID
    /// </summary>
    public int StorageUnitId { get; set; }

    /// <summary>
    /// 存储区域 ID
    /// </summary>
    public int StorageZoneId { get; set; }

    /// <summary>
    /// 存储单元名称
    /// </summary>
    public string StorageUnitName { get; set; }

    /// <summary>
    /// 存储行数
    /// </summary>
    public int StorageRowCount { get; set; }

    /// <summary>
    /// 存储列数
    /// </summary>
    public int StorageColCount { get; set; }

    /// <summary>
    /// 深度
    /// </summary>
    public decimal Depth { get; set; }

    /// <summary>
    /// 宽度
    /// </summary>
    public decimal Width { get; set; }

    /// <summary>
    /// 高度
    /// </summary>
    public decimal Height { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 存储格集合
    /// </summary>
    public virtual ICollection<StorageCellDto> StorageCell { get; set; } = new List<StorageCellDto>();

    /// <summary>
    /// 所属存储区域
    /// </summary>
    public virtual StorageZoneDto StorageZone { get; set; }
}
