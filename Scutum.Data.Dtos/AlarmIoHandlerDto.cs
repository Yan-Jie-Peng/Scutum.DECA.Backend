using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class AlarmIoHandlerDto
{
    public int AlarmIoHandlerId { get; set; }

    public int AlarmId { get; set; }

    public int TagId { get; set; }

    public string TagFullName { get; set; }

    public string TagValue { get; set; }
}
