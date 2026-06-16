using Microsoft.EntityFrameworkCore;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>TxIqcResult 出站：已审核 IQC InspOrder → 中间库检验结果</summary>
public class TxIqcResultOutboundHandler : IAdapterOutboundHandler
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterSyncOutboxService _outbox;
    private readonly AdapterOutboundHelper _outbound;

    public TxIqcResultOutboundHandler(
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterSyncOutboxService outbox,
        AdapterOutboundHelper outbound)
    {
        _mesFactory = mesFactory;
        _outbox = outbox;
        _outbound = outbound;
    }

    public string TableName => "TxIqcResult";

    public async Task ProducePendingAsync(CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var orders = await db.InspOrder.AsNoTracking()
            .Include(o => o.Inventory)
            .Where(o => o.ControlPlanStage == (int)ControlPlanStage.IQC &&
                        o.ReviewedAt != null &&
                        o.InspOrderStatus == (int)InspOrderStatus.Review)
            .OrderByDescending(o => o.InspOrderId)
            .Take(50)
            .ToListAsync(cancellationToken);

        foreach (var item in orders)
        {
            if (await _outbox.HasActiveOutboxAsync("InspOrder", item.InspOrderId, cancellationToken))
                continue;

            var unqualified = item.Qty - item.QualifiedQty;
            var row = new TxIqcResult
            {
                PoNo = item.SourceType == "RxIqcNotification" ? item.Memo : string.Empty,
                OrderBizType = "IQC",
                OrderNo = item.InspOrderNo,
                OrderStatus = "Review",
                OrderDate = item.InspOrderDate,
                InventoryCode = item.Inventory?.InventoryCode ?? string.Empty,
                Qty = item.Qty,
                BatchNo = item.BatchNo ?? string.Empty,
                UnqualifiedQty = unqualified < 0 ? 0 : unqualified,
                IsAcceptable = unqualified <= 0,
                Memo = item.Memo ?? string.Empty
            };

            await _outbound.InsertAndTrackAsync(row, "InspOrder", item.InspOrderId, TableName, cancellationToken);
        }
    }

    public Task PollResultsAsync(CancellationToken cancellationToken) =>
        _outbound.PollOutboxAsync<TxIqcResult>(TableName, cancellationToken);

    public Task RetryFailedAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
