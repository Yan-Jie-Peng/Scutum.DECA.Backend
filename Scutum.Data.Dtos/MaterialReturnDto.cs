using System;

namespace Scutum.Data.Dtos
{
    public partial class MaterialReturnDto
    {
        public int Id { get; set; }
        public int MfgOrderId { get; set; }
        public string MfgOrderNo { get; set; }
        public int InventoryId { get; set; }
        public string InventoryCode { get; set; }
        public string InventoryName { get; set; }
        public string BatchNo { get; set; }
        public decimal ReturnQty { get; set; }
        public string ReturnReason { get; set; }
        public DateTime ReturnAt { get; set; }
        public int ReturnByUserID { get; set; }
        public string ReturnByUserName { get; set; }
    }
}
