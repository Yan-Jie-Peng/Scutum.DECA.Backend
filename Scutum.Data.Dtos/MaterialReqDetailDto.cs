using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 物料需求明细
    /// </summary>
    public partial class MaterialReqDetailDto
    {
        public int MaterialReqDetailId { get; set; }

        public int MaterialReqId { get; set; }

        public int WorkOrderId { get; set; }

        public string WorkOrderNo { get; set; }

        public int MaterialId { get; set; }

        public string MaterialCode { get; set; }

        public string MaterialName { get; set; }

        public string BatchNo { get; set; }

        public decimal Qty { get; set; }

        public string Memo { get; set; }
    }
}
