using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MaterialReqToOsr
{
    public int Id { get; set; }

    public int MaterialReqDetailId { get; set; }

    public int OnsiteStockRecordId { get; set; }

    public virtual MaterialReqDetail MaterialReqDetail { get; set; }

    public virtual OnsiteStockRecord OnsiteStockRecord { get; set; }
}
