using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DigitalEntityTypeDto
{
    public int DigitalEntityTypeId { get; set; }

    public string DigitalEntityTypeCode { get; set; }

    public string DigitalEntityTypeName { get; set; }

    public string DigitalEntityTypeIcon { get; set; }

    public int DigitalEntityBizType { get; set; }

    public string Memo { get; set; }

}
