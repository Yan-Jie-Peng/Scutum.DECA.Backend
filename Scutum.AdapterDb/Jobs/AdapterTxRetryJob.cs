using Quartz;
using Scutum.AdapterDb.Sync;

namespace Scutum.AdapterDb.Jobs;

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
