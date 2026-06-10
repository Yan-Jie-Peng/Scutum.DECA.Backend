using Quartz;
using Scutum.AdapterDb.Sync;

namespace Scutum.AdapterDb.Jobs;

[DisallowConcurrentExecution]
public class AdapterTxProduceJob : IJob
{
    private readonly AdapterSyncCoordinator _coordinator;

    public AdapterTxProduceJob(AdapterSyncCoordinator coordinator)
    {
        _coordinator = coordinator;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        await _coordinator.ProduceOutboundAsync(context.CancellationToken);
    }
}
