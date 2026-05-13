using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 现场存储物料定义
    /// </summary>
    public partial class OnsiteStorageMateriaDefDto
    {
        public int Id { get; set; }

        public int StorageZoneId { get; set; }

        public int StorageUnitId { get; set; }

        public int StorageCellId { get; set; }

        public int MaterialId { get; set; }

        public decimal MaxQty { get; set; }

        public string MaterialCode { get; set; }

        public string MaterialName { get; set; }

        public string StorageZoneCode { get; set; }

        public string StorageZoneName { get; set; }

        public string StorageUnitCode { get; set; }

        public string StorageUnitName { get; set; }
    }
}
