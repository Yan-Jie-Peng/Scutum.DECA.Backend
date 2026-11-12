using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Models;
using Scutum.Data.Dtos;
using Scutum.IService;
using Scutum.Exceptions;
using System.Collections.Generic;

namespace Scutum.Service
{
    public class MasterDataService : IMasterDataService
    {
        private readonly ScutumContext _DbContext;

        public MasterDataService(ScutumContext context)
        {
            _DbContext = context;
        }

        #region InventoryClass

        public void CreateInventoryClass(InventoryClassDto entity)
        {
            try
            {
                // 物料编码重复性检查
                if (_DbContext.InventoryClass.Any(m => m.InventoryClassCode == entity.InventoryClassCode))
                    throw new BusinessException("物料分类编码已存在，请检查。");

                var model = new InventoryClass
                {
                    InventoryClassId = 0,
                    InventoryClassCode = entity.InventoryClassCode,
                    InventoryClassName = entity.InventoryClassName,
                    ParentId = entity.ParentId,
                    Memo = entity.Memo ?? ""
                };

                _DbContext.InventoryClass.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateInventoryClass(InventoryClassDto entity)
        {
            try
            {
                // 存在性检查
                var model = _DbContext.InventoryClass.Find(entity.InventoryClassId);
                if (model == null)
                    throw new BusinessException("物料分类不存在，请检查。");

                // 物料编码重复性检查
                if (_DbContext.InventoryClass.Any(m => m.InventoryClassCode == entity.InventoryClassCode && m.InventoryClassId != entity.InventoryClassId))
                    throw new BusinessException("物料分类编码已存在，请检查。");

                model.InventoryClassCode = entity.InventoryClassCode;
                model.InventoryClassName = entity.InventoryClassName;
                model.ParentId = entity.ParentId;
                model.Memo = entity.Memo ?? "";

                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteInventoryClassByID(int id)
        {
            try
            {
                // 存在性检查
                var model = _DbContext.InventoryClass.Find(id);
                if (model == null)
                    throw new BusinessException("物料分类不存在，请检查。");

                // 查看该分类下是否存在物料
                var inv = _DbContext.Inventory.AsNoTracking().Count(i => i.InventoryClassId == id);
                if (inv > 0)
                    throw new BusinessException("物料分类下已存在物料信息，请检查。");

                _DbContext.InventoryClass.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public InventoryClassDto GetInventoryClassByID(int id)
        {
            try
            {
                var query = from a in _DbContext.InventoryClass.AsNoTracking()
                            where a.InventoryClassId == id
                            select new InventoryClassDto
                            {
                                InventoryClassId = a.InventoryClassId,
                                InventoryClassCode = a.InventoryClassCode,
                                InventoryClassName = a.InventoryClassName,
                                ParentId = a.ParentId,
                                Memo = a.Memo
                            };

                // 存在性检查
                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("物料分类不存在，请检查。");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<InventoryClassDto> GetInventoryClassList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.InventoryClass.AsNoTracking()
                            select new InventoryClassDto
                            {
                                InventoryClassId = a.InventoryClassId,
                                InventoryClassCode = a.InventoryClassCode,
                                InventoryClassName = a.InventoryClassName,
                                ParentId = a.ParentId,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Inventory

        public QueryResult<InventoryTypeDto> GetInventoryTypeList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.InventoryType.AsNoTracking()
                            select new InventoryTypeDto
                            {
                                InventoryTypeId = a.InventoryTypeId,
                                InventoryTypeCode = a.InventoryTypeCode,
                                InventoryTypeIcon = a.InventoryTypeIcon,
                                InventoryTypeName = a.InventoryTypeName,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CreateInventoryList(List<InventoryDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var entity in entities)
                    {
                        // 根据分类编码检查物料分类存在性
                        var inventoryClass = _DbContext.InventoryClass.FirstOrDefault(a => a.InventoryClassCode == entity.InventoryClassCode);
                        if (inventoryClass == null)
                            throw new BusinessException("物料分类不存在，请检查。");

                        var inventoryType = _DbContext.InventoryType.FirstOrDefault(a => a.InventoryTypeName == entity.InventoryTypeName);
                        if (inventoryType == null)
                            throw new BusinessException("物料类型不存在，请检查。");

                        var unitGroup = _DbContext.UnitGroup.FirstOrDefault(a => a.UnitGroupCode == entity.UnitGroupCode);
                        if (unitGroup == null)
                            throw new BusinessException("单位组不存在，请检查。");

                        var unit = _DbContext.Unit.FirstOrDefault(a => a.UnitGroupId == unitGroup.UnitGroupId && a.UnitCode == entity.MainUnitCode);
                        if (unit == null)
                            throw new BusinessException("单位不存在，请检查。");

                        // 物料编码重复性检查
                        if (_DbContext.Inventory.Any(m => m.InventoryCode == entity.InventoryCode))
                            throw new BusinessException("物料编码已存在，请检查。");

                        var model = new Inventory()
                        {
                            InventoryId = 0,
                            InventoryClassId = inventoryClass.InventoryClassId,
                            InventoryTypeId = inventoryType.InventoryTypeId,
                            InventoryCode = entity.InventoryCode,
                            InventoryName = entity.InventoryName,
                            InventoryModelNo = entity.InventoryModelNo,
                            InventoryExtCode = entity.InventoryExtCode,
                            InventoryBrand = entity.InventoryBrand,
                            InventoryOrigin = entity.InventoryOrigin,
                            UnitGroupId = unitGroup.UnitGroupId,
                            MainUnitId = unit.UnitId,
                            StockUnitId = unit.UnitId,
                            StartDate = entity.StartDate,
                            EndDate = entity.EndDate,
                            HasBatch = entity.HasBatch,
                            BatchMode = entity.BatchMode,
                            HasSN = entity.HasSN,
                            HasShelfLife = entity.HasShelfLife,
                            ShelfLifeDays = entity.ShelfLifeDays,
                            IsSelf = entity.IsSelf,
                            IsPurchase = entity.IsPurchase,
                            IsOutsourcing = entity.IsOutsourcing,
                            IsSale = entity.IsSale,
                            IsParts = entity.IsParts,
                            Memo = entity.Memo ?? ""
                        };
                        _DbContext.Inventory.Add(model);
                        _DbContext.SaveChanges();
                        SaveInventoryProps(model.InventoryId, entity.InventoryProp);
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CreateInventory(InventoryDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 物料分类存在性检查
                    InventoryClass inventoryClass = _DbContext.InventoryClass.Find(entity.InventoryClassId);
                    if (inventoryClass == null)
                        throw new BusinessException("物料分类不存在，请检查。");

                    // 物料编码重复性检查
                    if (_DbContext.Inventory.Any(m => m.InventoryCode == entity.InventoryCode))
                        throw new BusinessException("物料编码已存在，请检查。");

                    var model = new Inventory()
                    {
                        InventoryId = 0,
                        InventoryClassId = entity.InventoryClassId,
                        InventoryTypeId = entity.InventoryTypeId,
                        InventoryCode = entity.InventoryCode,
                        InventoryName = entity.InventoryName,
                        InventoryModelNo = entity.InventoryModelNo,
                        InventoryExtCode = entity.InventoryExtCode,
                        InventoryBrand = entity.InventoryBrand,
                        InventoryOrigin = entity.InventoryOrigin,
                        UnitGroupId = entity.UnitGroupId,
                        MainUnitId = entity.MainUnitId,
                        StockUnitId = entity.StockUnitId,
                        StartDate = entity.StartDate,
                        EndDate = entity.EndDate,
                        HasBatch = entity.HasBatch,
                        BatchMode = entity.BatchMode,
                        HasSN = entity.HasSN,
                        HasShelfLife = entity.HasShelfLife,
                        ShelfLifeDays = entity.ShelfLifeDays,
                        IsSelf = entity.IsSelf,
                        IsPurchase = entity.IsPurchase,
                        IsOutsourcing = entity.IsOutsourcing,
                        IsSale = entity.IsSale,
                        IsParts = entity.IsParts,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.Inventory.Add(model);
                    _DbContext.SaveChanges();
                    SaveInventoryProps(model.InventoryId, entity.InventoryProp);

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateInventory(InventoryDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 存在性检查
                    var model = _DbContext.Inventory.Find(entity.InventoryId);
                    if (model == null)
                        throw new BusinessException("当前选择的物料不存在，请检查。");

                    // 物料编码重复性检查
                    if (_DbContext.Inventory.Any(m => m.InventoryCode == entity.InventoryCode && m.InventoryId != entity.InventoryId))
                        throw new BusinessException("物料编码已存在，请检查。");

                    InventoryClass inventoryClass = _DbContext.InventoryClass.Find(entity.InventoryClassId);
                    if (inventoryClass == null)
                        throw new BusinessException("物料分类不存在，请检查。");

                    model.InventoryClassId = entity.InventoryClassId;
                    model.InventoryTypeId = entity.InventoryTypeId;
                    model.InventoryCode = entity.InventoryCode;
                    model.InventoryName = entity.InventoryName;
                    model.InventoryModelNo = entity.InventoryModelNo;
                    model.InventoryExtCode = entity.InventoryExtCode;
                    model.InventoryBrand = entity.InventoryBrand;
                    model.InventoryOrigin = entity.InventoryOrigin;
                    model.UnitGroupId = entity.UnitGroupId;
                    model.MainUnitId = entity.MainUnitId;
                    model.StockUnitId = entity.StockUnitId;
                    model.StartDate = entity.StartDate;
                    model.EndDate = entity.EndDate;
                    model.HasBatch = entity.HasBatch;
                    model.BatchMode = entity.BatchMode;
                    model.HasSN = entity.HasSN;
                    model.HasShelfLife = entity.HasShelfLife;
                    model.ShelfLifeDays = entity.ShelfLifeDays;
                    model.IsSelf = entity.IsSelf;
                    model.IsPurchase = entity.IsPurchase;
                    model.IsOutsourcing = entity.IsOutsourcing;
                    model.IsSale = entity.IsSale;
                    model.IsParts = entity.IsParts;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();
                    SaveInventoryProps(model.InventoryId, entity.InventoryProp);

                    // 附件是同步修改还是单独修改？待确认后调整

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteInventoryByID(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Inventory.Find(id);
                    if (model == null)
                        throw new BusinessException("当前选择的物料不存在，请检查。");

                    _DbContext.Attachment.RemoveRange(_DbContext.Attachment.Where(a => a.SourceType == "Inventory" && a.SourceId == model.InventoryId));
                    _DbContext.InventoryProp.RemoveRange(_DbContext.InventoryProp.Where(a => a.InventoryId == model.InventoryId));
                    _DbContext.SaveChanges();

                    _DbContext.Inventory.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public InventoryDto GetInventoryByID(int id)
        {
            try
            {
                var query = from a in _DbContext.Inventory.AsNoTracking()
                            .Include(a => a.InventoryClass)
                            .Include(a => a.InventoryType)
                            .Include(a => a.UnitGroup)
                            .Include(a => a.MainUnit)
                            .Include(a => a.StockUnit)
                            where a.InventoryId == id
                            select new InventoryDto
                            {
                                InventoryId = a.InventoryId,
                                InventoryClassId = a.InventoryClassId,
                                InventoryClassCode = a.InventoryClass.InventoryClassCode,
                                InventoryClassName = a.InventoryClass.InventoryClassName,
                                InventoryTypeId = a.InventoryTypeId,
                                InventoryTypeName = a.InventoryType.InventoryTypeName,
                                InventoryCode = a.InventoryCode,
                                InventoryName = a.InventoryName,
                                InventoryModelNo = a.InventoryModelNo,
                                InventoryExtCode = a.InventoryExtCode,
                                InventoryBrand = a.InventoryBrand,
                                InventoryOrigin = a.InventoryOrigin,
                                UnitGroupId = a.UnitGroupId,
                                UnitGroupCode = a.UnitGroup.UnitGroupCode,
                                UnitGroupName = a.UnitGroup.UnitGroupName,
                                MainUnitId = a.MainUnitId,
                                MainUnitCode = a.MainUnit.UnitCode,
                                MainUnitName = a.MainUnit.UnitName,
                                StockUnitId = a.StockUnitId,
                                StockUnitCode = a.StockUnit.UnitCode,
                                StockUnitName = a.StockUnit.UnitName,
                                StartDate = a.StartDate,
                                EndDate = a.EndDate,
                                HasBatch = a.HasBatch,
                                BatchMode = a.BatchMode,
                                HasSN = a.HasSN,
                                HasShelfLife = a.HasShelfLife,
                                ShelfLifeDays = a.ShelfLifeDays,
                                IsSelf = a.IsSelf,
                                IsPurchase = a.IsPurchase,
                                IsOutsourcing = a.IsOutsourcing,
                                IsSale = a.IsSale,
                                IsParts = a.IsParts,
                                Memo = a.Memo,
                                InventoryProp = (from p in _DbContext.InventoryProp.AsNoTracking()
                                                 join prop in _DbContext.Prop.AsNoTracking() on p.PropId equals prop.PropId
                                                 where p.InventoryId == a.InventoryId
                                                 select new InventoryPropDto
                                                 {
                                                     InventoryPropId = p.InventoryPropId,
                                                     InventoryId = p.InventoryId,
                                                     PropId = p.PropId,
                                                     PropCode = prop.PropCode,
                                                     PropName = prop.PropName,
                                                     PropValue = p.PropValue
                                                 }).ToList()
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("当前选择的物料不存在，请检查。");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void SaveInventoryProps(int inventoryId, ICollection<InventoryPropDto> props)
        {
            _DbContext.InventoryProp.RemoveRange(_DbContext.InventoryProp.Where(a => a.InventoryId == inventoryId));
            _DbContext.SaveChanges();

            if (props == null || props.Count == 0)
                return;

            foreach (var item in props)
            {
                if (!_DbContext.Prop.Any(a => a.PropId == item.PropId))
                    throw new BusinessException("物料属性不存在，请检查。");

                _DbContext.InventoryProp.Add(new InventoryProp
                {
                    InventoryPropId = 0,
                    InventoryId = inventoryId,
                    PropId = item.PropId,
                    PropValue = item.PropValue ?? ""
                });
            }

            _DbContext.SaveChanges();
        }

        public QueryResult<InventoryDto> GetInventoryList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Inventory.AsNoTracking()
                            .Include(a => a.InventoryClass)
                            .Include(a => a.InventoryType)
                            .Include(a => a.UnitGroup)
                            .Include(a => a.MainUnit)
                            .Include(a => a.StockUnit)
                            select new InventoryDto
                            {
                                InventoryId = a.InventoryId,
                                InventoryClassId = a.InventoryClassId,
                                InventoryClassCode = a.InventoryClass.InventoryClassCode,
                                InventoryClassName = a.InventoryClass.InventoryClassName,
                                InventoryTypeId = a.InventoryTypeId,
                                InventoryTypeName = a.InventoryType.InventoryTypeName,
                                InventoryCode = a.InventoryCode,
                                InventoryName = a.InventoryName,
                                InventoryModelNo = a.InventoryModelNo,
                                InventoryExtCode = a.InventoryExtCode,
                                InventoryBrand = a.InventoryBrand,
                                InventoryOrigin = a.InventoryOrigin,
                                UnitGroupId = a.UnitGroupId,
                                UnitGroupCode = a.UnitGroup.UnitGroupCode,
                                UnitGroupName = a.UnitGroup.UnitGroupName,
                                MainUnitId = a.MainUnitId,
                                MainUnitCode = a.MainUnit.UnitCode,
                                MainUnitName = a.MainUnit.UnitName,
                                StockUnitId = a.StockUnitId,
                                StockUnitCode = a.StockUnit.UnitCode,
                                StockUnitName = a.StockUnit.UnitName,
                                StartDate = a.StartDate,
                                EndDate = a.EndDate,
                                HasBatch = a.HasBatch,
                                BatchMode = a.BatchMode,
                                HasSN = a.HasSN,
                                HasShelfLife = a.HasShelfLife,
                                ShelfLifeDays = a.ShelfLifeDays,
                                IsSelf = a.IsSelf,
                                IsPurchase = a.IsPurchase,
                                IsOutsourcing = a.IsOutsourcing,
                                IsSale = a.IsSale,
                                IsParts = a.IsParts,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region UnitGroup

        public void CreateUnitGroup(UnitGroupDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (_DbContext.UnitGroup.Any(m => m.UnitGroupCode == entity.UnitGroupCode))
                        throw new BusinessException($"�ظ��ĵ�λ����롾{entity.UnitGroupCode}��");

                    var model = new UnitGroup
                    {
                        UnitGroupId = 0,
                        UnitGroupCode = entity.UnitGroupCode,
                        UnitGroupName = entity.UnitGroupName,
                        IsFixedExchangeRate = entity.IsFixedExchangeRate,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.UnitGroup.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.Unit != null && entity.Unit.Count > 0)
                    {
                        //��λ�����ظ����
                        var repeat = entity.Unit.GroupBy(p => p.UnitCode).Where(g => g.Count() > 1).Select(m => m.Key).ToList();
                        if (repeat.Count > 0)
                        {
                            throw new BusinessException($"�ظ��ĵ�λ���롾{repeat[0]}��");
                        }

                        foreach (var item in entity.Unit)
                        {
                            var modelUnit = new Unit
                            {
                                UnitId = 0,
                                UnitGroupId = model.UnitGroupId,
                                UnitCode = item.UnitCode,
                                UnitName = item.UnitName,
                                IsBasicUnit = item.IsBasicUnit,
                                ExchangeRate = item.ExchangeRate,
                                Memo = item.Memo ?? ""
                            };
                            _DbContext.Unit.Add(modelUnit);
                            _DbContext.SaveChanges();
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateUnitGroup(UnitGroupDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.UnitGroup.Find(entity.UnitGroupId);
                    if (model == null)
                    {
                        throw new BusinessException("��λ�鲻����");
                    }

                    if (_DbContext.UnitGroup.Any(m => m.UnitGroupCode == entity.UnitGroupCode && entity.UnitGroupId != m.UnitGroupId))
                    {
                        throw new BusinessException($"�ظ��ĵ�λ����롾{entity.UnitGroupCode}��");
                    }


                    model.UnitGroupCode = entity.UnitGroupCode;
                    model.UnitGroupName = entity.UnitGroupName;
                    model.IsFixedExchangeRate = entity.IsFixedExchangeRate;
                    model.Memo = entity.Memo ?? "";
                    _DbContext.SaveChanges();

                    // 删除����λ���µ�λ
                    var deleteUnitList = new List<Unit>();
                    foreach (var item in model.Unit)
                    {
                        if (!entity.Unit.Any(p => p.UnitId == item.UnitId))
                        {
                            deleteUnitList.Add(item);
                        }
                    }
                    _DbContext.Unit.RemoveRange(deleteUnitList);
                    _DbContext.SaveChanges();

                    if (entity.Unit != null && entity.Unit.Count > 0)
                    {
                        //��λ�����ظ����
                        var repeat = entity.Unit.GroupBy(p => p.UnitCode).Where(g => g.Count() > 1).Select(m => m.Key).ToList();
                        if (repeat.Count > 0)
                        {
                            throw new BusinessException($"�ظ��ĵ�λ���롾{repeat[0]}��");
                        }

                        foreach (var item in entity.Unit)
                        {
                            var updateItem = _DbContext.Unit.Find(item.UnitId);

                            if (updateItem != null)
                            {
                                updateItem.UnitCode = item.UnitCode;
                                updateItem.UnitName = item.UnitName;
                                updateItem.IsBasicUnit = item.IsBasicUnit;
                                updateItem.ExchangeRate = item.ExchangeRate;
                                updateItem.Memo = item.Memo;
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                updateItem = new Unit
                                {
                                    UnitId = 0,
                                    UnitGroupId = model.UnitGroupId,
                                    UnitCode = item.UnitCode,
                                    UnitName = item.UnitName,
                                    IsBasicUnit = item.IsBasicUnit,
                                    ExchangeRate = item.ExchangeRate,
                                    Memo = item.Memo ?? ""
                                };
                                _DbContext.Unit.Add(updateItem);
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteUnitGroupByID(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.UnitGroup.Find(id);
                    if (model == null)
                    {
                        throw new BusinessException("��λ�鲻����");
                    }

                    // 删除����λ���µ�λ
                    _DbContext.Unit.RemoveRange(_DbContext.Unit.Where(p => p.UnitGroupId == model.UnitGroupId));
                    _DbContext.SaveChanges();

                    // 删除����λ��
                    _DbContext.UnitGroup.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public UnitGroupDto GetUnitGroupByID(int id)
        {
            try
            {
                var query = from a in _DbContext.UnitGroup.AsNoTracking()
                            where a.UnitGroupId == id
                            select new UnitGroupDto
                            {
                                UnitGroupId = a.UnitGroupId,
                                UnitGroupCode = a.UnitGroupCode,
                                UnitGroupName = a.UnitGroupName,
                                IsFixedExchangeRate = a.IsFixedExchangeRate,
                                Memo = a.Memo,
                                Unit = (from aa in _DbContext.Unit.AsNoTracking()
                                        where aa.UnitGroupId == a.UnitGroupId
                                        select new UnitDto
                                        {
                                            UnitId = aa.UnitId,
                                            UnitGroupId = aa.UnitGroupId,
                                            UnitCode = aa.UnitCode,
                                            UnitName = aa.UnitName,
                                            IsBasicUnit = aa.IsBasicUnit,
                                            ExchangeRate = aa.ExchangeRate,
                                            Memo = aa.Memo
                                        }).ToList()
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

        public QueryResult<UnitGroupDto> GetUnitGroupList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.UnitGroup.AsNoTracking()
                            select new UnitGroupDto
                            {
                                UnitGroupId = a.UnitGroupId,
                                UnitGroupCode = a.UnitGroupCode,
                                UnitGroupName = a.UnitGroupName,
                                IsFixedExchangeRate = a.IsFixedExchangeRate,
                                Memo = a.Memo,
                                Unit = (from aa in _DbContext.Unit.AsNoTracking()
                                        where aa.UnitGroupId == a.UnitGroupId
                                        select new UnitDto
                                        {
                                            UnitId = aa.UnitId,
                                            UnitGroupId = aa.UnitGroupId,
                                            UnitCode = aa.UnitCode,
                                            UnitName = aa.UnitName,
                                            IsBasicUnit = aa.IsBasicUnit,
                                            ExchangeRate = aa.ExchangeRate,
                                            Memo = aa.Memo
                                        }).ToList()
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Unit

        public void CreateUnitList(List<UnitDto> entities)
        {
            try
            {
                foreach (var entity in entities)
                {
                    //Retrieve UnitGroupDto By ID
                    UnitGroup mUnitGroup = _DbContext.UnitGroup.FirstOrDefault(a => a.UnitGroupCode == entity.UnitGroupCode);
                    if (mUnitGroup == null)
                        throw new BusinessException("未找到记录.");

                    //Check Code is Already Exist
                    if (_DbContext.Unit.Any(m => m.UnitGroupId == mUnitGroup.UnitGroupId && m.UnitCode == entity.UnitCode))
                        throw new BusinessException("编码已存在.");

                    //Check if any BasicUnit exist already for this UnitGroup
                    if (mUnitGroup.IsFixedExchangeRate)
                    {
                        if (entity.IsBasicUnit)
                        {
                            if (_DbContext.Unit.Any(m => m.UnitGroupId == mUnitGroup.UnitGroupId && m.IsBasicUnit == true))
                                throw new BusinessException("基本单位已存在.");
                        }
                    }
                    else
                    {
                        if (entity.IsBasicUnit)
                            throw new BusinessException("未设置固定换算率.");
                    }

                    var model = new Unit()
                    {
                        UnitId = 0,
                        UnitGroupId = mUnitGroup.UnitGroupId,
                        UnitCode = entity.UnitCode,
                        UnitName = entity.UnitName,
                        ExchangeRate = entity.ExchangeRate,
                        IsBasicUnit = entity.IsBasicUnit,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.Unit.Add(model);
                    _DbContext.SaveChanges();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CreateUnit(UnitDto entity)
        {
            try
            {
                //Retrieve UnitGroupDto By ID
                UnitGroup mUnitGroup = _DbContext.UnitGroup.Find(entity.UnitGroupId);
                if (mUnitGroup == null)
                    throw new BusinessException("未找到记录.");

                //Check Code is Already Exist
                if (_DbContext.Unit.Any(m => m.UnitCode == entity.UnitCode))
                    throw new BusinessException("编码已存在.");

                //Check if any BasicUnit exist already for this UnitGroup
                if (mUnitGroup.IsFixedExchangeRate)
                {
                    if (entity.IsBasicUnit)
                    {
                        if (_DbContext.Unit.Any(m => m.UnitGroupId == entity.UnitGroupId && m.IsBasicUnit == true))
                            throw new BusinessException("基本单位已存在.");
                    }
                }
                else
                {
                    if (entity.IsBasicUnit)
                        throw new BusinessException("未设置固定换算率.");
                }

                var model = new Unit()
                {
                    UnitId = 0,
                    UnitCode = entity.UnitCode,
                    UnitName = entity.UnitName,
                    UnitGroupId = mUnitGroup.UnitGroupId,
                    ExchangeRate = entity.ExchangeRate,
                    IsBasicUnit = entity.IsBasicUnit,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.Unit.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateUnit(UnitDto entity)
        {
            try
            {
                Unit mUnit = _DbContext.Unit.Find(entity.UnitId);
                if (mUnit == null)
                    throw new BusinessException("未找到记录.");

                if (_DbContext.Unit.Any(m => m.UnitCode == entity.UnitCode && m.UnitId != mUnit.UnitId))
                    throw new BusinessException("编码已存在.");

                UnitGroup mUnitGroup = _DbContext.UnitGroup.Find(entity.UnitGroupId);
                if (mUnitGroup == null)
                    throw new BusinessException("未找到记录.");

                //Check if Basic Unit exist already for this UnitGroup
                if (mUnitGroup.IsFixedExchangeRate)
                {
                    if (entity.IsBasicUnit)
                    {
                        if (_DbContext.Unit.Any(m => m.IsBasicUnit == entity.IsBasicUnit && m.UnitGroupId == mUnitGroup.UnitGroupId && m.UnitId != mUnit.UnitId))
                            throw new BusinessException("基本单位已存在.");
                    }
                }
                else
                {
                    if (entity.IsBasicUnit)
                        throw new BusinessException("未设置固定换算率.");
                }

                mUnit.UnitCode = entity.UnitCode;
                mUnit.UnitName = entity.UnitName;
                mUnit.IsBasicUnit = entity.IsBasicUnit;
                mUnit.ExchangeRate = entity.ExchangeRate;
                mUnit.UnitGroupId = mUnitGroup.UnitGroupId;
                mUnit.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteUnitByID(int id)
        {
            try
            {
                var mEntity = _DbContext.Unit.Find(id);

                if (mEntity == null)
                    throw new BusinessException("未找到记录.");

                _DbContext.Unit.Remove(mEntity);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public UnitDto GetUnitByID(int id)
        {
            try
            {
                var query = from a in _DbContext.Unit.AsNoTracking()
                            .Include(a => a.UnitGroup)
                            .Where(a => a.UnitId == id)
                            select new UnitDto
                            {
                                UnitId = a.UnitId,
                                UnitCode = a.UnitCode,
                                UnitName = a.UnitName,
                                ExchangeRate = a.ExchangeRate,
                                IsBasicUnit = a.IsBasicUnit,
                                UnitGroupId = a.UnitGroupId,
                                Memo = a.Memo
                            };

                return query.FirstOrDefault();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<UnitDto> GetUnitList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Unit.AsNoTracking()
                             .Include(a => a.UnitGroup)
                            select new UnitDto
                            {
                                UnitId = a.UnitId,
                                UnitCode = a.UnitCode,
                                UnitName = a.UnitName,
                                ExchangeRate = a.ExchangeRate,
                                IsBasicUnit = a.IsBasicUnit,
                                UnitGroupId = a.UnitGroupId,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Supplier

        public void CreateSupplier(SupplierDto entity)
        {
            try
            {
                if (_DbContext.Supplier.Any(m => m.SupplierCode == entity.SupplierCode && m.SupplierType == entity.SupplierType))
                    throw new BusinessException("当前供应商编码已存在，请检查。");

                if (_DbContext.Supplier.Any(m => m.SupplierShortName == entity.SupplierShortName && m.SupplierType == entity.SupplierType))
                    throw new BusinessException("当前供应商简称已存在，请检查。");

                var model = new Supplier()
                {
                    SupplierId = 0,
                    SupplierCode = entity.SupplierCode,
                    SupplierName = entity.SupplierName,
                    SupplierShortName = entity.SupplierShortName,
                    SupplierType = entity.SupplierType,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.Supplier.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateSupplier(SupplierDto entity)
        {
            try
            {
                var model = _DbContext.Supplier.Find(entity.SupplierId);
                if (model == null)
                    throw new BusinessException("当前供应商不存在，请检查。");

                if (_DbContext.Supplier.Any(m => m.SupplierCode == entity.SupplierCode && m.SupplierType == entity.SupplierType && m.SupplierId != entity.SupplierId))
                    throw new BusinessException("当前供应商编码已存在，请检查。");

                if (_DbContext.Supplier.Any(m => m.SupplierShortName == entity.SupplierShortName && m.SupplierType == entity.SupplierType && m.SupplierId != entity.SupplierId))
                    throw new BusinessException("当前供应商简称已存在，请检查。");

                model.SupplierCode = entity.SupplierCode;
                model.SupplierName = entity.SupplierName;
                model.SupplierShortName = entity.SupplierShortName;
                model.SupplierType = entity.SupplierType;
                model.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteSupplierByID(int id)
        {
            try
            {
                var model = _DbContext.Supplier.Find(id);
                if (model == null)
                    throw new BusinessException("当前供应商不存在，请检查。");

                _DbContext.Supplier.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public SupplierDto GetSupplierByID(int id)
        {
            try
            {
                var query = from a in _DbContext.Supplier.AsNoTracking()
                            where a.SupplierId == id
                            select new SupplierDto
                            {
                                SupplierId = a.SupplierId,
                                SupplierCode = a.SupplierCode,
                                SupplierName = a.SupplierName,
                                SupplierShortName = a.SupplierShortName,
                                SupplierType = a.SupplierType,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("当前供应商不存在，请检查。");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<SupplierDto> GetSupplierList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Supplier.AsNoTracking()
                            select new SupplierDto
                            {
                                SupplierId = a.SupplierId,
                                SupplierCode = a.SupplierCode,
                                SupplierName = a.SupplierName,
                                SupplierShortName = a.SupplierShortName,
                                SupplierType = a.SupplierType,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region WorkShift

        public void CreateWorkShift(WorkShiftDto entity)
        {
            try
            {
                // 班次编码重复性检查
                if (_DbContext.WorkShift.Any(m => m.WorkShiftCode == entity.WorkShiftCode))
                    throw new BusinessException("班次编码已存在，请检查。");

                var model = new WorkShift()
                {
                    WorkShiftId = 0,
                    WorkShiftCode = entity.WorkShiftCode,
                    WorkShiftName = entity.WorkShiftName,
                    StartTime = entity.StartTime,
                    EndTime = entity.EndTime,
                    IsCrossDay = entity.IsCrossDay,
                    Memo = entity.Memo ?? ""
                };

                _DbContext.WorkShift.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateWorkShift(WorkShiftDto entity)
        {
            try
            {
                // 存在性检查
                var model = _DbContext.WorkShift.Find(entity.WorkShiftId);
                if (model == null)
                    throw new BusinessException("当前选择的班次信息不存在，请检查。");

                // 班次编码重复性检查
                if (_DbContext.WorkShift.Any(m => m.WorkShiftCode == entity.WorkShiftCode && m.WorkShiftId != entity.WorkShiftId))
                    throw new BusinessException("班次编码已存在，请检查。");

                // 执行编辑操作
                model.WorkShiftCode = entity.WorkShiftCode;
                model.WorkShiftName = entity.WorkShiftName;
                model.StartTime = entity.StartTime;
                model.EndTime = entity.EndTime;
                model.IsCrossDay = entity.IsCrossDay;
                model.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteWorkShiftByID(int id)
        {
            try
            {
                // 存在性检查
                var model = _DbContext.WorkShift.Find(id);
                if (model == null)
                    throw new BusinessException("选择的班次信息不存在，请检查。");

                // 执行删除操作
                _DbContext.WorkShift.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public WorkShiftDto GetWorkShiftByID(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkShift.AsNoTracking()
                            where a.WorkShiftId == id
                            select new WorkShiftDto
                            {
                                WorkShiftId = a.WorkShiftId,
                                WorkShiftCode = a.WorkShiftCode,
                                WorkShiftName = a.WorkShiftName,
                                StartTime = a.StartTime,
                                EndTime = a.EndTime,
                                IsCrossDay = a.IsCrossDay,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("选择的班次信息不存在，请检查。");

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public QueryResult<WorkShiftDto> GetWorkShiftList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkShift.AsNoTracking()
                            select new WorkShiftDto
                            {
                                WorkShiftId = a.WorkShiftId,
                                WorkShiftCode = a.WorkShiftCode,
                                WorkShiftName = a.WorkShiftName,
                                StartTime = a.StartTime,
                                EndTime = a.EndTime,
                                IsCrossDay = a.IsCrossDay,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region Customer

        public void CreateCustomer(CustomerDto entity)
        {
            if (_DbContext.Customer.Any(m => m.CustomerCode == entity.CustomerCode))
                throw new BusinessException("客户编码已存在，请检查。");

            var model = new Customer
            {
                CustomerCode = entity.CustomerCode,
                CustomerName = entity.CustomerName,
                CustomerShortName = entity.CustomerShortName,
                Memo = entity.Memo ?? ""
            };
            _DbContext.Customer.Add(model);
            _DbContext.SaveChanges();
        }

        public void UpdateCustomer(CustomerDto entity)
        {
            var model = _DbContext.Customer.Find(entity.CustomerId)
                ?? throw new BusinessException("当前客户不存在，请检查。");

            if (_DbContext.Customer.Any(m => m.CustomerCode == entity.CustomerCode && m.CustomerId != entity.CustomerId))
                throw new BusinessException("客户编码已存在，请检查。");

            model.CustomerCode = entity.CustomerCode;
            model.CustomerName = entity.CustomerName;
            model.CustomerShortName = entity.CustomerShortName;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteCustomerByID(int id)
        {
            var model = _DbContext.Customer.Find(id)
                ?? throw new BusinessException("当前客户不存在，请检查。");

            _DbContext.Customer.Remove(model);
            _DbContext.SaveChanges();
        }

        public CustomerDto GetCustomerByID(int id)
        {
            var model = QueryCustomer().Where(a => a.CustomerId == id).FirstOrDefault()
                ?? throw new BusinessException("当前客户不存在，请检查。");

            return model;
        }

        public QueryResult<CustomerDto> GetCustomerList(QueryCondition queryCondition)
        {
            return QueryCustomer().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<CustomerDto> QueryCustomer()
        {
            return from a in _DbContext.Customer.AsNoTracking()
                   select new CustomerDto
                   {
                       CustomerId = a.CustomerId,
                       CustomerCode = a.CustomerCode,
                       CustomerName = a.CustomerName,
                       CustomerShortName = a.CustomerShortName,
                       Memo = a.Memo,
                   };
        }

        #endregion

        #region WorkGroup

        public void CreateWorkGroup(WorkGroupDto entity)
        {
            if (_DbContext.WorkGroup.Any(m => m.WorkGroupCode == entity.WorkGroupCode))
                throw new BusinessException("班组编码已存在，请检查。");

            var model = new WorkGroup
            {
                WorkGroupCode = entity.WorkGroupCode,
                WorkGroupName = entity.WorkGroupName,
                Memo = entity.Memo ?? ""
            };
            _DbContext.WorkGroup.Add(model);
            _DbContext.SaveChanges();
        }

        public void UpdateWorkGroup(WorkGroupDto entity)
        {
            var model = _DbContext.WorkGroup.Find(entity.WorkGroupId)
                ?? throw new BusinessException("当前班组不存在，请检查。");

            if (_DbContext.WorkGroup.Any(m => m.WorkGroupCode == entity.WorkGroupCode && m.WorkGroupId != entity.WorkGroupId))
                throw new BusinessException("班组编码已存在，请检查。");

            model.WorkGroupCode = entity.WorkGroupCode;
            model.WorkGroupName = entity.WorkGroupName;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteWorkGroupByID(int id)
        {
            var model = _DbContext.WorkGroup.Find(id)
                ?? throw new BusinessException("当前班组不存在，请检查。");

            if (_DbContext.LineShiftSchedule.Any(m => m.WorkGroupId == id))
                throw new BusinessException("当前班组已被产线排班引用，无法删除。");

            _DbContext.WorkGroup.Remove(model);
            _DbContext.SaveChanges();
        }

        public WorkGroupDto GetWorkGroupByID(int id)
        {
            return QueryWorkGroup().Where(a => a.WorkGroupId == id).FirstOrDefault()
                ?? throw new BusinessException("当前班组不存在，请检查。");
        }

        public QueryResult<WorkGroupDto> GetWorkGroupList(QueryCondition queryCondition)
        {
            return QueryWorkGroup().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<WorkGroupDto> QueryWorkGroup()
        {
            return from a in _DbContext.WorkGroup.AsNoTracking()
                   select new WorkGroupDto
                   {
                       WorkGroupId = a.WorkGroupId,
                       WorkGroupCode = a.WorkGroupCode,
                       WorkGroupName = a.WorkGroupName,
                       Memo = a.Memo,
                   };
        }

        #endregion

        #region Employee

        public List<EnumEntry<EmpStatus, int>> GetEmpStatusList()
        {
            return EnumHelper.ConvertEnumToEntryList<EmpStatus, int>();
        }

        public List<EnumEntry<EmpContractType, int>> GetEmpContractTypeList()
        {
            return EnumHelper.ConvertEnumToEntryList<EmpContractType, int>();
        }

        public List<EnumEntry<WorkOrderType, int>> GetWorkOrderTypeList()
        {
            return EnumHelper.ConvertEnumToEntryList<WorkOrderType, int>();
        }

        public void CreateEmployee(EmployeeDto entity)
        {
            if (_DbContext.Employee.Any(m => m.EmplCode == entity.EmplCode))
                throw new BusinessException("人员工号已存在，请检查。");

            if (entity.EmpUserId.HasValue)
            {
                if (!_DbContext.User.Any(u => u.UserId == entity.EmpUserId.Value))
                    throw new BusinessException("关联的系统用户不存在，请检查。");

                if (_DbContext.Employee.Any(e => e.EmpUserId == entity.EmpUserId.Value))
                    throw new BusinessException("该系统用户已关联其他人员，请检查。");
            }

            var model = new Employee
            {
                EmplCode = entity.EmplCode,
                EmplName = entity.EmplName,
                EmpStatus = entity.EmpStatus == 0 ? (int)EmpStatus.Active : entity.EmpStatus,
                EmpContractType = entity.EmpContractType,
                EmpUserId = entity.EmpUserId,
                TerminatedAt = entity.EmpStatus == (int)EmpStatus.Terminated ? entity.TerminatedAt ?? DateTime.Now : null,
                Memo = entity.Memo ?? ""
            };
            _DbContext.Employee.Add(model);
            _DbContext.SaveChanges();
        }

        public void UpdateEmployee(EmployeeDto entity)
        {
            var model = _DbContext.Employee.Find(entity.EmplId)
                ?? throw new BusinessException("当前人员不存在，请检查。");

            if (_DbContext.Employee.Any(m => m.EmplCode == entity.EmplCode && m.EmplId != entity.EmplId))
                throw new BusinessException("人员工号已存在，请检查。");

            if (entity.EmpUserId.HasValue)
            {
                if (!_DbContext.User.Any(u => u.UserId == entity.EmpUserId.Value))
                    throw new BusinessException("关联的系统用户不存在，请检查。");

                if (_DbContext.Employee.Any(e => e.EmpUserId == entity.EmpUserId.Value && e.EmplId != entity.EmplId))
                    throw new BusinessException("该系统用户已关联其他人员，请检查。");
            }

            model.EmplCode = entity.EmplCode;
            model.EmplName = entity.EmplName;
            model.EmpStatus = entity.EmpStatus;
            model.EmpContractType = entity.EmpContractType;
            model.EmpUserId = entity.EmpUserId;
            model.TerminatedAt = entity.EmpStatus == (int)EmpStatus.Terminated
                ? entity.TerminatedAt ?? model.TerminatedAt ?? DateTime.Now
                : null;
            model.Memo = entity.Memo ?? "";
            _DbContext.SaveChanges();
        }

        public void DeleteEmployeeByID(int id)
        {
            var model = _DbContext.Employee.Find(id)
                ?? throw new BusinessException("当前人员不存在，请检查。");

            if (model.EmpStatus == (int)EmpStatus.Terminated)
                throw new BusinessException("当前人员已离职，请勿重复操作。");

            model.EmpStatus = (int)EmpStatus.Terminated;
            model.TerminatedAt = DateTime.Now;
            _DbContext.SaveChanges();
        }

        public EmployeeDto GetEmployeeByID(int id)
        {
            return QueryEmployee().Where(a => a.EmplId == id).FirstOrDefault()
                ?? throw new BusinessException("当前人员不存在，请检查。");
        }

        public QueryResult<EmployeeDto> GetEmployeeList(QueryCondition queryCondition)
        {
            return QueryEmployee().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<EmployeeDto> QueryEmployee()
        {
            return from a in _DbContext.Employee.AsNoTracking()
                   join u in _DbContext.User.AsNoTracking() on a.EmpUserId equals u.UserId into userGroup
                   from u in userGroup.DefaultIfEmpty()
                   select new EmployeeDto
                   {
                       EmplId = a.EmplId,
                       EmplCode = a.EmplCode,
                       EmplName = a.EmplName,
                       EmpStatus = a.EmpStatus,
                       EmpContractType = a.EmpContractType,
                       EmpUserId = a.EmpUserId,
                       TerminatedAt = a.TerminatedAt,
                       Memo = a.Memo,
                       UserCode = u != null ? u.UserCode : "",
                       UserName = u != null ? u.UserName : "",
                   };
        }

        #endregion

        #region Department

        public int CreateDepartment(DepartmentDto entity)
        {
            if (_DbContext.Department.Any(m => m.DeptCode == entity.DeptCode))
                throw new BusinessException("部门编码已存在，请检查。");

            if (entity.ParentId > 0 && !_DbContext.Department.Any(m => m.DeptId == entity.ParentId))
                throw new BusinessException("上级部门不存在，请检查。");

            using var ts = _DbContext.Database.BeginTransaction();
            var model = new Department
            {
                DeptCode = entity.DeptCode,
                DeptName = entity.DeptName,
                ParentId = entity.ParentId,
                Memo = entity.Memo ?? "",
                ErpInnerUser = entity.ErpInnerUser ?? ""
            };
            _DbContext.Department.Add(model);
            _DbContext.SaveChanges();

            SyncDeptAreaList(model.DeptId, entity.DeptArea);
            SyncDeptEmpList(model.DeptId, entity.DeptEmp);
            _DbContext.SaveChanges();
            ts.Commit();
            return model.DeptId;
        }

        public void UpdateDepartment(DepartmentDto entity)
        {
            var model = _DbContext.Department.Find(entity.DeptId)
                ?? throw new BusinessException("当前部门不存在，请检查。");

            if (_DbContext.Department.Any(m => m.DeptCode == entity.DeptCode && m.DeptId != entity.DeptId))
                throw new BusinessException("部门编码已存在，请检查。");

            if (entity.ParentId > 0 && !_DbContext.Department.Any(m => m.DeptId == entity.ParentId))
                throw new BusinessException("上级部门不存在，请检查。");

            if (entity.ParentId == entity.DeptId)
                throw new BusinessException("上级部门不能选择自身，请检查。");

            using var ts = _DbContext.Database.BeginTransaction();
            model.DeptCode = entity.DeptCode;
            model.DeptName = entity.DeptName;
            model.ParentId = entity.ParentId;
            model.Memo = entity.Memo ?? "";
            model.ErpInnerUser = entity.ErpInnerUser ?? "";

            SyncDeptAreaList(model.DeptId, entity.DeptArea);
            SyncDeptEmpList(model.DeptId, entity.DeptEmp);
            _DbContext.SaveChanges();
            ts.Commit();
        }

        public void DeleteDepartmentByID(int id)
        {
            var model = _DbContext.Department.Find(id)
                ?? throw new BusinessException("当前部门不存在，请检查。");

            if (_DbContext.MfgOrder.Any(m => m.DeptId == id))
                throw new BusinessException("该部门下存在制造订单，不可删除");

            if (_DbContext.Department.Any(m => m.ParentId == id))
                throw new BusinessException("该部门下存在子部门，不可删除");

            _DbContext.DeptArea.RemoveRange(_DbContext.DeptArea.Where(m => m.DeptId == id));
            _DbContext.DeptEmp.RemoveRange(_DbContext.DeptEmp.Where(m => m.DeptId == id));
            _DbContext.Department.Remove(model);
            _DbContext.SaveChanges();
        }

        public DepartmentDto GetDepartmentByID(int id)
        {
            var result = QueryDepartment().Where(a => a.DeptId == id).FirstOrDefault()
                ?? throw new BusinessException("当前部门不存在，请检查。");
            result.DeptArea = (from a in _DbContext.DeptArea.AsNoTracking()
                               join area in _DbContext.Area.AsNoTracking() on a.AreaId equals area.AreaId
                               where a.DeptId == id
                               orderby a.IsDefault descending, area.AreaCode
                               select new DeptAreaDto
                               {
                                   Id = a.Id,
                                   DeptId = a.DeptId,
                                   AreaId = a.AreaId,
                                   AreaCode = area.AreaCode,
                                   AreaName = area.AreaName,
                                   IsDefault = a.IsDefault,
                               }).ToList();
            result.DeptEmp = (from a in _DbContext.DeptEmp.AsNoTracking()
                              join emp in _DbContext.Employee.AsNoTracking() on a.EmplId equals emp.EmplId
                              where a.DeptId == id
                              orderby a.IsSupervisor descending, emp.EmplCode
                              select new DeptEmpDto
                              {
                                  Id = a.Id,
                                  DeptId = a.DeptId,
                                  EmplId = a.EmplId,
                                  EmplCode = emp.EmplCode,
                                  EmplName = emp.EmplName,
                                  IsSupervisor = a.IsSupervisor,
                              }).ToList();
            return result;
        }

        public QueryResult<DepartmentDto> GetDepartmentList(QueryCondition queryCondition)
        {
            return QueryDepartment().ToQueryResultByCondition(queryCondition);
        }

        private IQueryable<DepartmentDto> QueryDepartment()
        {
            return from a in _DbContext.Department.AsNoTracking()
                   join parent in _DbContext.Department.AsNoTracking() on a.ParentId equals parent.DeptId into parentTemp
                   from parent in parentTemp.DefaultIfEmpty()
                   select new DepartmentDto
                   {
                       DeptId = a.DeptId,
                       DeptCode = a.DeptCode,
                       DeptName = a.DeptName,
                       ParentId = a.ParentId,
                       ParentName = parent != null ? parent.DeptName : "",
                       Memo = a.Memo,
                       ErpInnerUser = a.ErpInnerUser
                   };
        }

        private void SyncDeptAreaList(int deptId, IList<DeptAreaDto> entities)
        {
            entities ??= new List<DeptAreaDto>();

            if (entities.Select(m => m.AreaId).Distinct().Count() != entities.Count)
                throw new BusinessException("同一部门不能重复关联相同车间，请检查。");

            if (entities.Count(m => m.IsDefault) > 1)
                throw new BusinessException("只能设置一个默认管理车间，请检查。");

            foreach (var item in entities)
            {
                if (!_DbContext.Area.Any(m => m.AreaId == item.AreaId))
                    throw new BusinessException("关联的车间不存在，请检查。");
            }

            _DbContext.DeptArea.RemoveRange(_DbContext.DeptArea.Where(m => m.DeptId == deptId));
            foreach (var item in entities)
            {
                _DbContext.DeptArea.Add(new DeptArea
                {
                    DeptId = deptId,
                    AreaId = item.AreaId,
                    IsDefault = item.IsDefault,
                });
            }
        }

        private void SyncDeptEmpList(int deptId, IList<DeptEmpDto> entities)
        {
            entities ??= new List<DeptEmpDto>();

            if (entities.Select(m => m.EmplId).Distinct().Count() != entities.Count)
                throw new BusinessException("同一部门不能重复关联相同人员，请检查。");

            foreach (var item in entities)
            {
                var employee = _DbContext.Employee.Find(item.EmplId)
                    ?? throw new BusinessException("关联的人员不存在，请检查。");

                if (employee.EmpStatus == (int)EmpStatus.Terminated)
                    throw new BusinessException($"人员[{employee.EmplName}]已离职，无法关联到部门。");
            }

            _DbContext.DeptEmp.RemoveRange(_DbContext.DeptEmp.Where(m => m.DeptId == deptId));
            foreach (var item in entities)
            {
                _DbContext.DeptEmp.Add(new DeptEmp
                {
                    DeptId = deptId,
                    EmplId = item.EmplId,
                    IsSupervisor = item.IsSupervisor,
                });
            }
        }

        #endregion
    }
}
