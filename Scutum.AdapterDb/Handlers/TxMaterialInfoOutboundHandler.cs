using Microsoft.EntityFrameworkCore;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>TxMaterialInfo 出站：主库 MaterialReturn → 中间库</summary>
public class TxMaterialInfoOutboundHandler : IAdapterOutboundHandler
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterSyncOutboxService _outbox;
    private readonly AdapterOutboundHelper _outbound;
    private readonly AdapterRetryPolicy _retryPolicy;

    public TxMaterialInfoOutboundHandler(
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterSyncOutboxService outbox,
        AdapterOutboundHelper outbound,
        AdapterRetryPolicy retryPolicy)
    {
        _mesFactory = mesFactory;
        _outbox = outbox;
        _outbound = outbound;
        _retryPolicy = retryPolicy;
    }

    public string TableName => "TxMaterialInfo";

    public async Task ProducePendingAsync(CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var returns = await db.MaterialReturn.AsNoTracking()
            .Include(r => r.Inventory)
            .Include(r => r.MfgOrder).ThenInclude(m => m.Area)
            .OrderByDescending(r => r.Id)
            .Take(50)
            .ToListAsync(cancellationToken);

        foreach (var item in returns)
        {
            if (await _outbox.HasActiveOutboxAsync("MaterialReturn", item.Id, cancellationToken))
                continue;

            var row = new TxMaterialInfo
            {
                StorageZoneCode = string.Empty,
                MfgOrderNo = item.MfgOrder?.MfgOrderNo ?? string.Empty,
                AreaCode = item.MfgOrder?.Area?.AreaCode ?? string.Empty,
                OrderBizType = "Return",
                OrderNo = $"MR-{item.Id}",
                OrderStatus = "Completed",
                OrderDate = DateOnly.FromDateTime(item.ReturnedAt),
                MaterialCode = item.Inventory?.InventoryCode ?? string.Empty,
                BatchNo = item.BatchNo ?? string.Empty,
                Qty = item.ReturnQty,
                Memo = item.ReturnReason ?? string.Empty
            };

            await _outbound.InsertAndTrackAsync(row, "MaterialReturn", item.Id, TableName, cancellationToken);
        }
    }

    public Task PollResultsAsync(CancellationToken cancellationToken) =>
        _outbound.PollOutboxAsync<TxMaterialInfo>(TableName, cancellationToken);

    public Task RetryFailedAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
