using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// MQTT 服务器配置
/// </summary>
public partial class MqttServerDto
{
    /// <summary>
    /// MQTT 服务器标识
    /// </summary>
    public int MqttServerId { get; set; }

    /// <summary>
    /// IP 地址
    /// </summary>
    public string IPAddress { get; set; }

    /// <summary>
    /// 端口号
    /// </summary>
    public int Port { get; set; }

    /// <summary>
    /// 用户名
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// 内部标识
    /// </summary>
    public int Internal { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
