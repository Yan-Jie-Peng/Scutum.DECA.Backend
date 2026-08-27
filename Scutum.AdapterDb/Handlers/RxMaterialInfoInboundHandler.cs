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

    protected override async Task<string> ProcessRowAsync(RxMaterialInfo row, CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var mfgOrderId = await _lookup.ResolveMfgOrderIdAsync(db, row.MfgOrderNo, cancellationToken);
        var inventoryId = await _lookup.ResolveInventoryIdAsync(db, row.MaterialCode, cancellationToken);

        var exists = await db.MaterialRequirement.AnyAsync(m =>
            m.MfgOrderId == mfgOrderId &&
            m.InventoryId == inventoryId &&
            m.BatchNo == row.BatchNo &&
            m.RequestQty == row.Qty &&
            m.RequestNo == row.RequestNo, cancellationToken);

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
                RequestNo = row.RequestNo ?? ""
            });
            await db.SaveChangesAsync(cancellationToken);
        }

        return "OK";
    }
}
