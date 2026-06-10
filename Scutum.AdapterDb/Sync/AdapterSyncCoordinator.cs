using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Handlers;

namespace Scutum.AdapterDb.Sync;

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
