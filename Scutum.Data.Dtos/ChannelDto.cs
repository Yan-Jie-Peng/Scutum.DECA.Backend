using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 通信通道
/// </summary>
public partial class ChannelDto
{
    /// <summary>
    /// 通道主键
    /// </summary>
    public int ChannelId { get; set; }

    /// <summary>
    /// 通道类型（Serial、TCP/IP）
    /// </summary>
    public int ChannelType { get; set; }

    /// <summary>
    /// 通道名称
    /// </summary>
    public string ChannelName { get; set; }

    /// <summary>
    /// 扫描间隔（默认1000ms）
    /// </summary>
    public int ScanInterval { get; set; }

    /// <summary>
    /// 扫描类型（Serial/Parallel）
    /// </summary>
    public int ScanType { get; set; }

    /// <summary>
    /// 超时间隔（默认3000ms）
    /// </summary>
    public int TimeoutInterval { get; set; }

    /// <summary>
    /// 重试次数（默认3次）
    /// </summary>
    public int RetryTimes { get; set; }

    /// <summary>
    /// 自动恢复间隔（默认10000ms）
    /// </summary>
    public int AutoRecoveryInterval { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 串口通道配置
    /// </summary>
    public SerialChannelDto SerialChannel { get; set; }

    /// <summary>
    /// TCP/IP 通道配置
    /// </summary>
    public TcpipChannelDto TcpipChannel { get; set; }
}

/// <summary>
/// 串口通道配置
/// </summary>
public partial class SerialChannelDto
{
    /// <summary>
    /// 串口通道主键
    /// </summary>
    public int SerialChannelId { get; set; }

    /// <summary>
    /// 通道 ID
    /// </summary>
    public int ChannelId { get; set; }

    /// <summary>
    /// 串口名称
    /// </summary>
    public string PortName { get; set; }

    /// <summary>
    /// 波特率
    /// </summary>
    public int BaudRate { get; set; }

    /// <summary>
    /// 校验位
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
    /// 握手方式
    /// </summary>
    public int Handshake { get; set; }
}

/// <summary>
/// TCP/IP 通道配置
/// </summary>
public partial class TcpipChannelDto
{
    /// <summary>
    /// TCP/IP 通道主键
    /// </summary>
    public int TcpipChannelId { get; set; }

    /// <summary>
    /// 通道 ID
    /// </summary>
    public int ChannelId { get; set; }

    /// <summary>
    /// IP 地址
    /// </summary>
    public string IPAddress { get; set; }

    /// <summary>
    /// 端口号
    /// </summary>
    public int Port { get; set; }
}
