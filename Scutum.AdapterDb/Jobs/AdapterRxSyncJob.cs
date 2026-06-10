using Quartz;
using Scutum.AdapterDb.Sync;

namespace Scutum.AdapterDb.Jobs;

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
