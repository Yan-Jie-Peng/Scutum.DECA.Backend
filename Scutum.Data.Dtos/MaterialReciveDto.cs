using System;

namespace Scutum.Data.Dtos
{
    public partial class MaterialReciveDto
    {
        public int Id { get; set; }
        public int MfgOrderId { get; set; }
        public string MfgOrderNo { get; set; }
        public int InventoryId { get; set; }
        public string InventoryCode { get; set; }
        public string InventoryName { get; set; }
        public string BatchNo { get; set; }
        public decimal ReceivedQty { get; set; }
        public DateTime ReceivedAt { get; set; }
        public int ReceivedByUserID { get; set; }
        public string ReceivedByUserName { get; set; }
        public string Memo { get; set; }
    }
}
