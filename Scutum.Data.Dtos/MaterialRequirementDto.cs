using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 物料需求明细
    /// </summary>
    public partial class MaterialRequirementDto
    {
        /// <summary>
        /// 主键标识
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// 制造订单标识
        /// </summary>
        public int MfgOrderId { get; set; }

        /// <summary>
        /// 制造订单号
        /// </summary>
        public string MfgOrderNo { get; set; }

        /// <summary>
        /// 物料标识
        /// </summary>
        public int InventoryId { get; set; }

        /// <summary>
        /// 物料编码
        /// </summary>
        public string InventoryCode { get; set; }

        /// <summary>
        /// 物料名称
        /// </summary>
        public string InventoryName { get; set; }

        /// <summary>
        /// 物料单位ID
        /// </summary>
        public int InventoryUnitId { get; set; }
        /// <summary>
        /// 物料单位
        /// </summary>
        public string InventoryUnitName { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 需求数量
        /// </summary>
        public decimal RequestQty { get; set; }

        /// <summary>
        /// 需求时间
        /// </summary>
        public DateTime RequestAt { get; set; }

        /// <summary>
        /// 需求人用户标识
        /// </summary>
        public int RequestByUserID { get; set; }

        /// <summary>
        /// 需求人姓名
        /// </summary>
        public string RequestByUserName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }

        public string RequestNo { get; set; }
        public string RequestBiz { get; set; }

        public bool IsRecived { get; set; }
    }
}
