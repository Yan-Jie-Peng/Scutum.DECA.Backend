using Microsoft.EntityFrameworkCore;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Sync;

public class AdapterSyncOutboxService
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;

    public AdapterSyncOutboxService(IDbContextFactory<ScutumContext> mesFactory)
    {
        _mesFactory = mesFactory;
    }

    public async Task<bool> HasActiveOutboxAsync(string sourceType, int sourceId, CancellationToken ct)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(ct);
        return await db.AdapterSyncOutbox.AnyAsync(o =>
            o.SourceType == sourceType &&
            o.SourceId == sourceId &&
            (o.SyncStatus == (int)AdapterSyncStatus.Pending ||
             o.SyncStatus == (int)AdapterSyncStatus.Synced ||
             o.SyncStatus == (int)AdapterSyncStatus.Retrying), ct);
    }

    public async Task<AdapterSyncOutbox> CreateOutboxAsync(string sourceType, int sourceId, string adapterTable, int adapterRowId, CancellationToken ct)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(ct);
        var now = DateTime.Now;
        var row = new AdapterSyncOutbox
        {
            SourceType = sourceType,
            SourceId = sourceId,
            AdapterTable = adapterTable,
            AdapterRowId = adapterRowId,
            SyncStatus = (int)AdapterSyncStatus.Pending,
            RetryCount = 0,
            LastError = string.Empty,
            CreatedAt = now,
            UpdatedAt = now
        };
        db.AdapterSyncOutbox.Add(row);
        await db.SaveChangesAsync(ct);
        return row;
    }

    public async Task<List<AdapterSyncOutbox>> GetPendingOutboxAsync(string adapterTable, CancellationToken ct)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(ct);
        return await db.AdapterSyncOutbox
            .Where(o => o.AdapterTable == adapterTable &&
                        (o.SyncStatus == (int)AdapterSyncStatus.Pending || o.SyncStatus == (int)AdapterSyncStatus.Retrying))
            .OrderBy(o => o.Id)
            .Take(100)
            .ToListAsync(ct);
    }

    public async Task<List<AdapterSyncOutbox>> GetRetryCandidatesAsync(CancellationToken ct)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(ct);
        var now = DateTime.Now;
        return await db.AdapterSyncOutbox
            .Where(o => o.SyncStatus == (int)AdapterSyncStatus.Failed &&
                        o.NextRetryAt != null && o.NextRetryAt <= now)
            .OrderBy(o => o.Id)
            .Take(50)
            .ToListAsync(ct);
    }

    public async Task UpdateOutboxAsync(AdapterSyncOutbox outbox, CancellationToken ct)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(ct);
        db.AdapterSyncOutbox.Attach(outbox);
        db.Entry(outbox).State = EntityState.Modified;
        outbox.UpdatedAt = DateTime.Now;
        await db.SaveChangesAsync(ct);
    }
}
