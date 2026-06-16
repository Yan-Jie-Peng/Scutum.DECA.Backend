using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 现场库存记录
    /// </summary>
    public partial class OnsiteStockRecordDto
    {
        /// <summary>
        /// 现场库存记录主键 ID
        /// </summary>
        public int OnsiteStockRecordId { get; set; }

        /// <summary>
        /// 现场库存业务类型
        /// </summary>
        public int OnsiteStockBizType { get; set; }

        /// <summary>
        /// 存储区域 ID
        /// </summary>
        public int StorageZoneId { get; set; }

        /// <summary>
        /// 存储单元 ID
        /// </summary>
        public int StorageUnitId { get; set; }

        /// <summary>
        /// 存储格 ID
        /// </summary>
        public int StorageCellId { get; set; }

        /// <summary>
        /// 物料 ID
        /// </summary>
        public int MaterialId { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public decimal Qty { get; set; }

        /// <summary>
        /// 操作人 ID
        /// </summary>
        public int OpUserId { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        public DateTime OpDateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string MaterialCode { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string MaterialName { get; set; }

        /// <summary>
        /// 存储区域编码
        /// </summary>
        public string StorageZoneCode { get; set; }

        /// <summary>
        /// 存储区域名称
        /// </summary>
        public string StorageZoneName { get; set; }

        /// <summary>
        /// 存储单元编码
        /// </summary>
        public string StorageUnitCode { get; set; }

        /// <summary>
        /// 存储单元名称
        /// </summary>
        public string StorageUnitName { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string OpUserName { get; set; }
    }
}
