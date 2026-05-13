using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MfgOrderTypeDto
{
    public int MfgOrderTypeId { get; set; }

    public string MfgOrderTypeCode { get; set; }

    public string MfgOrderTypeName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<MfgOrderDto> MfgOrder { get; set; } = new List<MfgOrderDto>();

    public virtual ICollection<MfgOrderPropTmplDto> MfgOrderPropTmpl { get; set; } = new List<MfgOrderPropTmplDto>();
}
