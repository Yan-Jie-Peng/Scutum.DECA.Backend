using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class OpcUaServer
{
    public int OpcUaServerId { get; set; }

    /// <summary>
    /// 端口号
    /// </summary>
    public int Port { get; set; }

    /// <summary>
    /// 最大连接数
    /// </summary>
    public int MaxConnections { get; set; }

    /// <summary>
    /// 节点命名空间
    /// </summary>
    public int NodeNamespace { get; set; }
}
