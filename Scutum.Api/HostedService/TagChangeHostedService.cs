using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Scutum.Api.TagChange;
using Scutum.IIoT.Events;

namespace Scutum.Api.HostedService
{
    /// <summary>
    /// 消费 Tag 变更队列，按批创建 scope 调用所有 ITagChangeHandler；单 Handler 失败不影响其他。
    /// </summary>
    public sealed class TagChangeHostedService : BackgroundService
    {
        private readonly TagChangePublisher _publisher;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<TagChangeHostedService> _logger;

        public TagChangeHostedService(
            TagChangePublisher publisher,
            IServiceScopeFactory scopeFactory,
            ILogger<TagChangeHostedService> logger)
        {
            _publisher = publisher;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var batch in _publisher.Reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    await DispatchBatchAsync(batch, stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "TagChangeHostedService dispatch batch failed");
                }
            }
        }

        private async Task DispatchBatchAsync(IReadOnlyList<TagChangedEvent> batch, CancellationToken ct)
        {
            using var scope = _scopeFactory.CreateScope();
            var handlers = scope.ServiceProvider.GetServices<ITagChangeHandler>();
            foreach (var handler in handlers)
            {
                try
                {
                    await handler.HandleAsync(batch, ct);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "ITagChangeHandler {Handler} failed", handler.GetType().Name);
                }
            }
        }
    }
}
