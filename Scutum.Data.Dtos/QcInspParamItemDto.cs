using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class QcInspParamItemDto
{
    public int QcInspParamItemId { get; set; }

    public int QcOrderDetailId { get; set; }

    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public string ParamValue { get; set; }
}
