using System;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 物料退料记录
    /// </summary>
    public partial class MaterialReturnDto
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
        /// 退料数量
        /// </summary>
        public decimal ReturnQty { get; set; }

        /// <summary>
        /// 退料原因
        /// </summary>
        public string ReturnReason { get; set; }

        /// <summary>
        /// 退料时间
        /// </summary>
        public DateTime ReturnAt { get; set; }

        /// <summary>
        /// 退料人用户标识
        /// </summary>
        public int ReturnByUserID { get; set; }

        /// <summary>
        /// 退料人姓名
        /// </summary>
        public string ReturnByUserName { get; set; }
    }
}
