using Microsoft.EntityFrameworkCore;
using Scutum.AdapterDb.Mappings;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>TxMfgOrder 出站：主库制造订单状态 → 中间库（支持多次出站与重发）</summary>
public class TxMfgOrderOutboundHandler : IAdapterOutboundHandler
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterSyncOutboxService _outbox;
    private readonly AdapterOutboundHelper _outbound;
    private readonly AdapterRetryPolicy _retryPolicy;

    public TxMfgOrderOutboundHandler(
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

    public string TableName => "TxMfgOrder";

    public async Task ProducePendingAsync(CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var orders = await db.MfgOrder.AsNoTracking()
            .Include(m => m.MfgOrderType)
            .Include(m => m.Product)
            .Include(m => m.Area)
            .Where(m => m.MfgOrderStatus == (int)MfgOrderStatus.InProcess ||
                        m.MfgOrderStatus == (int)MfgOrderStatus.Completed)
            .OrderBy(m => m.MfgOrderId)
            .Take(50)
            .ToListAsync(cancellationToken);

        foreach (var order in orders)
        {
            if (await _outbox.HasInFlightOutboxAsync("MfgOrder", order.MfgOrderId, cancellationToken))
                continue;

            var trans = await db.MfgOrderTransRcd.AsNoTracking()
                .Where(t => t.MfgOrderId == order.MfgOrderId)
                .OrderBy(t => t.OpDateTime)
                .ToListAsync(cancellationToken);

            var start = trans.FirstOrDefault(t => t.MfgOrderStatus == (int)MfgOrderStatus.InProcess)?.OpDateTime ?? order.PlanStartAt;
            var end = trans.LastOrDefault(t => t.MfgOrderStatus == (int)MfgOrderStatus.Completed)?.OpDateTime ?? order.PlanEndAt;

            var row = new TxMfgOrder
            {
                MfgOrderType = order.MfgOrderType?.MfgOrderTypeCode ?? string.Empty,
                AreaCode = order.Area?.AreaCode ?? string.Empty,
                ProdOrderNo = order.ProdOrderNo ?? string.Empty,
                MfgOrderNo = order.MfgOrderNo,
                MfgOrderStatus = MfgOrderStatusMapper.ToExternalStatus(order.MfgOrderStatus),
                MfgOrderDate = order.MfgOrderDate,
                ProductCode = order.Product?.InventoryCode ?? string.Empty,
                Qty = order.Qty,
                ActlStartTime = start,
                ActlEndTime = end,
                Memo = order.Memo ?? string.Empty
            };

            await _outbound.InsertAndTrackAsync(row, "MfgOrder", order.MfgOrderId, TableName, cancellationToken);
        }
    }

    public Task PollResultsAsync(CancellationToken cancellationToken) =>
        _outbound.PollOutboxAsync<TxMfgOrder>(TableName, cancellationToken);

    public async Task RetryFailedAsync(CancellationToken cancellationToken)
    {
        var candidates = await _outbox.GetRetryCandidatesAsync(cancellationToken);
        foreach (var item in candidates.Where(c => c.AdapterTable == TableName))
        {
            if (!_retryPolicy.CanRetry(item.RetryCount))
                continue;

            await using var mesDb = await _mesFactory.CreateDbContextAsync(cancellationToken);
            var order = await mesDb.MfgOrder.AsNoTracking()
                .Include(m => m.MfgOrderType)
                .Include(m => m.Product)
                .Include(m => m.Area)
                .FirstOrDefaultAsync(m => m.MfgOrderId == item.SourceId, cancellationToken);

            if (order == null)
                continue;

            item.RetryCount++;
            item.SyncStatus = (int)AdapterSyncStatus.Retrying;
            await _outbox.UpdateOutboxAsync(item, cancellationToken);

            var row = new TxMfgOrder
            {
                MfgOrderType = order.MfgOrderType?.MfgOrderTypeCode ?? string.Empty,
                AreaCode = order.Area?.AreaCode ?? string.Empty,
                ProdOrderNo = order.ProdOrderNo ?? string.Empty,
                MfgOrderNo = order.MfgOrderNo,
                MfgOrderStatus = MfgOrderStatusMapper.ToExternalStatus(order.MfgOrderStatus),
                MfgOrderDate = order.MfgOrderDate,
                ProductCode = order.Product?.InventoryCode ?? string.Empty,
                Qty = order.Qty,
                ActlStartTime = order.PlanStartAt,
                ActlEndTime = order.PlanEndAt,
                Memo = order.Memo ?? string.Empty
            };

            var newId = await _outbound.InsertAndTrackAsync(row, "MfgOrder", order.MfgOrderId, TableName, cancellationToken);
            item.AdapterRowId = newId;
            item.SyncStatus = (int)AdapterSyncStatus.Pending;
            item.NextRetryAt = null;
            await _outbox.UpdateOutboxAsync(item, cancellationToken);
        }
    }
}
