using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityParamItemDto
{
    public int DigitalEntityParamItemId { get; set; }

    public int DigitalEntityParamTypeId { get; set; }

    public int DigitalEntityId { get; set; }

    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public int TagId { get; set; }

    public string TagName { get; set; }

    public string TagFullName { get; set; }

    public string TagValue { get; set; }

    public DateTime LastUpdateTime { get; set; }
}
