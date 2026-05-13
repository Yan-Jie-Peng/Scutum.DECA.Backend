using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityParamTmplDto
{
    public int DigitalEntityParamTmplId { get; set; }

    public int DigitalEntityTypeId { get; set; }

    public int DigitalEntityParamTypeId { get; set; }

    public int DigitalEntityParamClassId { get; set; }

    public int DigitalEntityParamGroupId { get; set; }

    public int DigitalEntityParamAttrId { get; set; }

    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public bool IsKey { get; set; }
}
