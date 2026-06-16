using System;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 物料耗用记录
    /// </summary>
    public partial class MaterialConsumptionDto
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
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 耗用数量
        /// </summary>
        public decimal ConsumedQty { get; set; }

        /// <summary>
        /// 耗用模式
        /// </summary>
        public int ConsumptionMode { get; set; }

        /// <summary>
        /// 耗用时间
        /// </summary>
        public DateTime ConsumedAt { get; set; }

        /// <summary>
        /// 耗用人用户标识
        /// </summary>
        public int ConsumedByUserID { get; set; }

        /// <summary>
        /// 耗用人姓名
        /// </summary>
        public string ConsumedByUserName { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
