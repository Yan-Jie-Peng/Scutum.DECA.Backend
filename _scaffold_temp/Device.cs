using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Device
{
    public int DeviceId { get; set; }

    public int ChannelId { get; set; }

    public int DeviceTypeId { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string DeviceName { get; set; }

    public string DeviceModel { get; set; }

    public string DeviceSn { get; set; }

    /// <summary>
    /// 是否启用，默认True
    /// </summary>
    public bool IsEnable { get; set; }

    public string Memo { get; set; }

    public virtual Channel Channel { get; set; }

    public virtual DeviceType DeviceType { get; set; }

    public virtual ICollection<ModbusRtuDevice> ModbusRtuDevice { get; set; } = new List<ModbusRtuDevice>();

    public virtual ICollection<ModbusTcpDevice> ModbusTcpDevice { get; set; } = new List<ModbusTcpDevice>();

    public virtual ICollection<MqttDevice> MqttDevice { get; set; } = new List<MqttDevice>();

    public virtual ICollection<OpcUaDevice> OpcUaDevice { get; set; } = new List<OpcUaDevice>();

    public virtual ICollection<Tag> Tag { get; set; } = new List<Tag>();
}
