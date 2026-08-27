using Microsoft.EntityFrameworkCore;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>TxProductInfo 出站：已审核 ProdCpltOrder → 中间库成品入库</summary>
public class TxProductInfoOutboundHandler : IAdapterOutboundHandler
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterSyncOutboxService _outbox;
    private readonly AdapterOutboundHelper _outbound;

    public TxProductInfoOutboundHandler(
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterSyncOutboxService outbox,
        AdapterOutboundHelper outbound)
    {
        _mesFactory = mesFactory;
        _outbox = outbox;
        _outbound = outbound;
    }

    public string TableName => "TxProductInfo";

    public async Task ProducePendingAsync(CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var orders = await db.ProdCpltOrder.AsNoTracking()
            .Include(p => p.Product)
            .Include(p => p.MfgOrder)
            .Include(p => p.Area)
            .Include(p => p.StorageZone)
            .Include(p => p.StorageCell)
            .Where(p => p.ReviewedAt != null)
            .OrderByDescending(p => p.ProdCpltOrderId)
            .Take(50)
            .ToListAsync(cancellationToken);

        foreach (var item in orders)
        {
            if (await _outbox.HasActiveOutboxAsync("ProdCpltOrder", item.ProdCpltOrderId, cancellationToken))
                continue;

            var row = new TxProductInfo
            {
                AreaCode = item.Area?.AreaCode ?? string.Empty,
                StorageZoneCode = item.StorageZone?.StorageZoneCode ?? string.Empty,
                StorageCellCode = item.StorageCell?.StorageCellName ?? string.Empty,
                MfgOrderNo = item.MfgOrder?.MfgOrderNo ?? string.Empty,
                OrderBizType = "Inbound",
                OrderNo = $"PCO-{item.ProdCpltOrderId}",
                OrderStatus = "Reviewed",
                OrderDate = item.OrderDate,
                ProductCode = item.Product?.InventoryCode ?? string.Empty,
                Qty = item.Qty,
                Memo = item.Memo ?? string.Empty
            };

            await _outbound.InsertAndTrackAsync(row, "ProdCpltOrder", item.ProdCpltOrderId, TableName, cancellationToken);
        }
    }

    public Task PollResultsAsync(CancellationToken cancellationToken) =>
        _outbound.PollOutboxAsync<TxProductInfo>(TableName, cancellationToken);

    public Task RetryFailedAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
