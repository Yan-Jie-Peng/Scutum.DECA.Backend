using Microsoft.EntityFrameworkCore;
using Scutum.AdapterDb.Models;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Sync;

/// <summary>
/// 出站辅助：写入中间库 Tx 行、登记 Outbox、轮询 RcdStatus 回写同步状态。
/// </summary>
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

    /// <summary>
    /// 轮询 Outbox 关联的 Tx 行：Accept → Synced，Reject → Failed 并计算下次重试时间。
    /// </summary>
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

    /// <summary>插入 Tx 行（RcdStatus=None）并创建 Outbox 跟踪记录</summary>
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
