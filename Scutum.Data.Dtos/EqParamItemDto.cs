using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class EqParamItemDto
{
    public int EqParamItemId { get; set; }

    public int EqId { get; set; }

    public string EqCode { get; set; }

    public string EqName { get; set; }

    public int ParamId { get; set; }

    public string ParamCode { get; set; }

    public string ParamName { get; set; }

    public string ClassCode { get; set; }

    public int TagId { get; set; }

    public string TagName { get; set; }

    public string TagFullName { get; set; }

    public string TagValue { get; set; }

    public DateTime LastUpdateTime { get; set; }
}
