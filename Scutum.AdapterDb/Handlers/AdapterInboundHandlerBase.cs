using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>
/// 入站处理器基类：按批拉取 <see cref="AdapterRcdStatus.None"/> 记录，逐行调用 <see cref="ProcessRowAsync"/> 并更新状态。
/// </summary>
public abstract class AdapterInboundHandlerBase<T> : IAdapterInboundHandler
    where T : AdapterRecordBase
{
    /// <summary>单次处理条数上限</summary>
    protected const int BatchSize = 50;

    private readonly IDbContextFactory<AdapterDbContext> _adapterFactory;
    private readonly ILogger _logger;

    protected AdapterInboundHandlerBase(IDbContextFactory<AdapterDbContext> adapterFactory, ILogger logger)
    {
        _adapterFactory = adapterFactory;
        _logger = logger;
    }

    /// <inheritdoc/>
    public abstract string TableName { get; }

    /// <inheritdoc/>
    public async Task ProcessPendingAsync(CancellationToken cancellationToken)
    {
        await using var adapterDb = await _adapterFactory.CreateDbContextAsync(cancellationToken);
        var pending = await adapterDb.Set<T>()
            .Where(x => x.RcdStatus == (int)AdapterRcdStatus.None)
            .OrderBy(x => x.Id)
            .Take(BatchSize)
            .ToListAsync(cancellationToken);

        foreach (var row in pending)
        {
            try
            {
                var message = await ProcessRowAsync(row, cancellationToken);
                row.RcdStatus = (int)AdapterRcdStatus.Accept;
                row.RcdInfo = string.IsNullOrWhiteSpace(message) ? "OK" : message;
            }
            catch (Exception ex)
            {
                row.RcdStatus = (int)AdapterRcdStatus.Reject;
                row.RcdInfo = Truncate(ex.Message, 500);
                _logger.LogWarning(ex, "入站处理失败 {Table} Id={Id}", TableName, row.Id);
            }

            row.RcdTimestamp = DateTime.UtcNow;
            await adapterDb.SaveChangesAsync(cancellationToken);
        }
    }

    /// <summary>将单行中间库数据同步入主库</summary>
    protected abstract Task<string> ProcessRowAsync(T row, CancellationToken cancellationToken);

    protected static string Truncate(string value, int max)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;
        return value.Length <= max ? value : value[..max];
    }
}
