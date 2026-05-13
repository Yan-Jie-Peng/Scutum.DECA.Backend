using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class ToolingTypeDto
{
    public int ToolingTypeId { get; set; }

    public string ToolingTypeCode { get; set; }

    public string ToolingTypeName { get; set; }

    public bool HasStorage { get; set; }

    public bool HasLifetime { get; set; }

    public bool NeedSetup { get; set; }

    public bool NeedMaint { get; set; }

    public string Memo { get; set; }
}
