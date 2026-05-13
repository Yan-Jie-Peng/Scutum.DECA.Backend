using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkOrderTypeDto
{
    public int WorkOrderTypeId { get; set; }

    public string WorkOrderTypeCode { get; set; }

    public string WorkOrderTypeName { get; set; }

    public string Memo { get; set; }
}
