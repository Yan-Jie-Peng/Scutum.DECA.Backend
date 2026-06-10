using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Models;

namespace Scutum.AdapterDb.Handlers;

public abstract class AdapterInboundHandlerBase<T> : IAdapterInboundHandler
    where T : AdapterRecordBase
{
    protected const int BatchSize = 50;
    private readonly IDbContextFactory<AdapterDbContext> _adapterFactory;
    private readonly ILogger _logger;

    protected AdapterInboundHandlerBase(IDbContextFactory<AdapterDbContext> adapterFactory, ILogger logger)
    {
        _adapterFactory = adapterFactory;
        _logger = logger;
    }

    public abstract string TableName { get; }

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

    protected abstract Task<string> ProcessRowAsync(T row, CancellationToken cancellationToken);

    protected static string Truncate(string value, int max)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;
        return value.Length <= max ? value : value[..max];
    }
}
