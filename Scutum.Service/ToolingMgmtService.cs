using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class ToolingMgmtService : IToolingMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public ToolingMgmtService(ScutumContext context, IOptions<AppSettingArgs> settings)
        {
            _DbContext = context;
            _Appsetting = settings;
        }

        #region 枚举

        public List<EnumEntry<ToolingStockBizType, int>> GetToolingStockBizTypeList() =>
            EnumHelper.ConvertEnumToEntryList<ToolingStockBizType, int>();

        public List<EnumEntry<ToolingSetupType, int>> GetToolingSetupTypeList() =>
            EnumHelper.ConvertEnumToEntryList<ToolingSetupType, int>();

        #endregion

        #region ToolingType

        public int CreateToolingType(ToolingTypeDto entity)
        {
            try
            {
                if (_DbContext.ToolingType.Any(m => m.ToolingTypeCode == entity.ToolingTypeCode))
                    throw new BusinessException("工装类型编号已存在");

                using var ts = _DbContext.Database.BeginTransaction();

                var model = new ToolingType()
                {
                    ToolingTypeId = 0,
                    ToolingTypeCode = entity.ToolingTypeCode,
                    ToolingTypeName = entity.ToolingTypeName,
                    HasStorage = entity.HasStorage,
                    NeedSetup = entity.NeedSetup,
                    Memo = entity.Memo ?? "",
                };
                _DbContext.ToolingType.Add(model);
                _DbContext.SaveChanges();

                SyncToolingStorageZones(model.ToolingTypeId, entity);

                ts.Commit();
                return model.ToolingTypeId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateToolingType(ToolingTypeDto entity)
        {
            try
            {
                var model = _DbContext.ToolingType.FirstOrDefault(a => a.ToolingTypeId == entity.ToolingTypeId);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                if (_DbContext.ToolingType.Any(m => m.ToolingTypeCode == entity.ToolingTypeCode && m.ToolingTypeId != entity.ToolingTypeId))
                    throw new BusinessException("工装类型编号已存在");

                if (model.HasStorage && !entity.HasStorage &&
                    HasToolingTypeCurrentStock(entity.ToolingTypeId))
                    throw new BusinessException("该工装类型下存在库存，无法关闭仓储管理");

                using var ts = _DbContext.Database.BeginTransaction();

                model.ToolingTypeCode = entity.ToolingTypeCode;
                model.ToolingTypeName = entity.ToolingTypeName;
                model.HasStorage = entity.HasStorage;
                model.NeedSetup = entity.NeedSetup;
                model.Memo = entity.Memo ?? "";
                _DbContext.SaveChanges();

                SyncToolingStorageZones(model.ToolingTypeId, entity);

                ts.Commit();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteToolingTypeByID(int id)
        {
            try
            {
                using var ts = _DbContext.Database.BeginTransaction();

                var model = _DbContext.ToolingType.Find(id);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                if (_DbContext.Tooling.Any(m => m.ToolingTypeId == id))
                    throw new BusinessException("该工装类型下存在工装，无法删除");

                _DbContext.ToolingStorageZone.RemoveRange(
                    _DbContext.ToolingStorageZone.Where(m => m.ToolingTypeId == id));
                _DbContext.ToolingType.Remove(model);
                _DbContext.SaveChanges();

                ts.Commit();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ToolingTypeDto GetToolingTypeByID(int id)
        {
            try
            {
                var query = from a in _DbContext.ToolingType.AsNoTracking()
                            where a.ToolingTypeId == id
                            select new ToolingTypeDto
                            {
                                ToolingTypeId = a.ToolingTypeId,
                                ToolingTypeCode = a.ToolingTypeCode,
                                ToolingTypeName = a.ToolingTypeName,
                                HasStorage = a.HasStorage,
                                NeedSetup = a.NeedSetup,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未找到记录.");

                model.StorageZones = GetToolingStorageZones(id);
                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ToolingTypeDto> GetToolingTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.ToolingType.AsNoTracking()
                            select new ToolingTypeDto
                            {
                                ToolingTypeId = a.ToolingTypeId,
                                ToolingTypeCode = a.ToolingTypeCode,
                                ToolingTypeName = a.ToolingTypeName,
                                HasStorage = a.HasStorage,
                                NeedSetup = a.NeedSetup,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private List<ToolingStorageZoneDto> GetToolingStorageZones(int toolingTypeId) =>
            (from tz in _DbContext.ToolingStorageZone.AsNoTracking()
             join sz in _DbContext.StorageZone.AsNoTracking() on tz.StorageZoneId equals sz.StorageZoneId
             where tz.ToolingTypeId == toolingTypeId
             orderby sz.StorageZoneCode
             select new ToolingStorageZoneDto
             {
                 ToolingStorageZoneId = tz.ToolingStorageZoneId,
                 ToolingTypeId = tz.ToolingTypeId,
                 StorageZoneId = tz.StorageZoneId,
                 StorageZoneCode = sz.StorageZoneCode,
                 StorageZoneName = sz.StorageZoneName,
             }).ToList();

        private void SyncToolingStorageZones(int toolingTypeId, ToolingTypeDto entity)
        {
            var zones = entity.StorageZones ?? new List<ToolingStorageZoneDto>();

            if (!entity.HasStorage)
            {
                if (zones.Count > 0)
                    throw new BusinessException("无需仓储管理的工装类型不能配置库区");

                _DbContext.ToolingStorageZone.RemoveRange(
                    _DbContext.ToolingStorageZone.Where(x => x.ToolingTypeId == toolingTypeId));
                _DbContext.SaveChanges();
                return;
            }

            if (zones.Count == 0)
                throw new BusinessException("启用仓储管理时必须指定至少一个库区");

            var storageZoneIds = zones.Select(z => z.StorageZoneId).ToList();
            if (storageZoneIds.Any(id => id <= 0))
                throw new BusinessException("库区无效");

            if (storageZoneIds.Distinct().Count() != storageZoneIds.Count)
                throw new BusinessException("库区配置不能重复");

            foreach (var storageZoneId in storageZoneIds.Distinct())
            {
                var storageZone = _DbContext.StorageZone.FirstOrDefault(x => x.StorageZoneId == storageZoneId);
                if (storageZone == null)
                    throw new BusinessException("库区不存在");

                if (storageZone.IsDisable)
                    throw new BusinessException($"库区「{storageZone.StorageZoneName}」已禁用");

                if (!storageZone.HasStorageUnit)
                    throw new BusinessException($"库区「{storageZone.StorageZoneName}」未启用货位管理");
            }

            _DbContext.ToolingStorageZone.RemoveRange(
                _DbContext.ToolingStorageZone.Where(x => x.ToolingTypeId == toolingTypeId));

            foreach (var storageZoneId in storageZoneIds.Distinct())
            {
                _DbContext.ToolingStorageZone.Add(new ToolingStorageZone
                {
                    ToolingTypeId = toolingTypeId,
                    StorageZoneId = storageZoneId,
                });
            }

            _DbContext.SaveChanges();
        }

        private bool HasToolingTypeCurrentStock(int toolingTypeId) =>
            (from tooling in _DbContext.Tooling
             join stock in _DbContext.ToolingCurrentStock on tooling.ToolingId equals stock.ToolingId
             where tooling.ToolingTypeId == toolingTypeId && stock.Qty > 0
             select stock).Any();

        private void EnsureStorageZoneAllowed(int toolingTypeId, int storageZoneId)
        {
            if (storageZoneId <= 0)
                throw new BusinessException("库区无效");

            if (!_DbContext.ToolingStorageZone.Any(x =>
                    x.ToolingTypeId == toolingTypeId && x.StorageZoneId == storageZoneId))
                throw new BusinessException("该库区不允许存放此类型工装");
        }

        private int ResolveStorageZoneId((int StorageZoneId, int StorageUnitId, int StorageCellId) location)
        {
            if (location.StorageZoneId > 0)
                return location.StorageZoneId;

            if (location.StorageUnitId <= 0)
                return 0;

            return _DbContext.StorageUnit
                .Where(u => u.StorageUnitId == location.StorageUnitId)
                .Select(u => u.StorageZoneId)
                .FirstOrDefault();
        }

        #endregion

        #region Tooling

        public void CreateToolingList(List<ToolingDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var entity in entities)
                    {
                        if (_DbContext.Tooling.Any(m => m.ToolingCode == entity.ToolingCode))
                            throw new BusinessException("工装编号已存在");

                        var toolingType = _DbContext.ToolingType.FirstOrDefault(m => m.ToolingTypeName == entity.ToolingTypeName);
                        if (toolingType == null)
                            throw new BusinessException("工装类型不存在");

                        entity.ToolingTypeId = toolingType.ToolingTypeId;
                        CreateToolingInternal(entity);
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int CreateTooling(ToolingDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var id = CreateToolingInternal(entity);
                    ts.Commit();
                    return id;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateTooling(ToolingDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Tooling
                        .Include(a => a.InjectionMold)
                        .FirstOrDefault(a => a.ToolingId == entity.ToolingId);
                    if (model == null)
                        throw new BusinessException("未找到记录.");

                    if (_DbContext.Tooling.Any(m => m.ToolingCode == entity.ToolingCode && m.ToolingId != entity.ToolingId))
                        throw new BusinessException("工装编号已存在");

                    if (!_DbContext.ToolingType.Any(m => m.ToolingTypeId == entity.ToolingTypeId))
                        throw new BusinessException("工装类型不存在");

                    model.ToolingTypeId = entity.ToolingTypeId;
                    model.ToolingCode = entity.ToolingCode;
                    model.ToolingName = entity.ToolingName;
                    model.Manufacturer = entity.Manufacturer;
                    model.MfgDate = entity.MfgDate;
                    model.Memo = entity.Memo;
                    SyncInjectionMold(model, entity);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteToolingByID(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Tooling.Find(id);
                    if (model == null)
                        throw new BusinessException("未找到记录.");

                    _DbContext.ToolingStockRecord.RemoveRange(_DbContext.ToolingStockRecord.Where(a => a.ToolingId == id));
                    _DbContext.ToolingCurrentStock.RemoveRange(_DbContext.ToolingCurrentStock.Where(a => a.ToolingId == id));
                    _DbContext.ToolingSetupRecord.RemoveRange(_DbContext.ToolingSetupRecord.Where(a => a.ToolingId == id));
                    _DbContext.InjectionMold.RemoveRange(_DbContext.InjectionMold.Where(a => a.ToolingId == id));
                    _DbContext.Tooling.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ToolingDto GetToolingByID(int id)
        {
            try
            {
                var model = BuildToolingQuery().FirstOrDefault(a => a.ToolingId == id);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ToolingDto GetToolingByCode(string code)
        {
            try
            {
                var model = BuildToolingQuery().FirstOrDefault(a => a.ToolingCode == code);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ToolingDto> GetToolingList(QueryCondition queryCondition)
        {
            try
            {
                return BuildToolingQuery().ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private int CreateToolingInternal(ToolingDto entity)
        {
            if (_DbContext.Tooling.Any(m => m.ToolingCode == entity.ToolingCode))
                throw new BusinessException("工装编号已存在");

            if (!_DbContext.ToolingType.Any(m => m.ToolingTypeId == entity.ToolingTypeId))
                throw new BusinessException("工装类型不存在");

            var model = new Tooling
            {
                ToolingId = 0,
                ToolingTypeId = entity.ToolingTypeId,
                ToolingCode = entity.ToolingCode,
                ToolingName = entity.ToolingName,
                Manufacturer = entity.Manufacturer ?? "",
                MfgDate = entity.MfgDate,
                Memo = entity.Memo ?? "",
            };

            if (HasInjectionMoldData(entity))
                model.InjectionMold.Add(CreateInjectionMoldFromDto(entity.InjectionMold));

            _DbContext.Tooling.Add(model);
            _DbContext.SaveChanges();
            return model.ToolingId;
        }

        private static bool HasInjectionMoldData(ToolingDto entity) =>
            entity.InjectionMold != null && HasInjectionMoldData(entity.InjectionMold);

        private static bool HasInjectionMoldData(InjectionMoldDto dto) =>
            dto.Depth > 0 || dto.Width > 0 || dto.Height > 0 ||
            dto.CavityQty > 0 || dto.UsefulCavityQty > 0 ||
            dto.StandardWorkTimes > 0 || dto.CurrentWorkTimes > 0;

        private static InjectionMold CreateInjectionMoldFromDto(InjectionMoldDto dto) => new()
        {
            Depth = dto.Depth,
            Width = dto.Width,
            Height = dto.Height,
            CavityQty = dto.CavityQty,
            UsefulCavityQty = dto.UsefulCavityQty,
            StandardWorkTimes = dto.StandardWorkTimes,
            CurrentWorkTimes = dto.CurrentWorkTimes
        };

        private static void ApplyInjectionMoldFromDto(InjectionMold mold, InjectionMoldDto dto)
        {
            mold.Depth = dto.Depth;
            mold.Width = dto.Width;
            mold.Height = dto.Height;
            mold.CavityQty = dto.CavityQty;
            mold.UsefulCavityQty = dto.UsefulCavityQty;
            mold.StandardWorkTimes = dto.StandardWorkTimes;
            mold.CurrentWorkTimes = dto.CurrentWorkTimes;
        }

        private void SyncInjectionMold(Tooling model, ToolingDto entity)
        {
            var mold = model.InjectionMold.FirstOrDefault();
            if (HasInjectionMoldData(entity))
            {
                if (mold == null)
                    model.InjectionMold.Add(CreateInjectionMoldFromDto(entity.InjectionMold));
                else
                    ApplyInjectionMoldFromDto(mold, entity.InjectionMold);
            }
            else if (mold != null)
            {
                _DbContext.InjectionMold.Remove(mold);
            }
        }

        private IQueryable<ToolingDto> BuildToolingQuery() =>
            from a in _DbContext.Tooling.AsNoTracking()
            join b in _DbContext.ToolingType.AsNoTracking() on a.ToolingTypeId equals b.ToolingTypeId
            join e in _DbContext.InjectionMold.AsNoTracking() on a.ToolingId equals e.ToolingId into eTemp
            from es in eTemp.DefaultIfEmpty()
            select new ToolingDto
            {
                ToolingId = a.ToolingId,
                ToolingTypeId = a.ToolingTypeId,
                ToolingTypeName = b.ToolingTypeName,
                ToolingCode = a.ToolingCode,
                ToolingName = a.ToolingName,
                Manufacturer = a.Manufacturer,
                MfgDate = a.MfgDate,
                Memo = a.Memo,
                InjectionMold = es == null ? null : new InjectionMoldDto
                {
                    InjectionMoldId = es.InjectionMoldId,
                    ToolingId = es.ToolingId,
                    Depth = es.Depth,
                    Width = es.Width,
                    Height = es.Height,
                    CavityQty = es.CavityQty,
                    UsefulCavityQty = es.UsefulCavityQty,
                    StandardWorkTimes = es.StandardWorkTimes,
                    CurrentWorkTimes = es.CurrentWorkTimes
                }
            };

        #endregion

        #region ToolingSetupRecord

        public int CreateToolingSetupRecord(ToolingSetupRecordDto entity)
        {
            try
            {
                var tooling = _DbContext.Tooling
                    .Include(t => t.ToolingType)
                    .FirstOrDefault(t => t.ToolingId == entity.ToolingId);
                if (tooling == null)
                    throw new BusinessException("工装不存在");

                if (!_DbContext.Eq.Any(e => e.EqId == entity.EqId))
                    throw new BusinessException("设备不存在");

                if (entity.OperatedBy <= 0 || !_DbContext.User.Any(u => u.UserId == entity.OperatedBy))
                    throw new BusinessException("操作人不存在");

                if (!Enum.IsDefined(typeof(ToolingSetupType), entity.ToolingSetupType))
                    throw new BusinessException("上下模类型无效");

                var model = new ToolingSetupRecord
                {
                    ToolingId = entity.ToolingId,
                    ToolingSetupType = entity.ToolingSetupType,
                    EqId = entity.EqId,
                    OperatedBy = entity.OperatedBy,
                    OperatedAt = entity.OperatedAt == default ? DateTime.Now : entity.OperatedAt,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.ToolingSetupRecord.Add(model);
                _DbContext.SaveChanges();
                return model.ToolingOpRecordId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ToolingSetupRecordDto GetToolingSetupRecordByID(int id)
        {
            try
            {
                var model = BuildToolingSetupRecordQuery().FirstOrDefault(a => a.ToolingOpRecordId == id);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ToolingSetupRecordDto> GetToolingSetupRecordList(QueryCondition queryCondition)
        {
            try
            {
                return BuildToolingSetupRecordQuery().ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private IQueryable<ToolingSetupRecordDto> BuildToolingSetupRecordQuery() =>
            from a in _DbContext.ToolingSetupRecord.AsNoTracking()
            join b in _DbContext.Tooling.AsNoTracking() on a.ToolingId equals b.ToolingId
            join c in _DbContext.Eq.AsNoTracking() on a.EqId equals c.EqId
            join d in _DbContext.User.AsNoTracking() on a.OperatedBy equals d.UserId
            select new ToolingSetupRecordDto
            {
                ToolingOpRecordId = a.ToolingOpRecordId,
                ToolingId = a.ToolingId,
                ToolingCode = b.ToolingCode,
                ToolingName = b.ToolingName,
                ToolingSetupType = a.ToolingSetupType,
                EqId = a.EqId,
                EqCode = c.EqCode,
                EqName = c.EqName,
                OperatedBy = a.OperatedBy,
                OperatedByName = d.UserName,
                OperatedAt = a.OperatedAt,
                Memo = a.Memo
            };

        #endregion

        #region 工装仓储

        public void InboundTooling(ToolingStockRecordDto entity)
        {
            try
            {
                using var ts = _DbContext.Database.BeginTransaction();
                ApplyToolingStockMovement(entity, ToolingStockBizType.Inbound);
                ts.Commit();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void OutboundTooling(ToolingStockRecordDto entity)
        {
            try
            {
                using var ts = _DbContext.Database.BeginTransaction();
                ApplyToolingStockMovement(entity, ToolingStockBizType.Outbound);
                ts.Commit();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private void ApplyToolingStockMovement(ToolingStockRecordDto entity, ToolingStockBizType bizType)
        {
            var tooling = _DbContext.Tooling
                .Include(t => t.ToolingType)
                .FirstOrDefault(m => m.ToolingId == entity.ToolingId);
            if (tooling == null)
                throw new BusinessException("工装不存在");

            if (!tooling.ToolingType.HasStorage)
                throw new BusinessException("该工装类型无需仓储管理");

            var location = ResolveStorageLocation(entity);
            EnsureStorageZoneAllowed(
                tooling.ToolingTypeId,
                ResolveStorageZoneId(location));

            var operatedAt = entity.OperatedAt == default ? DateTime.Now : entity.OperatedAt;

            if (bizType == ToolingStockBizType.Outbound)
            {
                var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == entity.ToolingId);
                if (currentStock == null || currentStock.Qty <= 0)
                    throw new BusinessException("工装当前无库存，无法出库");
            }

            var model = new ToolingStockRecord
            {
                ToolingStockBizType = (int)bizType,
                ToolingId = entity.ToolingId,
                StorageZoneId = location.StorageZoneId,
                StorageCellId = location.StorageCellId,
                StorageUnitId = location.StorageUnitId,
                OperatedBy = entity.OperatedBy,
                OperatedAt = operatedAt,
                Memo = entity.Memo ?? ""
            };
            _DbContext.ToolingStockRecord.Add(model);
            _DbContext.SaveChanges();

            if (bizType == ToolingStockBizType.Inbound)
                ApplyInboundToCurrentStock(entity.ToolingId, location);
            else
                ApplyOutboundFromCurrentStock(entity.ToolingId);
        }

        private (int StorageZoneId, int StorageUnitId, int StorageCellId) ResolveStorageLocation(ToolingStockRecordDto entity)
        {
            if (entity.StorageZoneId == 0 && entity.StorageUnitId > 0 && entity.StorageCellId > 0)
            {
                if (!_DbContext.StorageCell.Any(m => m.StorageCellId == entity.StorageCellId))
                    throw new BusinessException("存储单元格不存在");

                return (entity.StorageZoneId, entity.StorageUnitId, entity.StorageCellId);
            }

            if (entity.StorageZoneId > 0 && entity.StorageUnitId == 0 && entity.StorageCellId == 0)
            {
                var unit = _DbContext.StorageUnit.FirstOrDefault(x => x.StorageZoneId == entity.StorageZoneId);
                if (unit == null)
                    throw new BusinessException("库区下无可用货位");

                var cell = _DbContext.StorageCell.FirstOrDefault(x => x.StorageUnitId == unit.StorageUnitId);
                if (cell == null)
                    throw new BusinessException("库区下无可用货位");

                return (entity.StorageZoneId, unit.StorageUnitId, cell.StorageCellId);
            }

            throw new BusinessException("请指定库位信息（库区或货位单元格）");
        }

        private void ApplyInboundToCurrentStock(int toolingId, (int StorageZoneId, int StorageUnitId, int StorageCellId) location)
        {
            var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == toolingId);
            if (currentStock == null)
            {
                _DbContext.ToolingCurrentStock.Add(new ToolingCurrentStock
                {
                    ToolingId = toolingId,
                    StorageZoneId = location.StorageZoneId,
                    StorageCellId = location.StorageCellId,
                    StorageUnitId = location.StorageUnitId,
                    Qty = 1,
                });
            }
            else
            {
                currentStock.StorageZoneId = location.StorageZoneId;
                currentStock.StorageCellId = location.StorageCellId;
                currentStock.StorageUnitId = location.StorageUnitId;
                currentStock.Qty += 1;
            }

            _DbContext.SaveChanges();
        }

        private void ApplyOutboundFromCurrentStock(int toolingId)
        {
            var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == toolingId);
            if (currentStock == null)
                return;

            if (currentStock.Qty <= 1)
                _DbContext.ToolingCurrentStock.Remove(currentStock);
            else
                currentStock.Qty -= 1;

            _DbContext.SaveChanges();
        }

        public ToolingStockRecordDto GetToolingStockRecordByID(int id)
        {
            try
            {
                var query = from a in _DbContext.ToolingStockRecord.AsNoTracking()
                            join b in _DbContext.Tooling.AsNoTracking() on a.ToolingId equals b.ToolingId
                            join c in _DbContext.StorageCell.AsNoTracking() on a.StorageCellId equals c.StorageCellId
                            join d in _DbContext.User.AsNoTracking() on a.OperatedBy equals d.UserId
                            join e in _DbContext.StorageUnit.AsNoTracking() on a.StorageUnitId equals e.StorageUnitId
                            join f in _DbContext.StorageZone.AsNoTracking() on a.StorageZoneId equals f.StorageZoneId
                            where a.ToolingStockRecordId == id
                            select new ToolingStockRecordDto
                            {
                                ToolingStockRecordId = a.ToolingStockRecordId,
                                ToolingStockBizType = a.ToolingStockBizType,
                                ToolingId = a.ToolingId,
                                ToolingCode = b.ToolingCode,
                                ToolingName = b.ToolingName,
                                StorageZoneId = a.StorageZoneId,
                                StorageZoneCode = f.StorageZoneCode,
                                StorageZoneName = f.StorageZoneName,
                                StorageUnitId = a.StorageUnitId,
                                StorageUnitName = e.StorageUnitName,
                                StorageCellId = a.StorageCellId,
                                StorageCellName = c.StorageCellName,
                                OperatedBy = a.OperatedBy,
                                OperatedByName = d.UserName,
                                OperatedAt = a.OperatedAt,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ToolingStockRecordDto> GetToolingStockRecordList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.ToolingStockRecord.AsNoTracking()
                            join b in _DbContext.Tooling.AsNoTracking() on a.ToolingId equals b.ToolingId
                            join c in _DbContext.StorageCell.AsNoTracking() on a.StorageCellId equals c.StorageCellId
                            join d in _DbContext.User.AsNoTracking() on a.OperatedBy equals d.UserId
                            join e in _DbContext.StorageUnit.AsNoTracking() on a.StorageUnitId equals e.StorageUnitId
                            join f in _DbContext.StorageZone.AsNoTracking() on a.StorageZoneId equals f.StorageZoneId
                            select new ToolingStockRecordDto
                            {
                                ToolingStockRecordId = a.ToolingStockRecordId,
                                ToolingStockBizType = a.ToolingStockBizType,
                                ToolingId = a.ToolingId,
                                ToolingCode = b.ToolingCode,
                                ToolingName = b.ToolingName,
                                StorageZoneId = a.StorageZoneId,
                                StorageZoneCode = f.StorageZoneCode,
                                StorageZoneName = f.StorageZoneName,
                                StorageUnitId = a.StorageUnitId,
                                StorageUnitName = e.StorageUnitName,
                                StorageCellId = a.StorageCellId,
                                StorageCellName = c.StorageCellName,
                                OperatedBy = a.OperatedBy,
                                OperatedByName = d.UserName,
                                OperatedAt = a.OperatedAt,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ToolingCurrentStockDto> GetToolingCurrentStock(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.ToolingCurrentStock.AsNoTracking()
                            join b in _DbContext.Tooling.AsNoTracking() on a.ToolingId equals b.ToolingId
                            join c in _DbContext.StorageCell.AsNoTracking() on a.StorageCellId equals c.StorageCellId
                            join d in _DbContext.StorageUnit.AsNoTracking() on a.StorageUnitId equals d.StorageUnitId
                            join e in _DbContext.StorageZone.AsNoTracking() on a.StorageZoneId equals e.StorageZoneId
                            select new ToolingCurrentStockDto
                            {
                                ToolingCurrentStockId = a.ToolingCurrentStockId,
                                ToolingId = a.ToolingId,
                                StorageZoneId = a.StorageZoneId,
                                StorageCellId = a.StorageCellId,
                                StorageUnitId = a.StorageUnitId,
                                Qty = a.Qty,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion
    }
}
