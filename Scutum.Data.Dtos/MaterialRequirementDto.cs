using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 物料需求明细
    /// </summary>
    public partial class MaterialRequirementDto
    {
        public int Id { get; set; }
        public int MfgOrderId { get; set; }
        public string MfgOrderNo { get; set; }
        public int InventoryId { get; set; }
        public string InventoryCode { get; set; }
        public string InventoryName { get; set; }
        public string BatchNo { get; set; }
        public decimal RequestQty { get; set; }
        public DateTime RequestAt { get; set; }
        public int RequestByUserID { get; set; }
        public string RequestByUserName { get; set; }
        public string Memo { get; set; }
    }
}
