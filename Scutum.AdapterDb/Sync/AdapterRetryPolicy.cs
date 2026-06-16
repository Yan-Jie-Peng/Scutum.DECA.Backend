using Microsoft.Extensions.Options;
using Scutum.Core;

namespace Scutum.AdapterDb.Sync;

/// <summary>
/// 出站失败重试策略，参数来自 <see cref="AppSettingArgs.AdapterTxMaxRetry"/> 与 <see cref="AppSettingArgs.AdapterTxRetryIntervalSec"/>。
/// </summary>
public class AdapterRetryPolicy
{
    private readonly AppSettingArgs _settings;

    public AdapterRetryPolicy(IOptions<AppSettingArgs> settings)
    {
        _settings = settings.Value;
    }

    /// <summary>是否仍可重试</summary>
    public bool CanRetry(int retryCount) => retryCount < _settings.AdapterTxMaxRetry;

    /// <summary>计算下次重试时间（间隔 × 重试次数）</summary>
    public DateTime NextRetryAt(int retryCount) =>
        DateTime.Now.AddSeconds(_settings.AdapterTxRetryIntervalSec * Math.Max(1, retryCount));
}
