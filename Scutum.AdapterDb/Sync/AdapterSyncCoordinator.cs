using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Handlers;

namespace Scutum.AdapterDb.Sync;

/// <summary>
/// 中间库同步协调器：按 Quartz 任务调度所有入站/出站处理器。
/// </summary>
public class AdapterSyncCoordinator
{
    private readonly IEnumerable<IAdapterInboundHandler> _inboundHandlers;
    private readonly IEnumerable<IAdapterOutboundHandler> _outboundHandlers;
    private readonly ILogger<AdapterSyncCoordinator> _logger;

    public AdapterSyncCoordinator(
        IEnumerable<IAdapterInboundHandler> inboundHandlers,
        IEnumerable<IAdapterOutboundHandler> outboundHandlers,
        ILogger<AdapterSyncCoordinator> logger)
    {
        _inboundHandlers = inboundHandlers;
        _outboundHandlers = outboundHandlers;
        _logger = logger;
    }

    /// <summary>消费全部入站表（Rx/Ex）待处理记录</summary>
    public async Task ProcessInboundAsync(CancellationToken cancellationToken)
    {
        foreach (var handler in _inboundHandlers)
        {
            try
            {
                await handler.ProcessPendingAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "入站同步失败 {Table}", handler.TableName);
            }
        }
    }

    /// <summary>从主库生成全部出站 Tx 数据</summary>
    public async Task ProduceOutboundAsync(CancellationToken cancellationToken)
    {
        foreach (var handler in _outboundHandlers)
        {
            try
            {
                await handler.ProducePendingAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "出站生产失败 {Table}", handler.TableName);
            }
        }
    }

    /// <summary>轮询第三方对 Tx 行的处理结果并更新 Outbox</summary>
    public async Task PollOutboundResultsAsync(CancellationToken cancellationToken)
    {
        foreach (var handler in _outboundHandlers)
        {
            try
            {
                await handler.PollResultsAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "出站结果轮询失败 {Table}", handler.TableName);
            }
        }
    }

    /// <summary>对失败出站执行补偿重发</summary>
    public async Task RetryOutboundAsync(CancellationToken cancellationToken)
    {
        foreach (var handler in _outboundHandlers)
        {
            try
            {
                await handler.RetryFailedAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "出站重发失败 {Table}", handler.TableName);
            }
        }
    }
}
