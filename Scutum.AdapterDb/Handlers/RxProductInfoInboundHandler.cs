using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>RxProductInfo 入站：成品退回通知（当前仅校验关联数据）</summary>
public class RxProductInfoInboundHandler : AdapterInboundHandlerBase<RxProductInfo>
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterLookupHelper _lookup;

    public RxProductInfoInboundHandler(
        IDbContextFactory<AdapterDbContext> adapterFactory,
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterLookupHelper lookup,
        ILogger<RxProductInfoInboundHandler> logger)
        : base(adapterFactory, logger)
    {
        _mesFactory = mesFactory;
        _lookup = lookup;
    }

    public override string TableName => "RxProductInfo";

    protected override async Task<string> ProcessRowAsync(RxProductInfo row, CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        await _lookup.ResolveMfgOrderIdAsync(db, row.MfgOrderNo, cancellationToken);
        await _lookup.ResolveInventoryIdAsync(db, row.ProductCode, cancellationToken);
        // 产成品退回由 ERP 驱动，主库仅校验关联数据存在后确认接收
        return $"退回通知已接收 OrderNo={row.OrderNo}";
    }
}
