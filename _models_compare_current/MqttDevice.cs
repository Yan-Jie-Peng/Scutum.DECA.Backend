using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MqttDevice
{
    public int MqttDeviceId { get; set; }

    public int DeviceId { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    public virtual Device Device { get; set; }
}
