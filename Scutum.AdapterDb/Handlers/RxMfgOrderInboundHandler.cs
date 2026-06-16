using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Mappings;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>RxMfgOrder 入站：第三方制造订单 → 主库 MfgOrder</summary>
public class RxMfgOrderInboundHandler : AdapterInboundHandlerBase<RxMfgOrder>
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterLookupHelper _lookup;

    public RxMfgOrderInboundHandler(
        IDbContextFactory<AdapterDbContext> adapterFactory,
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterLookupHelper lookup,
        ILogger<RxMfgOrderInboundHandler> logger)
        : base(adapterFactory, logger)
    {
        _mesFactory = mesFactory;
        _lookup = lookup;
    }

    public override string TableName => "RxMfgOrder";

    protected override async Task<string> ProcessRowAsync(RxMfgOrder row, CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var siteId = await _lookup.ResolveSiteIdAsync(db, cancellationToken);
        var typeId = await _lookup.ResolveMfgOrderTypeIdAsync(db, row.MfgOrderType, cancellationToken);
        var productId = await _lookup.ResolveInventoryIdAsync(db, row.ProductCode, cancellationToken);
        var areaId = await _lookup.ResolveAreaIdAsync(db, row.AreaCode, cancellationToken);
        var status = MfgOrderStatusMapper.ToMesStatus(row.MfgOrderStatus);

        var existing = await db.MfgOrder.FirstOrDefaultAsync(m => m.MfgOrderNo == row.MfgOrderNo, cancellationToken);
        if (existing == null)
        {
            var model = new MfgOrder
            {
                MfgOrderTypeId = typeId,
                SiteId = siteId,
                AreaId = areaId,
                ProdOrderNo = row.ProdOrderNo,
                MfgOrderNo = row.MfgOrderNo,
                MfgOrderStatus = status,
                MfgOrderDate = row.MfgOrderDate,
                ProductId = productId,
                Qty = row.Qty,
                PlanStartAt = row.PlanStartTime,
                PlanEndAt = row.PlanEndTime,
                Memo = row.Memo ?? string.Empty
            };
            db.MfgOrder.Add(model);
            await db.SaveChangesAsync(cancellationToken);

            db.MfgOrderTransRcd.Add(new MfgOrderTransRcd
            {
                MfgOrderId = model.MfgOrderId,
                MfgOrderStatus = status,
                OpUserId = _lookup.ResolveSystemUserId(),
                OpDateTime = DateTime.Now
            });
        }
        else
        {
            existing.MfgOrderTypeId = typeId;
            existing.AreaId = areaId;
            existing.ProdOrderNo = row.ProdOrderNo;
            existing.MfgOrderStatus = status;
            existing.MfgOrderDate = row.MfgOrderDate;
            existing.ProductId = productId;
            existing.Qty = row.Qty;
            existing.PlanStartAt = row.PlanStartTime;
            existing.PlanEndAt = row.PlanEndTime;
            existing.Memo = row.Memo ?? string.Empty;
        }

        await db.SaveChangesAsync(cancellationToken);
        return "OK";
    }
}
