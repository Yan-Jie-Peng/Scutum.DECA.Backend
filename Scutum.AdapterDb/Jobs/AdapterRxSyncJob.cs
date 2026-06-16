using Quartz;
using Scutum.AdapterDb.Sync;

namespace Scutum.AdapterDb.Jobs;

/// <summary>
/// 入站同步定时任务：消费 Rx/Ex 表中 RcdStatus=None 的记录（默认每 30 秒）。
/// </summary>
[DisallowConcurrentExecution]
public class AdapterRxSyncJob : IJob
{
    private readonly AdapterSyncCoordinator _coordinator;

    public AdapterRxSyncJob(AdapterSyncCoordinator coordinator)
    {
        _coordinator = coordinator;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await _coordinator.ProcessInboundAsync(context.CancellationToken);
    }
}
