using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class SerialChannel
{
    public int SerialChannelId { get; set; }

    /// <summary>
    /// 通道Id
    /// </summary>
    public int ChannelId { get; set; }

    /// <summary>
    /// 端口
    /// </summary>
    public string PortName { get; set; }

    /// <summary>
    /// 波特率
    /// </summary>
    public int BaudRate { get; set; }

    /// <summary>
    /// 奇偶校验
    /// </summary>
    public int Parity { get; set; }

    /// <summary>
    /// 数据位
    /// </summary>
    public int DataBits { get; set; }

    /// <summary>
    /// 停止位
    /// </summary>
    public int StopBits { get; set; }

    /// <summary>
    /// 握手协议
    /// </summary>
    public int Handshake { get; set; }

    public virtual Channel Channel { get; set; }
}
