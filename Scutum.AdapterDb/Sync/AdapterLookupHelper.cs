using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Sync;

/// <summary>
/// 入站/出站共用的主库编码解析与默认配置读取。
/// </summary>
public class AdapterLookupHelper
{
    private readonly IDbContextFactory<ScutumContext> _mesFactory;
    private readonly IConfiguration _configuration;

    public AdapterLookupHelper(IDbContextFactory<ScutumContext> mesFactory, IConfiguration configuration)
    {
        _mesFactory = mesFactory;
        _configuration = configuration;
    }

    /// <summary>解析站点 Id；未配置时取主库第一个站点</summary>
    public async Task<int> ResolveSiteIdAsync(ScutumContext db, CancellationToken ct)
    {
        if (_configuration.GetAdapterDefaultSiteId() > 0)
            return _configuration.GetAdapterDefaultSiteId();

        var siteId = await db.Site.AsNoTracking().OrderBy(s => s.SiteId).Select(s => s.SiteId).FirstOrDefaultAsync(ct);
        if (siteId == 0)
            throw new InvalidOperationException("主库未配置站点");
        return siteId;
    }

    /// <summary>按区域编码解析 AreaId</summary>
    public async Task<int?> ResolveAreaIdAsync(ScutumContext db, string areaCode, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(areaCode))
            return null;

        return await db.Area.AsNoTracking()
            .Where(a => a.AreaCode == areaCode)
            .Select(a => (int?)a.AreaId)
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>按部门编码解析 DeptId，并从 DeptArea 取 IsDefault 的默认 AreaId</summary>
    public async Task<(int DeptId, int AreaId)> ResolveDeptAndDefaultAreaAsync(ScutumContext db, string deptCode, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(deptCode))
            throw new InvalidOperationException("部门编码不能为空");

        var deptId = await db.Department.AsNoTracking()
            .Where(d => d.DeptCode == deptCode)
            .Select(d => (int?)d.DeptId)
            .FirstOrDefaultAsync(ct);

        if (deptId == null)
            throw new InvalidOperationException($"部门不存在: {deptCode}");

        var areaId = await db.DeptArea.AsNoTracking()
            .Where(da => da.DeptId == deptId && da.IsDefault)
            .Select(da => (int?)da.AreaId)
            .FirstOrDefaultAsync(ct);

        if (areaId == null)
            throw new InvalidOperationException($"部门【{deptCode}】未配置默认车间，请在 DeptArea 中设置 IsDefault");

        return (deptId.Value, areaId.Value);
    }

    /// <summary>按部门编码解析 Department，返回 (DeptId, 从Memo中解析的AreaId)</summary>
    public async Task<(int DeptId, int? AreaId)> ResolveDepartmentAsync(ScutumContext db, string areaCode, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(areaCode))
            throw new InvalidOperationException("车间编码/部门编码不能为空");

        var dept = await db.Department.AsNoTracking()
            .Where(d => d.DeptCode == areaCode)
            .Select(d => new { d.DeptId, d.Memo })
            .FirstOrDefaultAsync(ct)
            ?? throw new InvalidOperationException($"部门不存在: {areaCode}");

        int? areaId = null;
        if (!string.IsNullOrWhiteSpace(dept.Memo) && int.TryParse(dept.Memo, out var parsedAreaId))
            areaId = parsedAreaId;

        return (dept.DeptId, areaId);
    }

    /// <summary>按物料编码解析 InventoryId</summary>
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

    /// <summary>按类型编码解析 MfgOrderTypeId</summary>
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

    /// <summary>按制造订单号解析 MfgOrderId</summary>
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

    /// <summary>按库区编码解析 StorageZoneId</summary>
    public async Task<int?> ResolveStorageZoneIdAsync(ScutumContext db, string storageZoneCode, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(storageZoneCode))
            return null;

        return await db.StorageZone.AsNoTracking()
            .Where(z => z.StorageZoneCode == storageZoneCode)
            .Select(z => (int?)z.StorageZoneId)
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>按单位编码解析计量单位</summary>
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

    /// <summary>按物料分类编码解析 InventoryClassId</summary>
    public async Task<int> ResolveInventoryClassIdAsync(ScutumContext db, string inventoryClassCode, CancellationToken ct)
    {
        var id = await db.InventoryClass.AsNoTracking()
            .Where(c => c.InventoryClassCode == inventoryClassCode)
            .Select(c => (int?)c.InventoryClassId)
            .FirstOrDefaultAsync(ct);

        if (id == null)
            throw new InvalidOperationException($"物料分类不存在: {inventoryClassCode}");
        return id.Value;
    }

    /// <summary>解析入站存货同步默认物料分类与类型</summary>
    public async Task<(int ClassId, int TypeId)> ResolveInventoryDefaultsAsync(ScutumContext db, CancellationToken ct)
    {
        var classCode = _configuration.GetAdapterDefaultInventoryClassCode();
        var typeName = _configuration.GetAdapterDefaultInventoryTypeName();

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

    /// <summary>自动业务记录使用的系统用户 Id</summary>
    public int ResolveSystemUserId() => _configuration.GetAdapterSystemUserId();
}
