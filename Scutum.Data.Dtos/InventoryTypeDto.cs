using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 物料类型
/// </summary>
public partial class InventoryTypeDto
{
    /// <summary>
    /// 物料类型标识
    /// </summary>
    public int InventoryTypeId { get; set; }

    /// <summary>
    /// 物料类型编码
    /// </summary>
    public string InventoryTypeCode { get; set; }

    /// <summary>
    /// 物料类型名称
    /// </summary>
    public string InventoryTypeName { get; set; }

    /// <summary>
    /// 物料类型图标
    /// </summary>
    public string InventoryTypeIcon { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
