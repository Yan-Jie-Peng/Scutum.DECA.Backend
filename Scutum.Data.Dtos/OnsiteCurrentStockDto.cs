using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 现场当前库存
    /// </summary>
    public partial class OnsiteCurrentStockDto
    {
        public int OnsiteCurrentStockId { get; set; }

        public int MaterialId { get; set; }

        public int StorageZoneId { get; set; }

        public int StorageUnitId { get; set; }

        public int StorageCellId { get; set; }

        public string BatchNo { get; set; }

        public int Qty { get; set; }

        public string MaterialCode { get; set; }

        public string MaterialName { get; set; }

        public string StorageZoneCode { get; set; }

        public string StorageZoneName { get; set; }

        public string StorageUnitCode { get; set; }

        public string StorageUnitName { get; set; }
    }
}
