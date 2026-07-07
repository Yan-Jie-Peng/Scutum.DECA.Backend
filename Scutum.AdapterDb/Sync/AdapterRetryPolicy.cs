using Microsoft.Extensions.Configuration;
using Scutum.Core;

namespace Scutum.AdapterDb.Sync;

/// <summary>
/// 出站失败重试策略，参数来自 AppSettings 中的 AdapterTxMaxRetry 与 AdapterTxRetryIntervalSec。
/// </summary>
public class AdapterRetryPolicy
{
    private readonly IConfiguration _configuration;

    public AdapterRetryPolicy(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    /// <summary>是否仍可重试</summary>
    public bool CanRetry(int retryCount) => retryCount < _configuration.GetAdapterTxMaxRetry();

    /// <summary>计算下次重试时间（间隔 × 重试次数）</summary>
    public DateTime NextRetryAt(int retryCount) =>
        DateTime.Now.AddSeconds(_configuration.GetAdapterTxRetryIntervalSec() * Math.Max(1, retryCount));
}
