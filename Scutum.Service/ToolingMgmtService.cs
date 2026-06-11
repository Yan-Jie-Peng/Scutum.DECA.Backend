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

        #region ToolingType

        public void CreateToolingType(ToolingTypeDto entity)
        {
            try
            {
                if (_DbContext.ToolingType.Any(m => m.ToolingTypeCode == entity.ToolingTypeCode))
                    throw new BusinessException("工装类型编号已存在");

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

                model.ToolingTypeCode = entity.ToolingTypeCode;
                model.ToolingTypeName = entity.ToolingTypeName;
                model.HasStorage = entity.HasStorage;
                model.NeedSetup = entity.NeedSetup;
                model.Memo = entity.Memo ?? "";
                _DbContext.SaveChanges();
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
                var model = _DbContext.ToolingType.Find(id);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                // 检查是否有关联的工装
                if (_DbContext.Tooling.Any(m => m.ToolingTypeId == id))
                    throw new BusinessException("该工装类型下存在工装，无法删除");

                _DbContext.ToolingType.Remove(model);
                _DbContext.SaveChanges();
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

        public void CreateTooling(ToolingDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    CreateToolingInternal(entity);
                    ts.Commit();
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

        private void CreateToolingInternal(ToolingDto entity)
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

        #region ToolingStock

        public void CreateToolingStockRecord(ToolingStockRecordDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (!_DbContext.Tooling.Any(m => m.ToolingId == entity.ToolingId))
                    {
                        throw new BusinessException("工装不存在");
                    }

                    if (entity.StorageZoneId == 0 && entity.StorageUnitId > 0 && entity.StorageCellId > 0)
                    {
                        if (!_DbContext.StorageCell.Any(m => m.StorageCellId == entity.StorageCellId))
                        {
                            throw new BusinessException("存储单元格不存在");
                        }

                        // 创建出入库记录
                        var model = new ToolingStockRecord()
                        {
                            ToolingStockRecordId = 0,
                            ToolingStockBizType = entity.ToolingStockBizType,
                            ToolingId = entity.ToolingId,
                            StorageZoneId = entity.StorageZoneId,
                            StorageCellId = entity.StorageCellId,
                            StorageUnitId = entity.StorageUnitId,
                            OperatedBy = entity.OperatedBy,
                            OperatedAt = entity.OperatedAt,
                            Memo = entity.Memo ?? ""
                        };
                        _DbContext.ToolingStockRecord.Add(model);
                        _DbContext.SaveChanges();

                        // 根据业务类型更新当前库存
                        if (model.ToolingStockBizType == 1) // 入库
                        {
                            var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == entity.ToolingId);
                            if (currentStock == null)
                            {
                                var current = new ToolingCurrentStock()
                                {
                                    ToolingCurrentStockId = 0,
                                    ToolingId = entity.ToolingId,
                                    StorageZoneId = entity.StorageZoneId,
                                    StorageCellId = entity.StorageCellId,
                                    StorageUnitId = entity.StorageUnitId,
                                    Qty = 1,
                                };

                                _DbContext.ToolingCurrentStock.Add(current);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                currentStock.StorageZoneId = entity.StorageZoneId;
                                currentStock.StorageCellId = entity.StorageCellId;
                                currentStock.StorageUnitId = entity.StorageUnitId;
                                currentStock.Qty += 1;

                                _DbContext.SaveChanges();
                            }
                        }
                        else // 出库
                        {
                            var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == entity.ToolingId);
                            if (currentStock != null)
                            {
                                if (currentStock.Qty <= 1)
                                {
                                    _DbContext.ToolingCurrentStock.Remove(currentStock);
                                }
                                else
                                {
                                    currentStock.Qty -= 1;
                                }
                                _DbContext.SaveChanges();
                            }
                        }
                    }
                    else if (entity.StorageZoneId > 0 && entity.StorageUnitId == 0 && entity.StorageCellId == 0)
                    {
                        // 通过StorageZoneID查找第一个可用的货位
                        var unit = _DbContext.StorageUnit.FirstOrDefault(x => x.StorageZoneId == entity.StorageZoneId);
                        if (unit != null)
                        {
                            var cell = _DbContext.StorageCell.FirstOrDefault(x => x.StorageUnitId == unit.StorageUnitId);
                            if (cell != null)
                            {
                                var model = new ToolingStockRecord()
                                {
                                    ToolingStockRecordId = 0,
                                    ToolingStockBizType = entity.ToolingStockBizType,
                                    ToolingId = entity.ToolingId,
                                    StorageZoneId = entity.StorageZoneId,
                                    StorageCellId = cell.StorageCellId,
                                    StorageUnitId = unit.StorageUnitId,
                                    OperatedBy = entity.OperatedBy,
                                    OperatedAt = entity.OperatedAt,
                                    Memo = entity.Memo ?? ""
                                };
                                _DbContext.ToolingStockRecord.Add(model);
                                _DbContext.SaveChanges();

                                if (model.ToolingStockBizType == 1)
                                {
                                    var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == entity.ToolingId);
                                    if (currentStock == null)
                                    {
                                        var current = new ToolingCurrentStock()
                                        {
                                            ToolingCurrentStockId = 0,
                                            ToolingId = entity.ToolingId,
                                            StorageZoneId = entity.StorageZoneId,
                                            StorageCellId = cell.StorageCellId,
                                            StorageUnitId = unit.StorageUnitId,
                                            Qty = 1,
                                        };

                                        _DbContext.ToolingCurrentStock.Add(current);
                                        _DbContext.SaveChanges();
                                    }
                                    else
                                    {
                                        currentStock.StorageZoneId = entity.StorageZoneId;
                                        currentStock.StorageCellId = cell.StorageCellId;
                                        currentStock.StorageUnitId = unit.StorageUnitId;
                                        currentStock.Qty += 1;

                                        _DbContext.SaveChanges();
                                    }
                                }
                                else
                                {
                                    var currentStock = _DbContext.ToolingCurrentStock.FirstOrDefault(a => a.ToolingId == entity.ToolingId);
                                    if (currentStock != null)
                                    {
                                        if (currentStock.Qty <= 1)
                                        {
                                            _DbContext.ToolingCurrentStock.Remove(currentStock);
                                        }
                                        else
                                        {
                                            currentStock.Qty -= 1;
                                        }
                                        _DbContext.SaveChanges();
                                    }
                                }
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateToolingStockRecord(ToolingStockRecordDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.ToolingStockRecord.Find(entity.ToolingStockRecordId);
                    if (model == null)
                    {
                        throw new BusinessException("未找到记录.");
                    }

                    if (!_DbContext.Tooling.Any(m => m.ToolingId == entity.ToolingId))
                    {
                        throw new BusinessException("工装不存在");
                    }

                    if (entity.StorageZoneId == 0 && entity.StorageUnitId > 0 && entity.StorageCellId > 0)
                    {
                        if (!_DbContext.StorageCell.Any(m => m.StorageCellId == entity.StorageCellId))
                        {
                            throw new BusinessException("存储单元格不存在");
                        }

                        model.ToolingStockBizType = entity.ToolingStockBizType;
                        model.ToolingId = entity.ToolingId;
                        model.StorageZoneId = entity.StorageZoneId;
                        model.StorageCellId = entity.StorageCellId;
                        model.StorageUnitId = entity.StorageUnitId;
                        model.OperatedBy = entity.OperatedBy;
                        model.OperatedAt = entity.OperatedAt;
                        model.Memo = entity.Memo;
                        _DbContext.SaveChanges();
                    }
                    else if (entity.StorageZoneId > 0 && entity.StorageUnitId == 0 && entity.StorageCellId == 0)
                    {
                        var unit = _DbContext.StorageUnit.FirstOrDefault(x => x.StorageZoneId == entity.StorageZoneId);
                        if (unit != null)
                        {
                            var cell = _DbContext.StorageCell.FirstOrDefault(x => x.StorageUnitId == unit.StorageUnitId);
                            if (cell != null)
                            {
                                model.ToolingStockBizType = entity.ToolingStockBizType;
                                model.ToolingId = entity.ToolingId;
                                model.StorageZoneId = entity.StorageZoneId;
                                model.StorageCellId = cell.StorageCellId;
                                model.StorageUnitId = unit.StorageUnitId;
                                model.OperatedBy = entity.OperatedBy;
                                model.OperatedAt = entity.OperatedAt;
                                model.Memo = entity.Memo;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteToolingStockRecordByID(int id)
        {
            try
            {
                var model = _DbContext.ToolingStockRecord.Find(id);
                if (model == null)
                {
                    throw new BusinessException("未找到记录.");
                }

                _DbContext.ToolingStockRecord.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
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
                            where a.ToolingStockRecordId == id
                            select new ToolingStockRecordDto
                            {
                                ToolingStockRecordId = a.ToolingStockRecordId,
                                ToolingStockBizType = a.ToolingStockBizType,
                                ToolingId = a.ToolingId,
                                StorageZoneId = a.StorageZoneId,
                                StorageCellId = a.StorageCellId,
                                StorageUnitId = a.StorageUnitId,
                                OperatedBy = a.OperatedBy,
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
                                StorageZoneId = a.StorageZoneId,
                                StorageCellId = a.StorageCellId,
                                StorageUnitId = a.StorageUnitId,
                                OperatedBy = a.OperatedBy,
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
