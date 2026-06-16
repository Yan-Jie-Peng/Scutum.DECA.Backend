using Microsoft.EntityFrameworkCore;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Sync;

/// <summary>
/// 主库出站同步 Outbox 读写：关联业务单据与中间库行，支撑结果轮询与重发。
/// </summary>
public class AdapterSyncOutboxService
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;

    public AdapterSyncOutboxService(IDbContextFactory<ScutumContext> mesFactory)
    {
        _mesFactory = mesFactory;
    }

    /// <summary>
    /// 是否存在在途出站（Pending 或 Retrying）。
    /// 制造订单等可多次出站场景应使用本方法，避免 Synced 后无法再次推送状态变更。
    /// </summary>
    public async Task<bool> HasInFlightOutboxAsync(string sourceType, int sourceId, CancellationToken ct)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(ct);
        return await db.AdapterSyncOutbox.AnyAsync(o =>
            o.SourceType == sourceType &&
            o.SourceId == sourceId &&
            (o.SyncStatus == (int)AdapterSyncStatus.Pending ||
             o.SyncStatus == (int)AdapterSyncStatus.Retrying), ct);
    }

    /// <summary>
    /// 是否已有有效出站记录（含已同步）。用于成品入库、检验结果等一次性出站防重复。
    /// </summary>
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

    /// <summary>创建出站跟踪记录</summary>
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

    /// <summary>获取待轮询结果的 Outbox（Pending / Retrying）</summary>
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

    /// <summary>获取到达重试时间的 Failed Outbox</summary>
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

    /// <summary>更新 Outbox 状态</summary>
    public async Task UpdateOutboxAsync(AdapterSyncOutbox outbox, CancellationToken ct)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(ct);
        db.AdapterSyncOutbox.Attach(outbox);
        db.Entry(outbox).State = EntityState.Modified;
        outbox.UpdatedAt = DateTime.Now;
        await db.SaveChangesAsync(ct);
    }
}
