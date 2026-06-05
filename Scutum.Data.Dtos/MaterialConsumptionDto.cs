using System;

namespace Scutum.Data.Dtos
{
    public partial class MaterialConsumptionDto
    {
        public int Id { get; set; }
        public int MfgOrderId { get; set; }
        public string MfgOrderNo { get; set; }
        public int InventoryId { get; set; }
        public string InventoryCode { get; set; }
        public string InventoryName { get; set; }
        public string BatchNo { get; set; }
        public decimal ConsumedQty { get; set; }
        public int ConsumptionMode { get; set; }
        public DateTime ConsumedAt { get; set; }
        public int ConsumedByUserID { get; set; }
        public string ConsumedByUserName { get; set; }
        public string Memo { get; set; }
    }
}
