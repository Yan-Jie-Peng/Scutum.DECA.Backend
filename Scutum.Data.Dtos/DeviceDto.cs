using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 通信设备
/// </summary>
public partial class DeviceDto
{
    /// <summary>
    /// 设备主键
    /// </summary>
    public int DeviceId { get; set; }

    /// <summary>
    /// 通道 ID
    /// </summary>
    public int ChannelId { get; set; }

    /// <summary>
    /// 通道名称
    /// </summary>
    public string ChannelName { get; set; }

    /// <summary>
    /// 设备类型 ID
    /// </summary>
    public int DeviceTypeId { get; set; }

    /// <summary>
    /// 设备类型名称
    /// </summary>
    public string DeviceTypeName { get; set; }

    /// <summary>
    /// 通信协议
    /// </summary>
    public int CommPortocol { get; set; }

    /// <summary>
    /// 设备名称
    /// </summary>
    public string DeviceName { get; set; }

    /// <summary>
    /// 设备型号
    /// </summary>
    public string DeviceModel { get; set; }

    /// <summary>
    /// 设备序列号
    /// </summary>
    public string DeviceSn { get; set; }

    /// <summary>
    /// 是否启用，默认 True
    /// </summary>
    public bool IsEnable { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// Modbus RTU 设备配置
    /// </summary>
    public ModbusRtuDeviceDto ModbusRtuDevice { get; set; }

    /// <summary>
    /// Modbus TCP 设备配置
    /// </summary>
    public ModbusTcpDeviceDto ModbusTcpDevice { get; set; }

    /// <summary>
    /// MQTT 设备配置
    /// </summary>
    public MqttDeviceDto MqttDevice { get; set; }

    /// <summary>
    /// OPC UA 设备配置
    /// </summary>
    public OpcUaDeviceDto OpcUaDevice { get; set; } 
}

/// <summary>
/// Modbus RTU 设备配置
/// </summary>
public partial class ModbusRtuDeviceDto
{
    /// <summary>
    /// Modbus RTU 设备主键
    /// </summary>
    public int ModbusRtuDeviceId { get; set; }

    /// <summary>
    /// 设备 ID
    /// </summary>
    public int DeviceId { get; set; }

    /// <summary>
    /// DTU 标识
    /// </summary>
    public string DtuId { get; set; }

    /// <summary>
    /// 从站地址
    /// </summary>
    public int Station { get; set; }
}

/// <summary>
/// Modbus TCP 设备配置
/// </summary>
public partial class ModbusTcpDeviceDto
{
    /// <summary>
    /// Modbus TCP 设备主键
    /// </summary>
    public int ModbusTcpDeviceId { get; set; }

    /// <summary>
    /// 设备 ID
    /// </summary>
    public int DeviceId { get; set; }

    /// <summary>
    /// 从站地址
    /// </summary>
    public int Station { get; set; }
}

/// <summary>
/// MQTT 设备配置
/// </summary>
public partial class MqttDeviceDto
{
    /// <summary>
    /// MQTT 设备主键
    /// </summary>
    public int MqttDeviceId { get; set; }

    /// <summary>
    /// 设备 ID
    /// </summary>
    public int DeviceId { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; }
}

/// <summary>
/// OPC UA 设备配置
/// </summary>
public partial class OpcUaDeviceDto
{
    /// <summary>
    /// OPC UA 设备主键
    /// </summary>
    public int OpcUaDeviceId { get; set; }

    /// <summary>
    /// 设备 ID
    /// </summary>
    public int DeviceId { get; set; }

    /// <summary>
    /// 是否启用端点 URL
    /// </summary>
    public bool EnableEndpointUrl { get; set; }

    /// <summary>
    /// 端点 URL
    /// </summary>
    public string EndpointUrl { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// 安全模式
    /// </summary>
    public int SecurityMode { get; set; }

    /// <summary>
    /// 认证模式
    /// </summary>
    public int AuthMode { get; set; }

    /// <summary>
    /// 证书文件
    /// </summary>
    public string CertificateFile { get; set; }

    /// <summary>
    /// 私钥文件
    /// </summary>
    public string PrivateKeyFile { get; set; }

    /// <summary>
    /// 单次读取最大节点数
    /// </summary>
    public int MaxNodesPerRead { get; set; }

    /// <summary>
    /// 是否启用订阅
    /// </summary>
    public bool EnableSubscription { get; set; }

    /// <summary>
    /// 发布间隔
    /// </summary>
    public int PublishingInterval { get; set; }
}

