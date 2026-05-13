using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class OrganizationDto
{
    public int OrgId { get; set; }

    public int OrgType { get; set; }

    public string OrgCode { get; set; }

    public string OrgName { get; set; }

    public string Memo { get; set; }
}
