using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class QcOrderDetailDto
{
    public int QcOrderDetailId { get; set; }

    public int QcOrderId { get; set; }

    public decimal InspQty { get; set; }

    public decimal QualifiedQty { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<QcInspParamItemDto> QcInspParamItem { get; set; } = new List<QcInspParamItemDto>();

    public virtual ICollection<QcInspDefectItemDto> QcInspDefectItem { get; set; } = new List<QcInspDefectItemDto>();
}
