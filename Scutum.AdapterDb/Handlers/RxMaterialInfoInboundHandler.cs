using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>RxMaterialInfo 入站：第三方收料 → 主库 MaterialRequirement</summary>
public class RxMaterialInfoInboundHandler : AdapterInboundHandlerBase<RxMaterialInfo>
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterLookupHelper _lookup;
    private readonly IDbContextFactory<AdapterDbContext> _adapterFactory;

    public RxMaterialInfoInboundHandler(
        IDbContextFactory<AdapterDbContext> adapterFactory,
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterLookupHelper lookup,
        ILogger<RxMaterialInfoInboundHandler> logger)
        : base(adapterFactory, logger)
    {
        _mesFactory = mesFactory;
        _lookup = lookup;
        _adapterFactory = adapterFactory;
    }

    public override string TableName => "RxMaterialInfo";

    /// <summary>
    /// 物料依赖制造订单：仅当对应 RxMfgOrder 已 Accept 且 MES 主库存在该 MfgOrder 时才同步；
    /// 中间库订单缺失/待处理/重试中，或 MES 订单尚未就绪，则延后（RcdStatus 保持 0）；
    /// 中间库订单已 Reject 则物料一并 Reject。
    /// </summary>
    protected override async Task<PreProcessResult> PreProcessAsync(
        RxMaterialInfo row,
        AdapterDbContext adapterDb,
        CancellationToken cancellationToken)
    {
        var mfgOrder = await adapterDb.RxMfgOrder
            .AsNoTracking()
            .Where(m => m.MfgOrderNo == row.MfgOrderNo)
            .OrderByDescending(m => m.Id)
            .FirstOrDefaultAsync(cancellationToken);

        if (mfgOrder == null
            || mfgOrder.RcdStatus == (int)AdapterRcdStatus.None
            || mfgOrder.RcdStatus == (int)AdapterRcdStatus.Again)
        {
            return PreProcessResult.Defer;
        }

        if (mfgOrder.RcdStatus == (int)AdapterRcdStatus.Reject)
            return PreProcessResult.Reject("制造订单同步失败");

        await using var mesDb = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var mesOrderExists = await mesDb.MfgOrder.AsNoTracking()
            .AnyAsync(m => m.MfgOrderNo == row.MfgOrderNo, cancellationToken);

        if (!mesOrderExists)
            return PreProcessResult.Defer;

        return PreProcessResult.Proceed;
    }

    protected override async Task<string> ProcessRowAsync(RxMaterialInfo row, CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var mfgOrderId = await _lookup.ResolveMfgOrderIdAsync(db, row.MfgOrderNo, cancellationToken);
        var inventoryId = await _lookup.ResolveInventoryIdAsync(db, row.MaterialCode, cancellationToken);

        var requestBiz = "";
        if (!string.IsNullOrEmpty(row.OrderNo))
        {
            requestBiz = row.OrderNo.Substring(0, 4);
        }

        var exists = await db.MaterialRequirement.AnyAsync(m =>
            m.MfgOrderId == mfgOrderId &&
            m.InventoryId == inventoryId &&
            m.BatchNo == row.BatchNo &&
            m.RequestQty == row.Qty &&
            m.RequestNo == row.RequestNo &&
            m.RequestBiz == requestBiz, cancellationToken);

        if (!exists)
        {
            db.MaterialRequirement.Add(new MaterialRequirement
            {
                InventoryId = inventoryId,
                MfgOrderId = mfgOrderId,
                BatchNo = row.BatchNo ?? string.Empty,
                RequestQty = row.Qty,
                RequestBy = _lookup.ResolveSystemUserId(),
                RequestAt = row.OrderDate.ToDateTime(TimeOnly.MinValue),
                Memo = $"Adapter:{row.OrderNo} {row.Memo}",
                IsRecived = false,
                RequestNo = row.RequestNo ?? "",
                RequestBiz = requestBiz
            });
            await db.SaveChangesAsync(cancellationToken);
        }

        return "OK";
    }
}
