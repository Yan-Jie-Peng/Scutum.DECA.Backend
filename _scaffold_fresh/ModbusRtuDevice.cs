using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ModbusRtuDevice
{
    public int ModbusRtuDeviceId { get; set; }

    public int DeviceId { get; set; }

    public string DtuId { get; set; }

    public int Station { get; set; }

    public virtual Device Device { get; set; }
}
