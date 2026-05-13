using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class AlarmSourceDto
{
    public int AlarmSourceId { get; set; }

    public int AlarmSourceType { get; set; }

    public string AlarmSourceName { get; set; }

    public string Memo { get; set; }
}
