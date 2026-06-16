using Quartz;
using Scutum.AdapterDb.Sync;

namespace Scutum.AdapterDb.Jobs;

/// <summary>
/// 出站失败重试定时任务：对 Failed 且到达 NextRetryAt 的 Outbox 重新插入 Tx（默认每 5 分钟）。
/// </summary>
[DisallowConcurrentExecution]
public class AdapterTxRetryJob : IJob
{
    private readonly AdapterSyncCoordinator _coordinator;

    public AdapterTxRetryJob(AdapterSyncCoordinator coordinator)
    {
        _coordinator = coordinator;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await _coordinator.RetryOutboundAsync(context.CancellationToken);
    }
}
