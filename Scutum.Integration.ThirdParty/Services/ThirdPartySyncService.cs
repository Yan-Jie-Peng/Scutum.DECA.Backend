using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using Scutum.Integration.ThirdParty.Contracts;
using Scutum.Integration.ThirdParty.Models;
using Scutum.Integration.ThirdParty.Options;

namespace Scutum.Integration.ThirdParty.Services
{
    /// <summary>
    /// 第三方同步实现（特定第三方逻辑可在此硬编码扩展）
    /// </summary>
    public class ThirdPartySyncService : IThirdPartySyncService
    {
        private readonly IOptionsSnapshot<ThirdPartyOptions> _options;

        public ThirdPartySyncService(IOptionsSnapshot<ThirdPartyOptions> options)
        {
            _options = options;
        }

        public Task<ThirdPartySyncResult> SyncByScheduleAsync(CancellationToken cancellationToken = default)
        {
            return ExecuteSyncPipelineAsync("schedule", cancellationToken);
        }

        public Task<ThirdPartySyncResult> SyncByApiAsync(CancellationToken cancellationToken = default)
        {
            return ExecuteSyncPipelineAsync("api", cancellationToken);
        }

        private Task<ThirdPartySyncResult> ExecuteSyncPipelineAsync(string triggerSource, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            _ = _options.Value;

            var result = new ThirdPartySyncResult
            {
                TriggerSource = triggerSource,
                BatchId = $"TP-{DateTime.UtcNow:yyyyMMddHHmmssfff}",
                TotalCount = 0,
                SuccessCount = 0,
                FailCount = 0,
                Message = "Third-party sync pipeline executed (extend with fetch/map/validate/idempotent/persist)."
            };

            return Task.FromResult(result);
        }
    }
}
