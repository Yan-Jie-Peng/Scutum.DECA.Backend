using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>RxIqcNotification 入站：IQC 检验通知 → 主库 InspOrder</summary>
public class RxIqcNotificationInboundHandler : AdapterInboundHandlerBase<RxIqcNotification>
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterLookupHelper _lookup;

    public RxIqcNotificationInboundHandler(
        IDbContextFactory<AdapterDbContext> adapterFactory,
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterLookupHelper lookup,
        ILogger<RxIqcNotificationInboundHandler> logger)
        : base(adapterFactory, logger)
    {
        _mesFactory = mesFactory;
        _lookup = lookup;
    }

    public override string TableName => "RxIqcNotification";

    protected override async Task<string> ProcessRowAsync(RxIqcNotification row, CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        if (await db.InspOrder.AnyAsync(o => o.InspOrderNo == row.OrderNo, cancellationToken))
            return "检验单已存在，跳过";

        var inventoryId = await _lookup.ResolveInventoryIdAsync(db, row.InventoryCode, cancellationToken);
        var sipId = await db.Sip.AsNoTracking()
            .Where(s => s.SipType == (int)ControlPlanStage.IQC)
            .OrderBy(s => s.SipId)
            .Select(s => s.SipId)
            .FirstOrDefaultAsync(cancellationToken);

        if (sipId == 0)
            throw new InvalidOperationException("未找到 IQC 质检规程");

        var userId = _lookup.ResolveSystemUserId();
        var now = DateTime.Now;
        db.InspOrder.Add(new InspOrder
        {
            InspOrderDate = row.OrderDate,
            InspOrderNo = row.OrderNo,
            InspOrderStatus = (int)InspOrderStatus.Create,
            SourceType = "RxIqcNotification",
            SourceId = row.Id,
            ControlPlanStage = (int)ControlPlanStage.IQC,
            SipId = sipId,
            InventoryId = inventoryId,
            BatchNo = row.BatchNo ?? string.Empty,
            Qty = row.Qty,
            QualifiedQty = 0,
            CreatedAt = now,
            CreatedBy = userId,
            Memo = $"PO:{row.PoNo} {row.Memo}"
        });
        await db.SaveChangesAsync(cancellationToken);
        return "OK";
    }
}
