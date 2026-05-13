using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class StorageZoneDto
{
    public int StorageZoneId { get; set; }

    public int AreaId { get; set; }
    public string AreaName { get; set; }

    public string StorageZoneCode { get; set; }

    public string StorageZoneName { get; set; }

    public bool HasStorageUnit { get; set; }

    public bool IsDisable { get; set; }

    public string Memo { get; set; }

    public virtual AreaDto Area { get; set; }

    public virtual ICollection<StorageUnitDto> StorageUnit { get; set; } = new List<StorageUnitDto>();
}
