using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>RxOqcNotification 入站：OQC 检验通知 → 主库 InspOrder</summary>
public class RxOqcNotificationInboundHandler : AdapterInboundHandlerBase<RxOqcNotification>
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterLookupHelper _lookup;

    public RxOqcNotificationInboundHandler(
        IDbContextFactory<AdapterDbContext> adapterFactory,
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterLookupHelper lookup,
        ILogger<RxOqcNotificationInboundHandler> logger)
        : base(adapterFactory, logger)
    {
        _mesFactory = mesFactory;
        _lookup = lookup;
    }

    public override string TableName => "RxOqcNotification";

    protected override async Task<string> ProcessRowAsync(RxOqcNotification row, CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        if (await db.InspOrder.AnyAsync(o => o.InspOrderNo == row.OrderNo, cancellationToken))
            return "检验单已存在，跳过";

        var inventoryId = await _lookup.ResolveInventoryIdAsync(db, row.InventoryCode, cancellationToken);
        var sipId = await db.Sip.AsNoTracking()
            .Where(s => s.SipType == (int)ControlPlanStage.OQC)
            .OrderBy(s => s.SipId)
            .Select(s => s.SipId)
            .FirstOrDefaultAsync(cancellationToken);

        if (sipId == 0)
            throw new InvalidOperationException("未找到 OQC 质检规程");

        var userId = _lookup.ResolveSystemUserId();
        var now = DateTime.Now;
        db.InspOrder.Add(new InspOrder
        {
            InspOrderDate = row.OrderDate,
            InspOrderNo = row.OrderNo,
            InspOrderStatus = (int)InspOrderStatus.Create,
            SourceType = "RxOqcNotification",
            SourceId = row.Id,
            ControlPlanStage = (int)ControlPlanStage.OQC,
            SipId = sipId,
            InventoryId = inventoryId,
            BatchNo = row.BatchNo ?? string.Empty,
            Qty = row.Qty,
            QualifiedQty = 0,
            CreatedAt = now,
            CreatedBy = userId,
            Memo = $"SO:{row.SoNo} {row.Memo}"
        });
        await db.SaveChangesAsync(cancellationToken);
        return "OK";
    }
}
