using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Channel
{
    /// <summary>
    /// 通道Id
    /// </summary>
    public int ChannelId { get; set; }

    /// <summary>
    /// 通道类型（Serial,TCP/IP）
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

    public virtual ICollection<Device> Device { get; set; } = new List<Device>();

    public virtual ICollection<SerialChannel> SerialChannel { get; set; } = new List<SerialChannel>();

    public virtual ICollection<TcpipChannel> TcpipChannel { get; set; } = new List<TcpipChannel>();
}
