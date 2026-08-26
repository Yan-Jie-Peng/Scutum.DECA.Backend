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
            List<T>? pending = null;

            pending = await adapterDb.Set<T>()
               .Where(x => x.RcdStatus == (int)AdapterRcdStatus.None || x.RcdStatus == (int)AdapterRcdStatus.Again)
               .OrderBy(x => x.Id)
               .Take(BatchSize)
               .ToListAsync(cancellationToken);

            if (pending == null || pending.Count == 0)
                break;

            foreach (var row in pending)
            {
                //打补丁，防止在同步到物料的时候，订单尚未同步进来，从而会导致物料同步失败
                //if (row is RxMaterialInfo)
                //{
                //    var materialInfo = row as RxMaterialInfo;
                //    if (materialInfo != null)
                //    {
                //        var mfgOrder = adapterDb.RxMfgOrder.FirstOrDefault(m => m.MfgOrderNo == materialInfo.MfgOrderNo);
                //        if (mfgOrder == null || mfgOrder.RcdStatus == (int)AdapterRcdStatus.None)
                //        {
                //            continue;
                //        }
                //        else
                //        {
                //            if (!(mfgOrder.RcdStatus == (int)AdapterRcdStatus.Accept || mfgOrder.RcdStatus == (int)AdapterRcdStatus.Again))
                //            {
                //                row.RcdStatus = (int)AdapterRcdStatus.Reject;
                //                row.RcdInfo = "制造订单同步失败";
                //                row.RcdTimestamp = DateTime.UtcNow;
                //                await adapterDb.SaveChangesAsync(cancellationToken);
                //                continue;
                //            }
                //        }
                //    }
                //}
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

            if (pending.Count < BatchSize)
                break;
        }
    }

    /// <summary>将单行中间库数据同步入主库</summary>
    protected abstract Task<string> ProcessRowAsync(T row, CancellationToken cancellationToken);

    protected static string Truncate(string value, int max)
    {
        if (string.IsNullOrEmpty(value))
            return string.Empty;
        return value.Length <= max ? value : value[..max];
    }
}
