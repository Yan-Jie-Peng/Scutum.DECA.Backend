namespace Scutum.AdapterDb.Handlers;

/// <summary>
/// 中间库出站（Tx）处理器：生产待发送数据、轮询第三方处理结果、失败重发。
/// </summary>
public interface IAdapterOutboundHandler
{
    /// <summary>中间库表名</summary>
    string TableName { get; }

    /// <summary>从主库业务数据生成 Tx 行并登记 Outbox</summary>
    Task ProducePendingAsync(CancellationToken cancellationToken);

    /// <summary>根据中间库 RcdStatus 更新 Outbox 状态</summary>
    Task PollResultsAsync(CancellationToken cancellationToken);

    /// <summary>对 Failed 且到达重试时间的 Outbox 重新插入 Tx 行</summary>
    Task RetryFailedAsync(CancellationToken cancellationToken);
}
