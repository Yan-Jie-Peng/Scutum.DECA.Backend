using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class MqttServer
{
    public int MqttServerId { get; set; }

    /// <summary>
    /// 主机名
    /// </summary>
    public string HostName { get; set; }

    /// <summary>
    /// 端口号
    /// </summary>
    public int Port { get; set; }

    /// <summary>
    /// 启用SSL
    /// </summary>
    public bool EnableSSL { get; set; }

    /// <summary>
    /// 传输层安全协议版本
    /// </summary>
    public int TslVersion { get; set; }

    /// <summary>
    /// MQTT版本
    /// </summary>
    public int MqttVersion { get; set; }

    /// <summary>
    /// 用户
    /// </summary>
    public string UserName { get; set; }

    /// <summary>
    /// 密码
    /// </summary>
    public string Password { get; set; }

    /// <summary>
    /// 超时间隔
    /// </summary>
    public int TimeoutInterval { get; set; }

    /// <summary>
    /// 重连间隔
    /// </summary>
    public int RetryInternal { get; set; }

    /// <summary>
    /// 是否启用
    /// </summary>
    public bool IsEnable { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }
}
