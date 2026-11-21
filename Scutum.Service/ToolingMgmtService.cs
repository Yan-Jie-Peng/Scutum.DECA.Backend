using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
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
        private readonly IHttpContextAccessor _httpContext;

        public ToolingMgmtService(ScutumContext context, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _httpContext = httpContext;
        }

        #region 枚举

        public List<EnumEntry<ToolingStockBizType, int>> GetToolingStockBizTypeList() =>
            EnumHelper.ConvertEnumToEntryList<ToolingStockBizType, int>();

        public List<EnumEntry<ToolingSetupType, int>> GetToolingSetupTypeList() =>
            EnumHelper.ConvertEnumToEntryList<ToolingSetupType, int>();

        public List<EnumEntry<InjectionMoldType, int>> GetInjectionMoldTypeList() =>
            EnumHelper.ConvertEnumToEntryList<InjectionMoldType, int>();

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
            catch (Exception)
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
                    (from tooling in _DbContext.Tooling
                     join stock in _DbContext.ToolingCurrentStock on tooling.ToolingId equals stock.ToolingId
                     where tooling.ToolingTypeId == entity.ToolingTypeId && stock.Qty > 0
                     select stock).Any())
                    throw new BusinessException("该工装类型下存在库存，无法关闭仓储管理");

                using var ts = _DbContext.Database.BeginTransaction();

                model.ToolingTypeCode = entity.ToolingTypeCode;
                model.ToolingTypeName = entity.ToolingTypeName;
                model.HasStorage = entity.HasStorage;
                model.NeedSetup = entity.NeedSetup;
                model.Memo = entity.Memo ?? "";
                _DbContext.SaveChanges();

                //SyncToolingStorageZones(model.ToolingTypeId, entity);

                ts.Commit();
            }
            catch (Exception)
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
            catch (Exception)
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

                model.StorageZones = (from tz in _DbContext.ToolingStorageZone.AsNoTracking()
                                      join sz in _DbContext.StorageZone.AsNoTracking() on tz.StorageZoneId equals sz.StorageZoneId
                                      where tz.ToolingTypeId == id
                                      orderby sz.StorageZoneCode
                                      select new ToolingStorageZoneDto
                                      {
                                          ToolingStorageZoneId = tz.ToolingStorageZoneId,
                                          ToolingTypeId = tz.ToolingTypeId,
                                          StorageZoneId = tz.StorageZoneId,
                                          StorageZoneCode = sz.StorageZoneCode,
                                          StorageZoneName = sz.StorageZoneName,
                                      }).ToList();
                return model;
            }
            catch (Exception)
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
            catch (Exception)
            {
                throw;
            }
        }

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
            catch (Exception)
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
            catch (Exception)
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
                            .ThenInclude(m => m.InjectionMoldCavity)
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

                    SaveInjectionMold(model, entity.InjectionMold);

                    _DbContext.SaveChanges();
                    SyncInjectionMoldCavitiesIfNeeded(model, entity.InjectionMold);

                    ts.Commit();
                }
            }
            catch (Exception)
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
                    var moldIds = _DbContext.InjectionMold.Where(a => a.ToolingId == id).Select(a => a.InjectionMoldId).ToList();
                    _DbContext.InjectionMoldCavity.RemoveRange(
                        _DbContext.InjectionMoldCavity.Where(c => moldIds.Contains(c.InjectionMoldId)));
                    _DbContext.InjectionMold.RemoveRange(_DbContext.InjectionMold.Where(a => a.ToolingId == id));
                    _DbContext.Tooling.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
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

                LoadInjectionMoldDetails(model);
                return model;
            }
            catch (Exception)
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

                LoadInjectionMoldDetails(model);
                return model;
            }
            catch (Exception)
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
            catch (Exception)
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

            _DbContext.Tooling.Add(model);
            if (HasInjectionMoldData(entity.InjectionMold))
                SaveInjectionMold(model, entity.InjectionMold);

            _DbContext.SaveChanges();
            SyncInjectionMoldCavitiesIfNeeded(model, entity.InjectionMold);

            return model.ToolingId;
        }

        private static bool HasInjectionMoldData(InjectionMoldDto? dto)
        {
            if (dto == null)
                return false;

            var hasCavityData = dto.IsCavityMgtByProduct
                ? (dto.CavityDetails?.Count ?? 0) > 0
                : dto.CavityQty > 0 || dto.UsefulCavityQty > 0;

            return dto.Depth > 0 || dto.Width > 0 || dto.Height > 0 || dto.Weight > 0 ||
                dto.InjectionMoldType > 0 ||
                dto.StandardWorkTimes > 0 || dto.CurrentWorkTimes > 0 ||
                hasCavityData;
        }

        /// <summary>
        /// 保存注塑模具扩展（仅改实体，不持久化）；无数据时删除已有记录。调用方须在 SaveChanges 后调用 <see cref="SyncInjectionMoldCavitiesIfNeeded"/>。
        /// </summary>
        private void SaveInjectionMold(Tooling tooling, InjectionMoldDto dto)
        {
            var existing = tooling.InjectionMold.FirstOrDefault();

            if (!HasInjectionMoldData(dto))
            {
                if (existing == null)
                    return;

                if (existing.InjectionMoldId > 0)
                    ClearInjectionMoldCavities(existing.InjectionMoldId);

                _DbContext.InjectionMold.Remove(existing);
                return;
            }

            ValidateInjectionMoldDto(dto);

            var mold = existing ?? new InjectionMold();
            if (existing == null)
                tooling.InjectionMold.Add(mold);

            mold.Depth = dto.Depth;
            mold.Width = dto.Width;
            mold.Height = dto.Height;
            mold.Weight = dto.Weight;
            mold.InjectionMoldType = dto.InjectionMoldType;
            mold.IsCavityMgtByProduct = dto.IsCavityMgtByProduct;
            mold.StandardWorkTimes = dto.StandardWorkTimes;
            mold.CurrentWorkTimes = dto.CurrentWorkTimes;

            if (dto.IsCavityMgtByProduct)
            {
                mold.CavityQty = -1;
                mold.UsefulCavityQty = -1;
            }
            else
            {
                mold.CavityQty = dto.CavityQty;
                mold.UsefulCavityQty = dto.UsefulCavityQty;

                if (mold.InjectionMoldId > 0)
                    ClearInjectionMoldCavities(mold.InjectionMoldId);
            }
        }

        private void SyncInjectionMoldCavitiesIfNeeded(Tooling tooling, InjectionMoldDto? dto)
        {
            if (!HasInjectionMoldData(dto) || !dto.IsCavityMgtByProduct)
                return;

            var mold = tooling.InjectionMold.FirstOrDefault();
            if (mold == null || mold.InjectionMoldId <= 0)
                return;

            SyncInjectionMoldCavities(mold.InjectionMoldId, dto.CavityDetails);
        }

        private void LoadInjectionMoldDetails(ToolingDto tooling)
        {
            if (tooling?.InjectionMold == null || tooling.InjectionMold.InjectionMoldId <= 0)
                return;

            if (!tooling.InjectionMold.IsCavityMgtByProduct)
            {
                tooling.InjectionMold.CavityDetails = new List<InjectionMoldCavityDto>();
                return;
            }

            var moldId = tooling.InjectionMold.InjectionMoldId;
            tooling.InjectionMold.CavityDetails = (
                from c in _DbContext.InjectionMoldCavity.AsNoTracking()
                join inv in _DbContext.Inventory.AsNoTracking() on c.InventoryId equals inv.InventoryId
                where c.InjectionMoldId == moldId
                orderby inv.InventoryCode
                select new InjectionMoldCavityDto
                {
                    Id = c.Id,
                    InjectionMoldId = c.InjectionMoldId,
                    InventoryId = c.InventoryId,
                    CavityQty = c.CavityQty,
                    UsefulCavityQty = c.UsefulCavityQty,
                    InventoryCode = inv.InventoryCode,
                    InventoryName = inv.InventoryName
                }).ToList();
        }

        private void ValidateInjectionMoldDto(InjectionMoldDto dto)
        {
            if (dto.InjectionMoldType != 0 && !Enum.IsDefined(typeof(InjectionMoldType), dto.InjectionMoldType))
                throw new BusinessException("注塑模具类型无效");

            if (dto.IsCavityMgtByProduct)
            {
                if (dto.CavityQty > 0 || dto.UsefulCavityQty > 0)
                    throw new BusinessException("按产品管理穴数时，请勿填写模具级穴数字段");

                var details = dto.CavityDetails ?? new List<InjectionMoldCavityDto>();
                if (details.Count == 0)
                    throw new BusinessException("按产品管理穴数时必须维护穴数明细");

                if (details.Select(d => d.InventoryId).Distinct().Count() != details.Count)
                    throw new BusinessException("穴数明细中产品不能重复");

                foreach (var item in details)
                {
                    if (item.CavityQty <= 0)
                        throw new BusinessException("穴数明细中穴数须大于 0");

                    if (item.UsefulCavityQty < 0 || item.UsefulCavityQty > item.CavityQty)
                        throw new BusinessException("穴数明细中可用穴数不能大于穴数");
                }
            }
            else
            {
                if ((dto.CavityDetails?.Count ?? 0) > 0)
                    throw new BusinessException("非按产品管理穴数时，请勿提交穴数明细");

                if (dto.CavityQty <= 0)
                    throw new BusinessException("穴数须大于 0");

                if (dto.UsefulCavityQty < 0 || dto.UsefulCavityQty > dto.CavityQty)
                    throw new BusinessException("可用穴数不能大于穴数");
            }
        }

        private void ClearInjectionMoldCavities(int injectionMoldId)
        {
            _DbContext.InjectionMoldCavity.RemoveRange(
                _DbContext.InjectionMoldCavity.Where(c => c.InjectionMoldId == injectionMoldId));
            _DbContext.SaveChanges();
        }

        private void SyncInjectionMoldCavities(int injectionMoldId, List<InjectionMoldCavityDto> details)
        {
            details ??= new List<InjectionMoldCavityDto>();

            var oldList = _DbContext.InjectionMoldCavity
                .Where(c => c.InjectionMoldId == injectionMoldId)
                .ToList();

            foreach (var old in oldList)
            {
                if (!details.Any(d => d.Id == old.Id))
                    _DbContext.InjectionMoldCavity.Remove(old);
            }
            _DbContext.SaveChanges();

            foreach (var item in details)
            {
                if (item.InventoryId <= 0 || !_DbContext.Inventory.Any(m => m.InventoryId == item.InventoryId))
                    throw new BusinessException("穴数明细中的产品不存在，请检查。");

                var model = item.Id > 0
                    ? _DbContext.InjectionMoldCavity.FirstOrDefault(c => c.Id == item.Id && c.InjectionMoldId == injectionMoldId)
                    : null;

                if (model == null)
                {
                    _DbContext.InjectionMoldCavity.Add(new InjectionMoldCavity
                    {
                        InjectionMoldId = injectionMoldId,
                        InventoryId = item.InventoryId,
                        CavityQty = item.CavityQty,
                        UsefulCavityQty = item.UsefulCavityQty
                    });
                }
                else
                {
                    model.InventoryId = item.InventoryId;
                    model.CavityQty = item.CavityQty;
                    model.UsefulCavityQty = item.UsefulCavityQty;
                }
            }

            _DbContext.SaveChanges();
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
                    Weight = es.Weight,
                    InjectionMoldType = es.InjectionMoldType,
                    IsCavityMgtByProduct = es.IsCavityMgtByProduct,
                    CavityQty = es.CavityQty,
                    UsefulCavityQty = es.UsefulCavityQty,
                    StandardWorkTimes = es.StandardWorkTimes,
                    CurrentWorkTimes = es.CurrentWorkTimes
                }
            };

        #endregion

        #region ToolingSetupRecord

        public int StartToolingSetup(ToolingSetupRecordDto entity)
        {
            try
            {
                var tooling = _DbContext.Tooling
                    .Include(t => t.ToolingType)
                    .FirstOrDefault(t => t.ToolingId == entity.ToolingId);
                if (tooling == null)
                    throw new BusinessException("工装不存在");

                if (!_DbContext.WorkUnit.Any(e => e.WorkUnitId == entity.WorkUnitId))
                    throw new BusinessException("设备单元不存在");

                if (entity.BeginBy <= 0 || !_DbContext.User.Any(u => u.UserId == entity.BeginBy))
                    throw new BusinessException("操作人不存在");

                if (!Enum.IsDefined(typeof(ToolingSetupType), entity.ToolingSetupType))
                    throw new BusinessException("上下模类型无效");

                if (_DbContext.ToolingSetupRecord.Any(a =>
                        a.WorkUnitId == entity.WorkUnitId
                        && a.ToolingSetupType == entity.ToolingSetupType
                        && a.EndAt == null))
                {
                    var actionName = entity.ToolingSetupType == (int)ToolingSetupType.Setup ? "上模" : "下模";
                    throw new BusinessException($"该作业单元存在未结束的{actionName}记录，不能新建");
                }

                var model = new ToolingSetupRecord
                {
                    ToolingId = entity.ToolingId,
                    ToolingSetupType = entity.ToolingSetupType,
                    WorkUnitId = entity.WorkUnitId,
                    BeginBy = entity.BeginBy,
                    BeginAt = DateTime.Now,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.ToolingSetupRecord.Add(model);
                _DbContext.SaveChanges();
                return model.ToolingOpRecordId;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void EndToolingSetup(int id, int userId)
        {
            try
            {
                var model = _DbContext.ToolingSetupRecord.Find(id);
                if (model == null)
                    throw new BusinessException("未查询到记录");

                model.EndBy = userId;
                model.EndAt = DateTime.Now;
                _DbContext.SaveChanges();
            }
            catch (Exception)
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
            catch (Exception)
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
            catch (Exception)
            {
                throw;
            }
        }

        private IQueryable<ToolingSetupRecordDto> BuildToolingSetupRecordQuery() =>
            from a in _DbContext.ToolingSetupRecord.AsNoTracking()
            join b in _DbContext.Tooling.AsNoTracking() on a.ToolingId equals b.ToolingId
            join c in _DbContext.WorkUnit.AsNoTracking().Include(m => m.WorkCenter).Include(m => m.WorkCenter.Area) on a.WorkUnitId equals c.WorkUnitId
            join d in _DbContext.User.AsNoTracking() on a.BeginBy equals d.UserId
            join e in _DbContext.User.AsNoTracking() on a.EndBy equals e.UserId into eTemp
            from ee in eTemp.DefaultIfEmpty()
            select new ToolingSetupRecordDto
            {
                ToolingOpRecordId = a.ToolingOpRecordId,
                ToolingId = a.ToolingId,
                ToolingCode = b.ToolingCode,
                ToolingName = b.ToolingName,
                ToolingSetupType = a.ToolingSetupType,
                AreaId = a.WorkUnit.WorkCenter.AreaId,
                AreaCode = a.WorkUnit.WorkCenter.Area.AreaCode,
                AreaName = a.WorkUnit.WorkCenter.Area.AreaName,
                WorkCenterId = a.WorkUnit.WorkCenterId,
                WorkCenterCode = a.WorkUnit.WorkCenter.WorkCenterCode,
                WorkCenterName = a.WorkUnit.WorkCenter.WorkCenterName,
                WorkUnitId = a.WorkUnitId,
                WorkUnitCode = c.WorkUnitCode,
                WorkUnitName = c.WorkUnitName,
                BeginBy = a.BeginBy,
                BeginByName = d.UserName,
                BeginAt = a.BeginAt,
                EndAt = a.EndAt,
                EndBy = a.EndBy,
                EndByName = ee == null ? "" : ee.UserName,
                Memo = a.Memo
            };

        #endregion

        #region 工装仓储

        public void InboundTooling(ToolingStockRecordDto entity)
        {
            try
            {
                using var ts = _DbContext.Database.BeginTransaction();
                _DbContext.ToolingCurrentStock.RemoveRange(_DbContext.ToolingCurrentStock.Where(m => m.ToolingId == entity.ToolingId));
                _DbContext.SaveChanges();
                ApplyToolingStockMovement(entity, ToolingStockBizType.Inbound);
                ts.Commit();
            }
            catch (Exception)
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
            catch (Exception)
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
                throw new BusinessException("工具不存在");

            if (!tooling.ToolingType.HasStorage)
                throw new BusinessException("该工具类型无需仓储管理");

            if (entity.StorageZoneId <= 0 || entity.StorageUnitId <= 0 || entity.StorageCellId <= 0)
                throw new BusinessException("库位信息不完整，请指定库区、存储单元和货位");

            if (!_DbContext.StorageZone.Any(x => x.StorageZoneId == entity.StorageZoneId))
                throw new BusinessException("库区不存在");

            var storageUnit = _DbContext.StorageUnit.FirstOrDefault(x => x.StorageUnitId == entity.StorageUnitId);
            if (storageUnit == null)
                throw new BusinessException("存储单元不存在");

            if (storageUnit.StorageZoneId != entity.StorageZoneId)
                throw new BusinessException("存储单元不属于指定库区");

            var storageCell = _DbContext.StorageCell.FirstOrDefault(x => x.StorageCellId == entity.StorageCellId);
            if (storageCell == null)
                throw new BusinessException("货位不存在");

            if (storageCell.StorageUnitId != entity.StorageUnitId)
                throw new BusinessException("货位不属于指定存储单元");

            //if (!_DbContext.ToolingStorageZone.Any(x =>
            //        x.ToolingTypeId == tooling.ToolingTypeId && x.StorageZoneId == entity.StorageZoneId))
            //    throw new BusinessException("该库区不允许存放此类型工装");

            var operatedAt = entity.OperatedAt == default ? DateTime.Now : entity.OperatedAt;

            if (bizType == ToolingStockBizType.Outbound)
            {
                var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == entity.ToolingId && a.StorageZoneId == entity.StorageZoneId
                && a.StorageUnitId == entity.StorageUnitId
                && a.StorageCellId == entity.StorageCellId);
                if (currentStock == null || currentStock.Qty <= 0)
                    throw new BusinessException("工具不在当前货位上，无法出库");
            }

            var model = new ToolingStockRecord
            {
                ToolingStockBizType = (int)bizType,
                ToolingId = entity.ToolingId,
                StorageZoneId = entity.StorageZoneId,
                StorageCellId = entity.StorageCellId,
                StorageUnitId = entity.StorageUnitId,
                OperatedBy = entity.OperatedBy,
                OperatedAt = operatedAt,
                Memo = entity.Memo ?? ""
            };
            _DbContext.ToolingStockRecord.Add(model);
            _DbContext.SaveChanges();

            if (bizType == ToolingStockBizType.Inbound)
            {
                if (_DbContext.ToolingCurrentStock.Any(a => a.ToolingId == entity.ToolingId && a.Qty > 0 && a.StorageCellId != entity.StorageCellId))
                {
                    throw new BusinessException("入库失败，该工具尚未出库");
                    //_DbContext.ToolingCurrentStock.RemoveRange(_DbContext.ToolingCurrentStock.Where(a => a.ToolingId == entity.ToolingId && a.StorageCellId != entity.StorageCellId));
                    //_DbContext.SaveChanges();
                }
                var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == entity.ToolingId
                && a.StorageZoneId == entity.StorageZoneId
                && a.StorageUnitId == entity.StorageUnitId
                && a.StorageCellId == entity.StorageCellId);
                if (currentStock == null)
                {
                    _DbContext.ToolingCurrentStock.Add(new ToolingCurrentStock
                    {
                        ToolingId = entity.ToolingId,
                        StorageZoneId = entity.StorageZoneId,
                        StorageCellId = entity.StorageCellId,
                        StorageUnitId = entity.StorageUnitId,
                        Qty = 1,
                    });
                }
                else
                {
                    currentStock.Qty = 1;
                }
                _DbContext.SaveChanges();
            }
            else
            {
                var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == entity.ToolingId
                && a.StorageZoneId == entity.StorageZoneId
                && a.StorageUnitId == entity.StorageUnitId
                && a.StorageCellId == entity.StorageCellId);
                if (currentStock != null)
                {
                    currentStock.Qty = 0;
                    _DbContext.SaveChanges();
                }
            }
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
                            join f in _DbContext.StorageZone.Include(m => m.Area).AsNoTracking() on a.StorageZoneId equals f.StorageZoneId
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
                                Memo = a.Memo,
                                AreaId = f.Area.AreaId,
                                AreaCode = f.Area.AreaCode,
                                AreaName = f.Area.AreaName
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未找到记录.");

                return model;
            }
            catch (Exception)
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
                            join f in _DbContext.StorageZone.Include(m => m.Area).AsNoTracking() on a.StorageZoneId equals f.StorageZoneId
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
                                Memo = a.Memo,
                                AreaId = f.Area.AreaId,
                                AreaCode = f.Area.AreaCode,
                                AreaName = f.Area.AreaName
                            };

                if (_httpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _httpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        query = query.Where(m => areaIds.Contains(m.AreaId));
                    }
                }

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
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
                            join e in _DbContext.StorageZone.Include(m => m.Area).AsNoTracking() on a.StorageZoneId equals e.StorageZoneId
                            select new ToolingCurrentStockDto
                            {
                                ToolingCurrentStockId = a.ToolingCurrentStockId,
                                ToolingId = a.ToolingId,
                                ToolingCode = b.ToolingCode,
                                ToolingName = b.ToolingName,
                                StorageZoneId = a.StorageZoneId,
                                StorageZoneCode = e.StorageZoneCode,
                                StorageZoneName = e.StorageZoneName,
                                StorageUnitId = a.StorageUnitId,
                                StorageUnitName = d.StorageUnitName,
                                StorageCellId = a.StorageCellId,
                                StorageCellName = c.StorageCellName,
                                Qty = a.Qty,
                                AreaId = e.Area.AreaId,
                                AreaCode = e.Area.AreaCode,
                                AreaName = e.Area.AreaName
                            };

                if (_httpContext.HttpContext.Request.Headers.Keys.Contains("Area"))
                {
                    var value = _httpContext.HttpContext.Request.Headers["Area"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        List<int> areaIds = Array.ConvertAll(value.Split(','), s => Convert.ToInt32(s)).ToList();
                        query = query.Where(m => areaIds.Contains(m.AreaId));
                    }
                }

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}
