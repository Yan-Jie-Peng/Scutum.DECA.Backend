using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 现场库存记录
    /// </summary>
    public partial class OnsiteStockRecordDto
    {
        public int OnsiteStockRecordId { get; set; }

        public int OnsiteStockBizType { get; set; }

        public int StorageZoneId { get; set; }

        public int StorageUnitId { get; set; }

        public int StorageCellId { get; set; }

        public int MaterialId { get; set; }

        public string BatchNo { get; set; }

        public decimal Qty { get; set; }

        public int OpUserId { get; set; }

        public DateTime OpDateTime { get; set; }

        public string Memo { get; set; }

        public string MaterialCode { get; set; }

        public string MaterialName { get; set; }

        public string StorageZoneCode { get; set; }

        public string StorageZoneName { get; set; }

        public string StorageUnitCode { get; set; }

        public string StorageUnitName { get; set; }

        public string OpUserName { get; set; }
    }
}
