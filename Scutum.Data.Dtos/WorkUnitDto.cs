using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkUnitDto
{
    public int WorkUnitId { get; set; }

    public int WorkCenterId { get; set; }
    public string WorkCenterName { get; set; }

    public int WorkUnitGroupId { get; set; }

    public string WorkUnitCode { get; set; }

    public string WorkUnitName { get; set; }

    public string Memo { get; set; }
}
