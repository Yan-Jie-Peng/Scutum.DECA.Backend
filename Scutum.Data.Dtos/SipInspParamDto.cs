using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class SipInspParamDto
{
    public int SipInspParamId { get; set; }

    public int SipId { get; set; }

    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public int ParamSN { get; set; }

    public string StandardValue { get; set; }

    public string LowerLimitValue { get; set; }

    public string UpperLimitValue { get; set; }

    public bool IsKey { get; set; }

    public string Memo { get; set; }
}
