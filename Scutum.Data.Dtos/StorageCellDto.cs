using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 存储格
/// </summary>
public partial class StorageCellDto
{
    /// <summary>
    /// 存储格 ID
    /// </summary>
    public int StorageCellId { get; set; }

    /// <summary>
    /// 存储单元 ID
    /// </summary>
    public int StorageUnitId { get; set; }

    /// <summary>
    /// 存储格名称
    /// </summary>
    public string StorageCellName { get; set; }

    /// <summary>
    /// 存储格顶部索引
    /// </summary>
    public int StorageTopIndex { get; set; }

    /// <summary>
    /// 存储格左侧索引
    /// </summary>
    public int StorageLeftIndex { get; set; }

    /// <summary>
    /// 存储格右侧索引
    /// </summary>
    public int StorageRightIndex { get; set; }

    /// <summary>
    /// 存储格底部索引
    /// </summary>
    public int StorageBottomIndex { get; set; }

    /// <summary>
    /// 所属存储单元
    /// </summary>
    public virtual StorageUnitDto StorageUnit { get; set; }
}
