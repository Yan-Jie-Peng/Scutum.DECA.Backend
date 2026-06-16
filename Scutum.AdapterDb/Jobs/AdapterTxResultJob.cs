using Quartz;
using Scutum.AdapterDb.Sync;

namespace Scutum.AdapterDb.Jobs;

/// <summary>
/// 出站结果轮询定时任务：读取第三方对 Tx 行的 Accept/Reject（默认每小时）。
/// </summary>
[DisallowConcurrentExecution]
public class AdapterTxResultJob : IJob
{
    private readonly AdapterSyncCoordinator _coordinator;

    public AdapterTxResultJob(AdapterSyncCoordinator coordinator)
    {
        _coordinator = coordinator;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await _coordinator.PollOutboundResultsAsync(context.CancellationToken);
    }
}
