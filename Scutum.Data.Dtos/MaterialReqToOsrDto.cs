using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 物料需求与现场库存记录关联
    /// </summary>
    public partial class MaterialReqToOsrDto
    {
        public int Id { get; set; }

        public int MaterialReqDetailId { get; set; }

        public int OnsiteStockRecordId { get; set; }
    }
}
