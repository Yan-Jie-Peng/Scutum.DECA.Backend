using Quartz;
using Scutum.AdapterDb.Sync;

namespace Scutum.AdapterDb.Jobs;

/// <summary>
/// 出站生产定时任务：从主库业务数据生成 Tx 行（默认每 5 分钟）。
/// </summary>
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
