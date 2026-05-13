using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class WorkGroupDto
{
    public int WorkGroupId { get; set; }

    public string WorkGroupCode { get; set; }

    public string WorkGroupName { get; set; }

    public string Memo { get; set; }
}
