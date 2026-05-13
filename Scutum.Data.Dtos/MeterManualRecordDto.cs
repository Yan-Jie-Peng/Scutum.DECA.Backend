using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class MeterManualRecordDto
{
    public int MeterManualRecordId { get; set; }

    public int MeterId { get; set; }

    public string MeterCode { get; set; }

    public string MeterName { get; set; }

    public decimal InputValue { get; set; }

    public DateTime RecordDateTime { get; set; }

    public string Memo { get; set; }
}
