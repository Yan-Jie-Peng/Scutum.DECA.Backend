using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class ModbusTcpDevice
{
    public int ModbusTcpDeviceId { get; set; }

    public int DeviceId { get; set; }

    public int Station { get; set; }

    public virtual Device Device { get; set; }
}
