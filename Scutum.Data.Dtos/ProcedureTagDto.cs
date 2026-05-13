using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ProcedureTagDto
{
    public int ProcedureTagId { get; set; }

    public int ProcedureModelType { get; set; }

    public int ProcedureModelId { get; set; }

    public int TagId { get; set; }

    public string TagName { get; set; }

    public int ParamId { get; set; }

    public string ParamName { get; set; }
}
