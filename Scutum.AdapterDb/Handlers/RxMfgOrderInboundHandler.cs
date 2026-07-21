using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Mappings;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>
/// RxMfgOrder 入站：第三方制造订单 → 主库 MfgOrder
/// </summary>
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
        var (deptId, resolvedAreaId) = await _lookup.ResolveDeptAndDefaultAreaAsync(db, row.DeptCode, cancellationToken);
        var erpStatus = MfgOrderStatusMapper.ToErpStatus(row.MfgOrderStatus);
        var systemUserId = _lookup.ResolveSystemUserId();

        var existing = await db.MfgOrder.FirstOrDefaultAsync(m => m.MfgOrderNo == row.MfgOrderNo, cancellationToken);
        if (existing == null)
        {
            var model = new MfgOrder
            {
                MfgOrderTypeId = typeId,
                SiteId = siteId,
                DeptId = deptId,
                AreaId = resolvedAreaId,
                ProdOrderNo = row.ProdOrderNo,
                MfgOrderNo = row.MfgOrderNo,
                ErpStatus = erpStatus,
                MfgOrderDate = row.MfgOrderDate,
                ProductId = productId,
                Qty = row.Qty,
                PlanStartAt = row.PlanStartTime,
                PlanEndAt = row.PlanEndTime,
                Memo = row.Memo ?? string.Empty,
                CreatedBy = systemUserId,
                CreatedAt = DateTime.Now,
            };
            MfgOrderStatusMapper.ApplyInboundMesStatus(model, erpStatus);
            db.MfgOrder.Add(model);
        }
        else
        {
            existing.MfgOrderTypeId = typeId;
            existing.DeptId = deptId;
            existing.AreaId = resolvedAreaId;
            existing.ProdOrderNo = row.ProdOrderNo;
            existing.ErpStatus = erpStatus;
            existing.MfgOrderDate = row.MfgOrderDate;
            existing.ProductId = productId;
            existing.Qty = row.Qty;
            existing.PlanStartAt = row.PlanStartTime;
            existing.PlanEndAt = row.PlanEndTime;
            existing.Memo = row.Memo ?? string.Empty;
            MfgOrderStatusMapper.ApplyInboundMesStatus(existing, erpStatus);
        }

        if (!db.Inventory.Any(m => m.InventoryId == productId && m.IsSelf))
        {
            var inv = db.Inventory.Find(productId);
            if (inv != null)
            {
                inv.IsSelf = true;
            }
        }

        await db.SaveChangesAsync(cancellationToken);
        return "OK";
    }
}
