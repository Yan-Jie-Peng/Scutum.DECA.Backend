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
                    HasLifetime = entity.HasLifetime,
                    NeedSetup = entity.NeedSetup,
                    NeedMaint = entity.NeedMaint,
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
                    throw new BusinessException("Service.ToolingType_RecordNotExist");

                if (_DbContext.ToolingType.Any(m => m.ToolingTypeCode == entity.ToolingTypeCode && m.ToolingTypeId != entity.ToolingTypeId))
                    throw new BusinessException("工装类型编号已存在");

                model.ToolingTypeCode = entity.ToolingTypeCode;
                model.ToolingTypeName = entity.ToolingTypeName;
                model.HasStorage = entity.HasStorage;
                model.HasLifetime = entity.HasLifetime;
                model.NeedSetup = entity.NeedSetup;
                model.NeedMaint = entity.NeedMaint;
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
                    throw new BusinessException("Service.ToolingType_RecordNotExist");

                // 检查是否有关联的工装
                if (_DbContext.Tooling.Any(m => m.ToolingTypeId == id))
                    throw new BusinessException("该工装类型下存在工装，无法删除");

                // 删除关联的存储区域
                _DbContext.ToolingStorageZone.RemoveRange(_DbContext.ToolingStorageZone.Where(a => a.ToolingTypeId == id));
                _DbContext.SaveChanges();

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
                                HasLifetime = a.HasLifetime,
                                NeedSetup = a.NeedSetup,
                                NeedMaint = a.NeedMaint,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.ToolingType_RecordNotExist");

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
                                HasLifetime = a.HasLifetime,
                                NeedSetup = a.NeedSetup,
                                NeedMaint = a.NeedMaint,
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

                        var model = new Tooling()
                        {
                            ToolingId = 0,
                            ToolingTypeId = toolingType.ToolingTypeId,
                            ToolingCode = entity.ToolingCode,
                            ToolingName = entity.ToolingName,
                            Manufacturer = entity.Manufacturer ?? "",
                            MfdDate = entity.MfdDate,
                            Memo = entity.Memo ?? "",
                        };

                        if (entity.Depth > 0 || entity.Width > 0 || entity.Height > 0)
                        {
                            model.ToolingSize.Add(new ToolingSize()
                            {
                                ToolingSizeId = 0,
                                ToolingId = model.ToolingId,
                                Depth = entity.Depth,
                                Width = entity.Width,
                                Height = entity.Height
                            });
                        }

                        if (entity.StandardWorkTimes > 0 || entity.CurrentWorkTimes > 0)
                        {
                            model.ToolingLifetime.Add(new ToolingLifetime()
                            {
                                ToolingLifetimeId = 0,
                                ToolingId = model.ToolingId,
                                StandardWorkTimes = entity.CurrentWorkTimes,
                                CurrentWorkTimes = entity.CurrentWorkTimes
                            });
                        }

                        if (entity.CavityQty > 0 || entity.UsefulCavityQty > 0)
                        {
                            model.InjectionMold.Add(new InjectionMold()
                            {
                                InjectionMoldId = 0,
                                ToolingId = model.ToolingId,
                                CavityQty = entity.CavityQty,
                                UsefulCavityQty = entity.UsefulCavityQty
                            });
                        }

                        _DbContext.Tooling.Add(model);
                        _DbContext.SaveChanges();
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
                    if (_DbContext.Tooling.Any(m => m.ToolingCode == entity.ToolingCode))
                        throw new BusinessException("工装编号已存在");

                    if (!_DbContext.ToolingType.Any(m => m.ToolingTypeId == entity.ToolingTypeId))
                        throw new BusinessException("工装类型不存在");

                    var model = new Tooling()
                    {
                        ToolingId = 0,
                        ToolingTypeId = entity.ToolingTypeId,
                        ToolingCode = entity.ToolingCode,
                        ToolingName = entity.ToolingName,
                        Manufacturer = entity.Manufacturer ?? "",
                        MfdDate = entity.MfdDate,
                        Memo = entity.Memo ?? "",
                    };

                    if (entity.Depth > 0 || entity.Width > 0 || entity.Height > 0)
                    {
                        model.ToolingSize.Add(new ToolingSize()
                        {
                            ToolingSizeId = 0,
                            ToolingId = model.ToolingId,
                            Depth = entity.Depth,
                            Width = entity.Width,
                            Height = entity.Height
                        });
                    }

                    if (entity.StandardWorkTimes > 0 || entity.CurrentWorkTimes > 0)
                    {
                        model.ToolingLifetime.Add(new ToolingLifetime()
                        {
                            ToolingLifetimeId = 0,
                            ToolingId = model.ToolingId,
                            StandardWorkTimes = entity.CurrentWorkTimes,
                            CurrentWorkTimes = entity.CurrentWorkTimes
                        });
                    }

                    if (entity.CavityQty > 0 || entity.UsefulCavityQty > 0)
                    {
                        model.InjectionMold.Add(new InjectionMold()
                        {
                            InjectionMoldId = 0,
                            ToolingId = model.ToolingId,
                            CavityQty = entity.CavityQty,
                            UsefulCavityQty = entity.UsefulCavityQty
                        });
                    }

                    _DbContext.Tooling.Add(model);
                    _DbContext.SaveChanges();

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
                        .Include(a => a.ToolingSize)
                        .Include(a => a.ToolingLifetime)
                        .Include(a => a.InjectionMold)
                        .FirstOrDefault(a => a.ToolingId == entity.ToolingId);
                    if (model == null)
                        throw new BusinessException("Service.Tooling_RecordNotExist");

                    if (_DbContext.Tooling.Any(m => m.ToolingCode == entity.ToolingCode && m.ToolingId != entity.ToolingId))
                        throw new BusinessException("工装编号已存在");

                    if (!_DbContext.ToolingType.Any(m => m.ToolingTypeId == entity.ToolingTypeId))
                        throw new BusinessException("工装类型不存在");

                    model.ToolingTypeId = entity.ToolingTypeId;
                    model.ToolingCode = entity.ToolingCode;
                    model.ToolingName = entity.ToolingName;
                    model.Manufacturer = entity.Manufacturer;
                    model.MfdDate = entity.MfdDate;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    if (entity.Depth > 0 || entity.Width > 0 || entity.Height > 0)
                    {
                        if (model.ToolingSize != null && model.ToolingSize.Count > 0)
                        {
                            var toolinSizae = model.ToolingSize.FirstOrDefault();
                            toolinSizae.Depth = entity.Depth;
                            toolinSizae.Width = entity.Width;
                            toolinSizae.Height = entity.Height;

                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            model.ToolingSize.Add(new ToolingSize()
                            {
                                ToolingSizeId = 0,
                                ToolingId = model.ToolingId,
                                Depth = entity.Depth,
                                Width = entity.Width,
                                Height = entity.Height
                            });
                            _DbContext.SaveChanges();
                        }
                    }

                    if (entity.StandardWorkTimes > 0 || entity.CurrentWorkTimes > 0)
                    {
                        if (model.ToolingLifetime != null && model.ToolingLifetime.Count > 0)
                        {
                            var toolingLifetime = model.ToolingLifetime.FirstOrDefault();
                            toolingLifetime.StandardWorkTimes = entity.CurrentWorkTimes;
                            toolingLifetime.CurrentWorkTimes = entity.CurrentWorkTimes;
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            model.ToolingLifetime.Add(new ToolingLifetime()
                            {
                                ToolingLifetimeId = 0,
                                ToolingId = model.ToolingId,
                                StandardWorkTimes = entity.CurrentWorkTimes,
                                CurrentWorkTimes = entity.CurrentWorkTimes
                            });
                            _DbContext.SaveChanges();
                        }
                    }

                    if (entity.CavityQty > 0 || entity.UsefulCavityQty > 0)
                    {
                        if (model.InjectionMold != null && model.InjectionMold.Count > 0)
                        {
                            var injectionMold = model.InjectionMold.FirstOrDefault();
                            injectionMold.CavityQty = entity.CavityQty;
                            injectionMold.UsefulCavityQty = entity.UsefulCavityQty;
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            model.InjectionMold.Add(new InjectionMold()
                            {
                                InjectionMoldId = 0,
                                ToolingId = model.ToolingId,
                                CavityQty = entity.CavityQty,
                                UsefulCavityQty = entity.UsefulCavityQty
                            });
                            _DbContext.SaveChanges();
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

        public void DeleteToolingByID(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Tooling.Find(id);
                    if (model == null)
                        throw new BusinessException("Service.Tooling_RecordNotExist");

                    // 删除相关的库存记录
                    _DbContext.ToolingStockRecord.RemoveRange(_DbContext.ToolingStockRecord.Where(a => a.ToolingId == id));
                    _DbContext.SaveChanges();

                    // 删除相关的当前库存
                    _DbContext.ToolingCurrentStock.RemoveRange(_DbContext.ToolingCurrentStock.Where(a => a.ToolingId == id));
                    _DbContext.SaveChanges();

                    // 删除相关的装卸记录
                    _DbContext.ToolingSetupRecord.RemoveRange(_DbContext.ToolingSetupRecord.Where(a => a.ToolingId == id));
                    _DbContext.SaveChanges();

                    // 删除相关的模具记录
                    _DbContext.InjectionMold.RemoveRange(_DbContext.InjectionMold.Where(a => a.ToolingId == id));
                    _DbContext.SaveChanges();

                    // 删除相关的寿命记录
                    _DbContext.ToolingLifetime.RemoveRange(_DbContext.ToolingLifetime.Where(a => a.ToolingId == id));
                    _DbContext.SaveChanges();

                    // 删除相关的尺寸记录
                    _DbContext.ToolingSize.RemoveRange(_DbContext.ToolingSize.Where(a => a.ToolingId == id));
                    _DbContext.SaveChanges();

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
                var query = from a in _DbContext.Tooling.AsNoTracking()
                            join b in _DbContext.ToolingType.AsNoTracking() on a.ToolingTypeId equals b.ToolingTypeId
                            join c in _DbContext.ToolingSize.AsNoTracking() on a.ToolingId equals c.ToolingId into cTemp
                            from cs in cTemp.DefaultIfEmpty()
                            join d in _DbContext.ToolingLifetime.AsNoTracking() on a.ToolingId equals d.ToolingId into dTemp
                            from ds in dTemp.DefaultIfEmpty()
                            join e in _DbContext.InjectionMold.AsNoTracking() on a.ToolingId equals e.ToolingId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            where a.ToolingId == id
                            select new ToolingDto
                            {
                                ToolingId = a.ToolingId,
                                ToolingTypeId = a.ToolingTypeId,
                                ToolingTypeName = a.ToolingType.ToolingTypeName,
                                ToolingCode = a.ToolingCode,
                                ToolingName = a.ToolingName,
                                Manufacturer = a.Manufacturer,
                                MfdDate = a.MfdDate ?? default,
                                Memo = a.Memo,
                                Depth = cs == null ? 0 : cs.Depth,
                                Width = cs == null ? 0 : cs.Width,
                                Height = cs == null ? 0 : cs.Height,
                                StandardWorkTimes = ds == null ? 0 : ds.StandardWorkTimes,
                                CurrentWorkTimes = ds == null ? 0 : ds.CurrentWorkTimes,
                                CavityQty = es == null ? 0 : es.CavityQty,
                                UsefulCavityQty = es == null ? 0 : es.UsefulCavityQty
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.Tooling_RecordNotExist");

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
                var query = from a in _DbContext.Tooling.AsNoTracking()
                            join b in _DbContext.ToolingType.AsNoTracking() on a.ToolingTypeId equals b.ToolingTypeId
                            join c in _DbContext.ToolingSize.AsNoTracking() on a.ToolingId equals c.ToolingId into cTemp
                            from cs in cTemp.DefaultIfEmpty()
                            join d in _DbContext.ToolingLifetime.AsNoTracking() on a.ToolingId equals d.ToolingId into dTemp
                            from ds in dTemp.DefaultIfEmpty()
                            join e in _DbContext.InjectionMold.AsNoTracking() on a.ToolingId equals e.ToolingId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            where a.ToolingCode == code
                            select new ToolingDto
                            {
                                ToolingId = a.ToolingId,
                                ToolingTypeId = a.ToolingTypeId,
                                ToolingTypeName = a.ToolingType.ToolingTypeName,
                                ToolingCode = a.ToolingCode,
                                ToolingName = a.ToolingName,
                                Manufacturer = a.Manufacturer,
                                MfdDate = a.MfdDate ?? default,
                                Memo = a.Memo,
                                Depth = cs == null ? 0 : cs.Depth,
                                Width = cs == null ? 0 : cs.Width,
                                Height = cs == null ? 0 : cs.Height,
                                StandardWorkTimes = ds == null ? 0 : ds.StandardWorkTimes,
                                CurrentWorkTimes = ds == null ? 0 : ds.CurrentWorkTimes,
                                CavityQty = es == null ? 0 : es.CavityQty,
                                UsefulCavityQty = es == null ? 0 : es.UsefulCavityQty
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.Tooling_RecordNotExist");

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
                var query = from a in _DbContext.Tooling.AsNoTracking()
                            join b in _DbContext.ToolingType.AsNoTracking() on a.ToolingTypeId equals b.ToolingTypeId
                            join c in _DbContext.ToolingSize.AsNoTracking() on a.ToolingId equals c.ToolingId into cTemp
                            from cs in cTemp.DefaultIfEmpty()
                            join d in _DbContext.ToolingLifetime.AsNoTracking() on a.ToolingId equals d.ToolingId into dTemp
                            from ds in dTemp.DefaultIfEmpty()
                            join e in _DbContext.InjectionMold.AsNoTracking() on a.ToolingId equals e.ToolingId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            select new ToolingDto
                            {
                                ToolingId = a.ToolingId,
                                ToolingTypeId = a.ToolingTypeId,
                                ToolingTypeName = a.ToolingType.ToolingTypeName,
                                ToolingCode = a.ToolingCode,
                                ToolingName = a.ToolingName,
                                Manufacturer = a.Manufacturer,
                                MfdDate = a.MfdDate ?? default,
                                Memo = a.Memo,
                                Depth = cs == null ? 0 : cs.Depth,
                                Width = cs == null ? 0 : cs.Width,
                                Height = cs == null ? 0 : cs.Height,
                                StandardWorkTimes = ds == null ? 0 : ds.StandardWorkTimes,
                                CurrentWorkTimes = ds == null ? 0 : ds.CurrentWorkTimes,
                                CavityQty = es == null ? 0 : es.CavityQty,
                                UsefulCavityQty = es == null ? 0 : es.UsefulCavityQty
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region ToolingStorageZone

        public void CreateToolingStorageZone(ToolingStorageZoneDto entity)
        {
            try
            {
                if (!_DbContext.ToolingType.Any(m => m.ToolingTypeId == entity.ToolingTypeId))
                    throw new BusinessException("工装类型不存在");

                if (!_DbContext.StorageZone.Any(m => m.StorageZoneId == entity.StorageZoneId))
                    throw new BusinessException("存储区域不存在");

                if (_DbContext.ToolingStorageZone.Any(m => m.ToolingTypeId == entity.ToolingTypeId && m.StorageZoneId == entity.StorageZoneId))
                    throw new BusinessException("该工装类型与存储区域的关联已存在");

                var model = new ToolingStorageZone()
                {
                    ToolingStorageZoneId = 0,
                    ToolingTypeId = entity.ToolingTypeId,
                    StorageZoneId = entity.StorageZoneId,
                };
                _DbContext.ToolingStorageZone.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateToolingStorageZone(ToolingStorageZoneDto entity)
        {
            try
            {
                var model = _DbContext.ToolingStorageZone.FirstOrDefault(a => a.ToolingStorageZoneId == entity.ToolingStorageZoneId);
                if (model == null)
                    throw new BusinessException("Service.ToolingStorageZone_RecordNotExist");

                if (!_DbContext.ToolingType.Any(m => m.ToolingTypeId == entity.ToolingTypeId))
                    throw new BusinessException("工装类型不存在");

                if (!_DbContext.StorageZone.Any(m => m.StorageZoneId == entity.StorageZoneId))
                    throw new BusinessException("存储区域不存在");

                if (_DbContext.ToolingStorageZone.Any(m => m.ToolingTypeId == entity.ToolingTypeId && m.StorageZoneId == entity.StorageZoneId && m.ToolingStorageZoneId != entity.ToolingStorageZoneId))
                    throw new BusinessException("该工装类型与存储区域的关联已存在");

                model.ToolingTypeId = entity.ToolingTypeId;
                model.StorageZoneId = entity.StorageZoneId;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteToolingStorageZoneByID(int id)
        {
            try
            {
                var model = _DbContext.ToolingStorageZone.Find(id);
                if (model == null)
                    throw new BusinessException("Service.ToolingStorageZone_RecordNotExist");

                _DbContext.ToolingStorageZone.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ToolingStorageZoneDto GetToolingStorageZoneByID(int id)
        {
            try
            {
                var query = from a in _DbContext.ToolingStorageZone.AsNoTracking()
                            join b in _DbContext.ToolingType.AsNoTracking() on a.ToolingTypeId equals b.ToolingTypeId
                            join c in _DbContext.StorageZone.AsNoTracking() on a.StorageZoneId equals c.StorageZoneId
                            where a.ToolingStorageZoneId == id
                            select new ToolingStorageZoneDto
                            {
                                ToolingStorageZoneId = a.ToolingStorageZoneId,
                                ToolingTypeId = a.ToolingTypeId,
                                StorageZoneId = a.StorageZoneId,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.ToolingStorageZone_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ToolingStorageZoneDto> GetToolingStorageZoneList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.ToolingStorageZone.AsNoTracking()
                            join b in _DbContext.ToolingType.AsNoTracking() on a.ToolingTypeId equals b.ToolingTypeId
                            join c in _DbContext.StorageZone.AsNoTracking() on a.StorageZoneId equals c.StorageZoneId
                            select new ToolingStorageZoneDto
                            {
                                ToolingStorageZoneId = a.ToolingStorageZoneId,
                                ToolingTypeId = a.ToolingTypeId,
                                StorageZoneId = a.StorageZoneId,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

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
                            OpUserId = entity.OpUserId,
                            OpDateTime = entity.OpDateTime,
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
                                    OpUserId = entity.OpUserId,
                                    OpDateTime = entity.OpDateTime,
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
                        throw new BusinessException("Service.ToolingStockRecord_RecordNotExist");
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
                        model.OpUserId = entity.OpUserId;
                        model.OpDateTime = entity.OpDateTime;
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
                                model.OpUserId = entity.OpUserId;
                                model.OpDateTime = entity.OpDateTime;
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
                    throw new BusinessException("Service.ToolingStockRecord_RecordNotExist");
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
                            join d in _DbContext.User.AsNoTracking() on a.OpUserId equals d.UserId
                            where a.ToolingStockRecordId == id
                            select new ToolingStockRecordDto
                            {
                                ToolingStockRecordId = a.ToolingStockRecordId,
                                ToolingStockBizType = a.ToolingStockBizType,
                                ToolingId = a.ToolingId,
                                StorageZoneId = a.StorageZoneId,
                                StorageCellId = a.StorageCellId,
                                StorageUnitId = a.StorageUnitId,
                                OpUserId = a.OpUserId,
                                OpDateTime = a.OpDateTime,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.ToolingStockRecord_RecordNotExist");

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
                            join d in _DbContext.User.AsNoTracking() on a.OpUserId equals d.UserId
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
                                OpUserId = a.OpUserId,
                                OpDateTime = a.OpDateTime,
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
