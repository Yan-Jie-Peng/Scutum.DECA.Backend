using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class SipPropDto
{
    public int SipPropId { get; set; }

    public int SipId { get; set; }

    public int PropId { get; set; }

    public string PropCode { get; set; }

    public string PropName { get; set; }

    public bool IsKey { get; set; }

    public string DefaultPropValue { get; set; }
}
