using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class OpcUaDevice
{
    public int OpcUaDeviceId { get; set; }

    public int DeviceId { get; set; }

    public bool EnableEndpointUrl { get; set; }

    /// <summary>
    /// 端点URL
    /// </summary>
    public string EndpointUrl { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    /// <summary>
    /// 消息加密方式
    /// </summary>
    public int SecurityMode { get; set; }

    /// <summary>
    /// 认证方式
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
    /// 每次读取最大节点数
    /// </summary>
    public int MaxNodesPerRead { get; set; }

    /// <summary>
    /// 启用订阅
    /// </summary>
    public bool EnableSubscription { get; set; }

    /// <summary>
    /// 发布间隔
    /// </summary>
    public int PublishingInterval { get; set; }

    public virtual Device Device { get; set; }
}
