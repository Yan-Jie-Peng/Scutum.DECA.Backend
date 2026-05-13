using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class SipBizTypeDto
{
    public int SipBizTypeId { get; set; }

    public int SipType { get; set; }

    public string SipBizTypeCode { get; set; }

    public string SipBizTypeName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<SipDto> Sip { get; set; } = new List<SipDto>();
}
