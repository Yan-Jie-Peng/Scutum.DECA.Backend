using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.AdapterDb.Models;
using Scutum.AdapterDb.Sync;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Handlers;

/// <summary>ExInventory 入站：第三方存货主数据 → 主库 Inventory</summary>
public class ExInventoryInboundHandler : AdapterInboundHandlerBase<ExInventory>
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AdapterLookupHelper _lookup;

    public ExInventoryInboundHandler(
        IDbContextFactory<AdapterDbContext> adapterFactory,
        IDbContextFactory<ScutumContext> mesFactory,
        AdapterLookupHelper lookup,
        ILogger<ExInventoryInboundHandler> logger)
        : base(adapterFactory, logger)
    {
        _mesFactory = mesFactory;
        _lookup = lookup;
    }

    public override string TableName => "ExInventory";

    protected override async Task<string> ProcessRowAsync(ExInventory row, CancellationToken cancellationToken)
    {
        await using var db = await _mesFactory.CreateDbContextAsync(cancellationToken);
        var unitCode = string.IsNullOrWhiteSpace(row.MainUnit) ? row.StockUnit : row.MainUnit;
        if (string.IsNullOrWhiteSpace(unitCode))
            throw new InvalidOperationException("MainUnit/StockUnit 不能为空");

        var (unitGroupId, unitId) = await _lookup.ResolveUnitAsync(db, unitCode, cancellationToken);
        var (defaultClassId, typeId) = await _lookup.ResolveInventoryDefaultsAsync(db, cancellationToken);
        var classId = !string.IsNullOrWhiteSpace(row.InventoryClass)
            ? await _lookup.ResolveInventoryClassIdAsync(db, row.InventoryClass, cancellationToken)
            : defaultClassId;

        var existing = await db.Inventory.FirstOrDefaultAsync(i => i.InventoryCode == row.InventoryCode, cancellationToken);
        var startDate = row.IsEffective ? row.EffectiveDate : DateTime.Now;
        var endDate = row.IsEffective ? DateTime.MaxValue : DateTime.Now;

        if (existing == null)
        {
            db.Inventory.Add(new Inventory
            {
                InventoryClassId = classId,
                InventoryTypeId = typeId,
                InventoryCode = row.InventoryCode,
                InventoryName = row.InventoryName,
                InventoryModelNo = row.InventoryModelNo ?? string.Empty,
                InventoryExtCode = row.InventoryExtCode ?? string.Empty,
                InventoryBrand = row.InventoryBrand ?? string.Empty,
                InventoryOrigin = row.InventoryOrigin ?? string.Empty,
                UnitGroupId = unitGroupId,
                MainUnitId = unitId,
                StockUnitId = unitId,
                StartDate = startDate,
                EndDate = endDate,
                HasBatch = row.HasBatch,
                BatchMode = 0,
                HasSN = row.HasSN,
                HasGtin = row.HasGtin,
                HasShelfLife = row.HasShelfLife,
                ShelfLifeDays = row.ShelfLifeDays,
                IsSelf = row.IsSelf,
                IsPurchase = row.IsPurchase,
                IsOutsourcing = row.IsOutsourcing,
                IsSale = row.IsSale,
                IsParts = false,
                Memo = row.Memo ?? string.Empty
            });
        }
        else
        {
            existing.InventoryClassId = classId;
            existing.InventoryName = row.InventoryName;
            existing.InventoryModelNo = row.InventoryModelNo ?? string.Empty;
            existing.InventoryExtCode = row.InventoryExtCode ?? string.Empty;
            existing.InventoryBrand = row.InventoryBrand ?? string.Empty;
            existing.InventoryOrigin = row.InventoryOrigin ?? string.Empty;
            existing.UnitGroupId = unitGroupId;
            existing.MainUnitId = unitId;
            existing.StockUnitId = unitId;
            existing.StartDate = startDate;
            existing.EndDate = endDate;
            //existing.HasBatch = row.HasBatch;
            //existing.HasSN = row.HasSN;
            //existing.HasGtin = row.HasGtin;
            //existing.HasShelfLife = row.HasShelfLife;
            //existing.ShelfLifeDays = row.ShelfLifeDays;
            //existing.IsSelf = row.IsSelf;
            //existing.IsPurchase = row.IsPurchase;
            //existing.IsOutsourcing = row.IsOutsourcing;
            //existing.IsSale = row.IsSale;
            existing.Memo = row.Memo ?? string.Empty;
        }

        await db.SaveChangesAsync(cancellationToken);
        return "OK";
    }
}
