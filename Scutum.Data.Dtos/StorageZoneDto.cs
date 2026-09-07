using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 存储区域
/// </summary>
public partial class StorageZoneDto
{
    /// <summary>
    /// 存储区域 ID
    /// </summary>
    public int StorageZoneId { get; set; }

    /// <summary>
    /// 区域 ID
    /// </summary>
    public int AreaId { get; set; }

    /// <summary>
    /// 区域名称
    /// </summary>
    public string AreaName { get; set; }

    /// <summary>
    /// 存储区域编码
    /// </summary>
    public string StorageZoneCode { get; set; }

    /// <summary>
    /// 存储区域名称
    /// </summary>
    public string StorageZoneName { get; set; }

    /// <summary>
    /// 是否包含存储单元
    /// </summary>
    public bool HasStorageUnit { get; set; }

    /// <summary>
    /// 是否禁用
    /// </summary>
    public bool IsDisable { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
    public int StorageType { get; set; }
    /// <summary>
    /// 所属区域
    /// </summary>
    public virtual AreaDto Area { get; set; }

    /// <summary>
    /// 存储单元集合
    /// </summary>
    public virtual ICollection<StorageUnitDto> StorageUnit { get; set; } = new List<StorageUnitDto>();
}
