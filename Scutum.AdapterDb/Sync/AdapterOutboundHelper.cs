using Microsoft.EntityFrameworkCore;
using Scutum.AdapterDb.Models;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Sync;

public class AdapterOutboundHelper
{
    private readonly IDbContextFactory<AdapterDbContext> _adapterFactory;
    private readonly AdapterSyncOutboxService _outbox;
    private readonly AdapterRetryPolicy _retryPolicy;

    public AdapterOutboundHelper(
        IDbContextFactory<AdapterDbContext> adapterFactory,
        AdapterSyncOutboxService outbox,
        AdapterRetryPolicy retryPolicy)
    {
        _adapterFactory = adapterFactory;
        _outbox = outbox;
        _retryPolicy = retryPolicy;
    }

    public async Task PollOutboxAsync<T>(string adapterTable, CancellationToken ct)
        where T : AdapterRecordBase
    {
        var outboxRows = await _outbox.GetPendingOutboxAsync(adapterTable, ct);
        if (outboxRows.Count == 0)
            return;

        await using var adapterDb = await _adapterFactory.CreateDbContextAsync(ct);
        foreach (var outbox in outboxRows)
        {
            var adapterRow = await adapterDb.Set<T>().FirstOrDefaultAsync(r => r.Id == outbox.AdapterRowId, ct);
            if (adapterRow == null)
                continue;

            if (adapterRow.RcdStatus == (int)AdapterRcdStatus.Accept)
            {
                outbox.SyncStatus = (int)AdapterSyncStatus.Synced;
                outbox.LastError = string.Empty;
                await _outbox.UpdateOutboxAsync(outbox, ct);
            }
            else if (adapterRow.RcdStatus == (int)AdapterRcdStatus.Reject)
            {
                outbox.SyncStatus = (int)AdapterSyncStatus.Failed;
                outbox.LastError = adapterRow.RcdInfo;
                outbox.NextRetryAt = _retryPolicy.CanRetry(outbox.RetryCount)
                    ? _retryPolicy.NextRetryAt(outbox.RetryCount + 1)
                    : null;
                await _outbox.UpdateOutboxAsync(outbox, ct);
            }
        }
    }

    public async Task<int> InsertAndTrackAsync<T>(T row, string sourceType, int sourceId, string adapterTable, CancellationToken ct)
        where T : AdapterRecordBase
    {
        row.RcdStatus = (int)AdapterRcdStatus.None;
        row.RcdInfo = string.Empty;
        row.RcdTimestamp = DateTime.UtcNow;

        await using var adapterDb = await _adapterFactory.CreateDbContextAsync(ct);
        adapterDb.Set<T>().Add(row);
        await adapterDb.SaveChangesAsync(ct);

        await _outbox.CreateOutboxAsync(sourceType, sourceId, adapterTable, row.Id, ct);
        return row.Id;
    }
}
