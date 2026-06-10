using Microsoft.Extensions.Options;
using Scutum.Core;

namespace Scutum.AdapterDb.Sync;

public class AdapterRetryPolicy
{
    private readonly AppSettingArgs _settings;

    public AdapterRetryPolicy(IOptions<AppSettingArgs> settings)
    {
        _settings = settings.Value;
    }

    public bool CanRetry(int retryCount) => retryCount < _settings.AdapterTxMaxRetry;

    public DateTime NextRetryAt(int retryCount) =>
        DateTime.Now.AddSeconds(_settings.AdapterTxRetryIntervalSec * Math.Max(1, retryCount));
}
