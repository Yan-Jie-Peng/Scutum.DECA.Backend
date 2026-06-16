namespace Scutum.AdapterDb.Handlers;

/// <summary>
/// 中间库入站（Rx/Ex）处理器：消费 RcdStatus=None 的记录并写回 Accept/Reject。
/// </summary>
public interface IAdapterInboundHandler
{
    /// <summary>中间库表名</summary>
    string TableName { get; }

    /// <summary>批量处理待同步入站记录</summary>
    Task ProcessPendingAsync(CancellationToken cancellationToken);
}
