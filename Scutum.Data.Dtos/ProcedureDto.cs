using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ProcedureDto
{
    public int ProcedureId { get; set; }

    public int WorkCenterId { get; set; }

    public string WorkCenterCode { get; set; }

    public string WorkCenterName { get; set; }

    public string ProcedureName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<ProcedureTagDto> ProcedureTag { get; set; } = new List<ProcedureTagDto>();
}
