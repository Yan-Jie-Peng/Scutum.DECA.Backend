using Quartz;
using Scutum.AdapterDb.Sync;

namespace Scutum.AdapterDb.Jobs;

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
