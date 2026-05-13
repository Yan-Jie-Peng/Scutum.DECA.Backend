using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class SipInspDefectDto
{
    public int SipInspDefectId { get; set; }

    public int SipId { get; set; }

    public int InspDefectId { get; set; }

    public string InspDefectCode { get; set; }

    public string InspDefectName { get; set; }
}
