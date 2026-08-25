using System;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 物料收料记录
    /// </summary>
    public partial class MaterialReciveDto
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

        public int InventoryUnitId { get; set; }

        public string InventoryUnitName { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 收料数量
        /// </summary>
        public decimal ReceivedQty { get; set; }

        /// <summary>
        /// 收料时间
        /// </summary>
        public DateTime ReceivedAt { get; set; }

        /// <summary>
        /// 收料人用户标识
        /// </summary>
        public int ReceivedByUserID { get; set; }

        /// <summary>
        /// 收料人姓名
        /// </summary>
        public string ReceivedByUserName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
