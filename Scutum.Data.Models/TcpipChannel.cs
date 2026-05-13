using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class TcpipChannel
{
    public int TcpipChannelId { get; set; }

    /// <summary>
    /// 通道Id
    /// </summary>
    public int ChannelId { get; set; }

    /// <summary>
    /// IP地址
    /// </summary>
    public string IPAddress { get; set; }

    /// <summary>
    /// 端口号
    /// </summary>
    public int Port { get; set; }

    public virtual Channel Channel { get; set; }
}
