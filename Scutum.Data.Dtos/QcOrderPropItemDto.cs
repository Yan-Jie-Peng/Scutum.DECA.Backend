using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class QcOrderPropItemDto
{
    public int QcOrderPropItemId { get; set; }

    public int QcOrderId { get; set; }

    public int PropId { get; set; }

    public string PropCode { get; set; }

    public string PropName { get; set; }

    public string PropValue { get; set; }
}
