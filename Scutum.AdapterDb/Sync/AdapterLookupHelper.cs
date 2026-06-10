using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Sync;

public class AdapterLookupHelper
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly AppSettingArgs _settings;

    public AdapterLookupHelper(IDbContextFactory<ScutumContext> mesFactory, IOptions<AppSettingArgs> settings)
    {
        _mesFactory = mesFactory;
        _settings = settings.Value;
    }

    public async Task<int> ResolveSiteIdAsync(ScutumContext db, CancellationToken ct)
    {
        if (_settings.AdapterDefaultSiteId > 0)
            return _settings.AdapterDefaultSiteId;

        var siteId = await db.Site.AsNoTracking().OrderBy(s => s.SiteId).Select(s => s.SiteId).FirstOrDefaultAsync(ct);
        if (siteId == 0)
            throw new InvalidOperationException("主库未配置站点");
        return siteId;
    }

    public async Task<int?> ResolveAreaIdAsync(ScutumContext db, string areaCode, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(areaCode))
            return null;

        return await db.Area.AsNoTracking()
            .Where(a => a.AreaCode == areaCode)
            .Select(a => (int?)a.AreaId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<int> ResolveInventoryIdAsync(ScutumContext db, string inventoryCode, CancellationToken ct)
    {
        var id = await db.Inventory.AsNoTracking()
            .Where(i => i.InventoryCode == inventoryCode)
            .Select(i => (int?)i.InventoryId)
            .FirstOrDefaultAsync(ct);

        if (id == null)
            throw new InvalidOperationException($"物料不存在: {inventoryCode}");
        return id.Value;
    }

    public async Task<int> ResolveMfgOrderTypeIdAsync(ScutumContext db, string typeCode, CancellationToken ct)
    {
        var id = await db.MfgOrderType.AsNoTracking()
            .Where(t => t.MfgOrderTypeCode == typeCode)
            .Select(t => (int?)t.MfgOrderTypeId)
            .FirstOrDefaultAsync(ct);

        if (id == null)
            throw new InvalidOperationException($"制造订单类型不存在: {typeCode}");
        return id.Value;
    }

    public async Task<int> ResolveMfgOrderIdAsync(ScutumContext db, string mfgOrderNo, CancellationToken ct)
    {
        var id = await db.MfgOrder.AsNoTracking()
            .Where(m => m.MfgOrderNo == mfgOrderNo)
            .Select(m => (int?)m.MfgOrderId)
            .FirstOrDefaultAsync(ct);

        if (id == null)
            throw new InvalidOperationException($"制造订单不存在: {mfgOrderNo}");
        return id.Value;
    }

    public async Task<int?> ResolveStorageZoneIdAsync(ScutumContext db, string storageZoneCode, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(storageZoneCode))
            return null;

        return await db.StorageZone.AsNoTracking()
            .Where(z => z.StorageZoneCode == storageZoneCode)
            .Select(z => (int?)z.StorageZoneId)
            .FirstOrDefaultAsync(ct);
    }

    public async Task<(int UnitGroupId, int UnitId)> ResolveUnitAsync(ScutumContext db, string unitCode, CancellationToken ct)
    {
        var unit = await db.Unit.AsNoTracking()
            .Where(u => u.UnitCode == unitCode)
            .Select(u => new { u.UnitId, u.UnitGroupId })
            .FirstOrDefaultAsync(ct);

        if (unit == null)
            throw new InvalidOperationException($"计量单位不存在: {unitCode}");

        return (unit.UnitGroupId, unit.UnitId);
    }

    public async Task<(int ClassId, int TypeId)> ResolveInventoryDefaultsAsync(ScutumContext db, CancellationToken ct)
    {
        var classCode = _settings.AdapterDefaultInventoryClassCode;
        var typeName = _settings.AdapterDefaultInventoryTypeName;

        int? classId = null;
        if (!string.IsNullOrWhiteSpace(classCode))
        {
            classId = await db.InventoryClass.AsNoTracking()
                .Where(c => c.InventoryClassCode == classCode)
                .Select(c => (int?)c.InventoryClassId)
                .FirstOrDefaultAsync(ct);
        }
        else
        {
            classId = await db.InventoryClass.AsNoTracking().OrderBy(c => c.InventoryClassId)
                .Select(c => (int?)c.InventoryClassId).FirstOrDefaultAsync(ct);
        }

        int? typeId = null;
        if (!string.IsNullOrWhiteSpace(typeName))
        {
            typeId = await db.InventoryType.AsNoTracking()
                .Where(t => t.InventoryTypeName == typeName)
                .Select(t => (int?)t.InventoryTypeId)
                .FirstOrDefaultAsync(ct);
        }
        else
        {
            typeId = await db.InventoryType.AsNoTracking().OrderBy(t => t.InventoryTypeId)
                .Select(t => (int?)t.InventoryTypeId).FirstOrDefaultAsync(ct);
        }

        if (classId == null)
            throw new InvalidOperationException("未找到默认物料分类，请配置 AdapterDefaultInventoryClassCode");
        if (typeId == null)
            throw new InvalidOperationException("未找到默认物料类型，请配置 AdapterDefaultInventoryTypeName");

        return (classId.Value, typeId.Value);
    }

    public int ResolveSystemUserId() => _settings.AdapterSystemUserId > 0 ? _settings.AdapterSystemUserId : 1;
}
