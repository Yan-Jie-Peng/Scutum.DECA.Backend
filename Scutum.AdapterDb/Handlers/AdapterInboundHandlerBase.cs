using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>
/// 入站处理器基类：循环拉取 <see cref="AdapterRcdStatus.None"/> 记录直至本表待处理行清空，再交由下一 Handler。
/// </summary>
public abstract class AdapterInboundHandlerBase<T> : IAdapterInboundHandler
    where T : AdapterRecordBase
{
    /// <summary>单次处理条数上限</summary>
    protected const int BatchSize = 500;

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

        while (true)
        {
            var pending = await adapterDb.Set<T>()
               .Where(x => x.RcdStatus == (int)AdapterRcdStatus.None || x.RcdStatus == (int)AdapterRcdStatus.Again)
               .OrderBy(x => x.Id)
               .Take(BatchSize)
               .ToListAsync(cancellationToken);

            if (pending.Count == 0)
                break;

            var deferredCount = 0;

            foreach (var row in pending)
            {
                var pre = await PreProcessAsync(row, adapterDb, cancellationToken);
                if (pre.Action == PreProcessAction.Defer)
                {
                    deferredCount++;
                    continue;
                }

                if (pre.Action == PreProcessAction.Reject)
                {
                    row.RcdStatus = (int)AdapterRcdStatus.Reject;
                    row.RcdInfo = Truncate(pre.Reason ?? "Rejected", 500);
                    row.RcdTimestamp = DateTime.UtcNow;
                    await adapterDb.SaveChangesAsync(cancellationToken);
                    continue;
                }

                try
                {
                    var message = await ProcessRowAsync(row, cancellationToken);
                    row.RcdStatus = (int)AdapterRcdStatus.Accept;
                    row.RcdInfo = string.IsNullOrWhiteSpace(message) ? "OK" : message;
                }
                catch (Exception ex)
                {
                    if (row.RcdStatus == (int)AdapterRcdStatus.Again)
                    {
                        row.RcdStatus = (int)AdapterRcdStatus.Reject;
                        row.RcdInfo = Truncate(ex.Message, 500);
                    }
                    else
                    {
                        row.RcdStatus = (int)AdapterRcdStatus.Again;
                        row.RcdInfo = Truncate(ex.Message, 500);
                    }
                    _logger.LogWarning(ex, "入站处理失败 {Table} Id={Id}", TableName, row.Id);
                }

                row.RcdTimestamp = DateTime.UtcNow;
                await adapterDb.SaveChangesAsync(cancellationToken);
            }

            // 整批均因依赖未就绪而延后：退出本轮，避免死循环；下个调度周期再试
            if (deferredCount == pending.Count)
                break;

            if (pending.Count < BatchSize)
                break;
        }
    }

    /// <summary>
    /// 单行正式同步前的预处理。默认直接继续；子类可返回 Defer（保持原状态下轮再试）或 Reject。
    /// </summary>
    protected virtual Task<PreProcessResult> PreProcessAsync(
        T row,
        AdapterDbContext adapterDb,
        CancellationToken cancellationToken)
        => Task.FromResult(PreProcessResult.Proceed);

    /// <summary>将单行中间库数据同步入主库</summary>
    protected abstract Task<string> ProcessRowAsync(T row, CancellationToken cancellationToken);

    protected static string Truncate(string value, int max)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;
        return value.Length <= max ? value : value[..max];
    }
}
