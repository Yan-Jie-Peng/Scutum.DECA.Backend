using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 现场当前库存
    /// </summary>
    public partial class OnsiteCurrentStockDto
    {
        /// <summary>
        /// 现场当前库存主键 ID
        /// </summary>
        public int OnsiteCurrentStockId { get; set; }

        /// <summary>
        /// 物料 ID
        /// </summary>
        public int MaterialId { get; set; }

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
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 库存数量
        /// </summary>
        public int Qty { get; set; }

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
    }
}
