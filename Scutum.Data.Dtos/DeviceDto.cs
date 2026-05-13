using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

public partial class DeviceDto
{
    public int DeviceId { get; set; }

    public int ChannelId { get; set; }

    public string ChannelName { get; set; }

    public int DeviceTypeId { get; set; }

    public string DeviceTypeName { get; set; }

    public int CommPortocol { get; set; }

    public string DeviceName { get; set; }

    public string DeviceModel { get; set; }

    public string DeviceSn { get; set; }

    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    public ModbusRtuDeviceDto ModbusRtuDevice { get; set; }

    public ModbusTcpDeviceDto ModbusTcpDevice { get; set; }

    public MqttDeviceDto MqttDevice { get; set; }

    public OpcUaDeviceDto OpcUaDevice { get; set; } 
}

public partial class ModbusRtuDeviceDto
{
    public int ModbusRtuDeviceId { get; set; }

    public int DeviceId { get; set; }

    public string DtuId { get; set; }

    public int Station { get; set; }
}

public partial class ModbusTcpDeviceDto
{
    public int ModbusTcpDeviceId { get; set; }

    public int DeviceId { get; set; }

    public int Station { get; set; }
}

public partial class MqttDeviceDto
{
    public int MqttDeviceId { get; set; }

    public int DeviceId { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }
}

public partial class OpcUaDeviceDto
{
    public int OpcUaDeviceId { get; set; }

    public int DeviceId { get; set; }

    public bool EnableEndpointUrl { get; set; }

    public string EndpointUrl { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    public int SecurityMode { get; set; }

    public int AuthMode { get; set; }

    public string CertificateFile { get; set; }

    public string PrivateKeyFile { get; set; }

    public int MaxNodesPerRead { get; set; }

    public bool EnableSubscription { get; set; }

    public int PublishingInterval { get; set; }
}


