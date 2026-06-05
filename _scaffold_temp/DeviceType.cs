using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class DeviceType
{
    public int DeviceTypeId { get; set; }

    /// <summary>
    /// 通道类型（Serial,TCP/IP）
    /// </summary>
    public int ChannelType { get; set; }

    public string DeviceTypeCode { get; set; }

    public string DeviceTypeName { get; set; }

    /// <summary>
    /// 通信协议OpcUa\Mqtt\ModbusRtu
    /// </summary>
    public int CommPortocol { get; set; }

    public string Manufacturer { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Device> Device { get; set; } = new List<Device>();

    public virtual ICollection<DeviceTagTmpl> DeviceTagTmpl { get; set; } = new List<DeviceTagTmpl>();
}
