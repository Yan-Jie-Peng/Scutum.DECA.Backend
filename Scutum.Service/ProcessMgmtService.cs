using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IService;
using Scutum.Exceptions;

namespace Scutum.Service
{
    public class ProcessMgmtService : IProcessMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;

        public ProcessMgmtService(ScutumContext context, IOptions<AppSettingArgs> settings)
        {
            _DbContext = context;
            _Appsetting = settings;
        }

        #region Procedure

        public List<Core.EnumEntry<Core.ProcedureModelType, int>> GetProcedureModelTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ProcedureModelType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.InOutType, int>> GetInOutTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.InOutType, int>();
            }
            catch
            {
                throw;
            }
        }

        public int CreateProcedure(ProcedureDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var workCenter = _DbContext.WorkCenter.Find(entity.WorkCenterId);
                    if (workCenter == null)
                        throw new BusinessException("生产中心不存在，请检查");

                    // 创建程式
                    var model = new Procedure()
                    {
                        ProcedureId = 0,
                        WorkCenterId = entity.WorkCenterId,
                        ProcedureName = entity.ProcedureName,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.Procedure.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.ProcedureTag != null && entity.ProcedureTag.Count > 0)
                    {
                        List<ProcedureTag> procedureTags = new List<ProcedureTag>();
                        foreach (var tag in entity.ProcedureTag)
                        {
                            if (tag.ProcedureModelType != Core.ProcedureModelType.Procedure.ToInt32())
                                throw new BusinessException("点位类型选择错误，请检查");

                            procedureTags.Add(new ProcedureTag()
                            {
                                ProcedureTagId = 0,
                                ProcedureModelType = tag.ProcedureModelType,
                                ProcedureModelId = model.ProcedureId,
                                TagId = tag.TagId,
                                ParamId = tag.ParamId,
                            });
                        }

                        _DbContext.ProcedureTag.AddRange(procedureTags);
                        _DbContext.SaveChanges();
                    }

                    ts.Commit();

                    return model.ProcedureId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateProcedure(ProcedureDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Procedure.Find(entity.ProcedureId);
                    if (model == null)
                        throw new BusinessException("Service.Procedure_RecordNotExist");

                    var workCenter = _DbContext.WorkCenter.Find(entity.WorkCenterId);
                    if (workCenter == null)
                        throw new BusinessException("Service.WorkCenter_RecordNotExist");

                    model.WorkCenterId = entity.WorkCenterId;
                    model.ProcedureName = entity.ProcedureName;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    var oldProcedureTags = _DbContext.ProcedureTag.Where(a => a.ProcedureModelType == Core.ProcedureModelType.Procedure.ToInt32() && a.ProcedureModelId == entity.ProcedureId).ToList();

                    // 已旧明细为目标取得删除明细
                    foreach (var itemOld in oldProcedureTags)
                    {
                        if (!entity.ProcedureTag.Any(m => m.ProcedureTagId == itemOld.ProcedureTagId))
                        {
                            // 删除 ProcedureTag
                            _DbContext.ProcedureTag.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.ProcedureTag != null && entity.ProcedureTag.Count > 0)
                    {
                        //已新明细为目标执行新增与更新
                        foreach (var item in entity.ProcedureTag)
                        {
                            var procedureTag = oldProcedureTags.FirstOrDefault(m => m.ProcedureTagId == item.ProcedureTagId);
                            if (procedureTag == null)
                            {
                                _DbContext.ProcedureTag.Add(new ProcedureTag()
                                {
                                    ProcedureTagId = 0,
                                    ProcedureModelType = Core.ProcedureModelType.Procedure.ToInt32(),
                                    ProcedureModelId = model.ProcedureId,
                                    TagId = item.TagId,
                                    ParamId = item.ParamId,
                                });

                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                procedureTag.TagId = item.TagId;
                                procedureTag.ParamId = item.ParamId;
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

        public void DeleteProcedureByID(int id)
        {
            try
            {
                var model = _DbContext.Procedure.Find(id);
                if (model == null)
                    throw new BusinessException("Service.Procedure_RecordNotExist");

                _DbContext.ProcedureTag.RemoveRange(_DbContext.ProcedureTag.Where(a => a.ProcedureModelType == ProcedureModelType.Procedure.ToInt32() && a.ProcedureModelId == id));
                _DbContext.SaveChanges();

                _DbContext.Procedure.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ProcedureDto GetProcedureByID(int id)
        {
            try
            {
                var query = from a in _DbContext.Procedure.AsNoTracking()
                            join b in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals b.WorkCenterId
                            where a.ProcedureId == id
                            select new ProcedureDto
                            {
                                ProcedureId = a.ProcedureId,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterCode = b.WorkCenterCode,
                                WorkCenterName = b.WorkCenterName,
                                ProcedureName = a.ProcedureName,
                                Memo = a.Memo,
                                ProcedureTag = (from aa in _DbContext.ProcedureTag.AsNoTracking()
                                                join ab in _DbContext.Tag.AsNoTracking() on aa.TagId equals ab.TagId
                                                join ac in _DbContext.Param.AsNoTracking() on aa.ParamId equals ac.ParamId
                                                where aa.ProcedureModelType == Core.ProcedureModelType.Procedure.ToInt32() && aa.ProcedureModelId == a.ProcedureId
                                                select new ProcedureTagDto
                                                {
                                                    ProcedureTagId = aa.ProcedureTagId,
                                                    ProcedureModelType = aa.ProcedureModelType,
                                                    ProcedureModelId = aa.ProcedureModelId,
                                                    TagId = aa.TagId,
                                                    TagName = ab.TagName,
                                                    ParamId = aa.ParamId,
                                                    ParamName = ac.ParamName,
                                                }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("Service.Procedure_RecordNotExist");
                }
                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ProcedureDto> GetProcedureList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Procedure.AsNoTracking()
                            join b in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals b.WorkCenterId
                            select new ProcedureDto
                            {
                                ProcedureId = a.ProcedureId,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterCode = b.WorkCenterCode,
                                WorkCenterName = b.WorkCenterName,
                                ProcedureName = a.ProcedureName,
                                Memo = a.Memo,
                                ProcedureTag = (from aa in _DbContext.ProcedureTag.AsNoTracking()
                                                join ab in _DbContext.Tag.AsNoTracking() on aa.TagId equals ab.TagId
                                                join ac in _DbContext.Param.AsNoTracking() on aa.ParamId equals ac.ParamId
                                                where aa.ProcedureModelType == Core.ProcedureModelType.Procedure.ToInt32() && aa.ProcedureModelId == a.ProcedureId
                                                select new ProcedureTagDto
                                                {
                                                    ProcedureTagId = aa.ProcedureTagId,
                                                    ProcedureModelType = aa.ProcedureModelType,
                                                    ProcedureModelId = aa.ProcedureModelId,
                                                    TagId = aa.TagId,
                                                    TagName = ab.TagName,
                                                    ParamId = aa.ParamId,
                                                    ParamName = ac.ParamName,
                                                }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region UnitProcedure

        public int CreateUnitProcedure(UnitProcedureDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var workUnit = _DbContext.WorkUnit.Find(entity.WorkUnitId);
                    if (workUnit == null)
                        throw new BusinessException("生产单元不存在，请检查");

                    var model = new UnitProcedure()
                    {
                        UnitProcedureId = 0,
                        WorkUnitId = entity.WorkUnitId,
                        UnitProcedureName = entity.UnitProcedureName,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.UnitProcedure.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.ProcedureTag != null && entity.ProcedureTag.Count > 0)
                    {
                        List<ProcedureTag> procedureTags = new List<ProcedureTag>();
                        foreach (var tag in entity.ProcedureTag)
                        {
                            if (tag.ProcedureModelType != Core.ProcedureModelType.UnitProcedure.ToInt32())
                                throw new BusinessException("点位类型选择错误，请检查");

                            procedureTags.Add(new ProcedureTag()
                            {
                                ProcedureTagId = 0,
                                ProcedureModelType = tag.ProcedureModelType,
                                ProcedureModelId = model.UnitProcedureId,
                                TagId = tag.TagId,
                                ParamId = tag.ParamId,
                            });
                        }

                        _DbContext.ProcedureTag.AddRange(procedureTags);
                        _DbContext.SaveChanges();
                    }

                    ts.Commit();

                    return model.UnitProcedureId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateUnitProcedure(UnitProcedureDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.UnitProcedure.Find(entity.UnitProcedureId);
                    if (model == null)
                        throw new BusinessException("Service.UnitProcedure_RecordNotExist");

                    var workUnit = _DbContext.WorkUnit.Find(entity.WorkUnitId);
                    if (workUnit == null)
                        throw new BusinessException("Service.WorkUnit_RecordNotExist");

                    model.WorkUnitId = entity.WorkUnitId;
                    model.UnitProcedureName = entity.UnitProcedureName;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    var oldProcedureTags = _DbContext.ProcedureTag.Where(a => a.ProcedureModelType == Core.ProcedureModelType.UnitProcedure.ToInt32() && a.ProcedureModelId == entity.UnitProcedureId).ToList();

                    // 已旧明细为目标取得删除明细
                    foreach (var itemOld in oldProcedureTags)
                    {
                        if (!entity.ProcedureTag.Any(m => m.ProcedureTagId == itemOld.ProcedureTagId))
                        {
                            // 删除 ProcedureTag
                            _DbContext.ProcedureTag.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.ProcedureTag != null && entity.ProcedureTag.Count > 0)
                    {
                        //已新明细为目标执行新增与更新
                        foreach (var item in entity.ProcedureTag)
                        {
                            var procedureTag = oldProcedureTags.FirstOrDefault(m => m.ProcedureTagId == item.ProcedureTagId);
                            if (procedureTag == null)
                            {
                                _DbContext.ProcedureTag.Add(new ProcedureTag()
                                {
                                    ProcedureTagId = 0,
                                    ProcedureModelType = Core.ProcedureModelType.UnitProcedure.ToInt32(),
                                    ProcedureModelId = model.UnitProcedureId,
                                    TagId = item.TagId,
                                    ParamId = item.ParamId,
                                });

                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                procedureTag.TagId = item.TagId;
                                procedureTag.ParamId = item.ParamId;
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

        public void DeleteUnitProcedureByID(int id)
        {
            try
            {
                var model = _DbContext.UnitProcedure.Find(id);
                if (model == null)
                {
                    throw new BusinessException("Service.UnitProcedure_RecordNotExist");
                }

                _DbContext.ProcedureTag.RemoveRange(_DbContext.ProcedureTag.Where(a => a.ProcedureModelType == ProcedureModelType.UnitProcedure.ToInt32() && a.ProcedureModelId == id));
                _DbContext.SaveChanges();

                _DbContext.UnitProcedure.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public UnitProcedureDto GetUnitProcedureByID(int id)
        {
            try
            {
                var query = from a in _DbContext.UnitProcedure.AsNoTracking()
                            join b in _DbContext.WorkUnit.AsNoTracking() on a.WorkUnitId equals b.WorkUnitId
                            where a.UnitProcedureId == id
                            select new UnitProcedureDto
                            {
                                UnitProcedureId = a.UnitProcedureId,
                                WorkUnitId = a.WorkUnitId,
                                WorkUnitCode = b.WorkUnitCode,
                                WorkUnitName = b.WorkUnitName,
                                UnitProcedureName = a.UnitProcedureName,
                                Memo = a.Memo,
                                ProcedureTag = (from aa in _DbContext.ProcedureTag.AsNoTracking()
                                                join ab in _DbContext.Tag.AsNoTracking() on aa.TagId equals ab.TagId
                                                join ac in _DbContext.Param.AsNoTracking() on aa.ParamId equals ac.ParamId
                                                where aa.ProcedureModelType == Core.ProcedureModelType.UnitProcedure.ToInt32() && aa.ProcedureModelId == a.UnitProcedureId
                                                select new ProcedureTagDto
                                                {
                                                    ProcedureTagId = aa.ProcedureTagId,
                                                    ProcedureModelType = aa.ProcedureModelType,
                                                    ProcedureModelId = aa.ProcedureModelId,
                                                    TagId = aa.TagId,
                                                    TagName = ab.TagName,
                                                    ParamId = aa.ParamId,
                                                    ParamName = ac.ParamName,
                                                }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("Service.UnitProcedure_RecordNotExist");
                }
                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<UnitProcedureDto> GetUnitProcedureList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.UnitProcedure.AsNoTracking()
                            join b in _DbContext.WorkUnit.AsNoTracking() on a.WorkUnitId equals b.WorkUnitId
                            select new UnitProcedureDto
                            {
                                UnitProcedureId = a.UnitProcedureId,
                                WorkUnitId = a.WorkUnitId,
                                WorkUnitCode = b.WorkUnitCode,
                                WorkUnitName = b.WorkUnitName,
                                UnitProcedureName = a.UnitProcedureName,
                                Memo = a.Memo,
                                ProcedureTag = (from aa in _DbContext.ProcedureTag.AsNoTracking()
                                                join ab in _DbContext.Tag.AsNoTracking() on aa.TagId equals ab.TagId
                                                join ac in _DbContext.Param.AsNoTracking() on aa.ParamId equals ac.ParamId
                                                where aa.ProcedureModelType == Core.ProcedureModelType.UnitProcedure.ToInt32() && aa.ProcedureModelId == a.UnitProcedureId
                                                select new ProcedureTagDto
                                                {
                                                    ProcedureTagId = aa.ProcedureTagId,
                                                    ProcedureModelType = aa.ProcedureModelType,
                                                    ProcedureModelId = aa.ProcedureModelId,
                                                    TagId = aa.TagId,
                                                    TagName = ab.TagName,
                                                    ParamId = aa.ParamId,
                                                    ParamName = ac.ParamName,
                                                }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region ProcedureTag

        public int CreateProcedureTag(ProcedureTagDto entity)
        {
            try
            {
                var tag = _DbContext.Tag.Find(entity.TagId);
                if (tag == null)
                {
                    throw new BusinessException("Service.Tag_RecordNotExist");
                }

                var model = new ProcedureTag()
                {
                    ProcedureTagId = 0,
                    ProcedureModelType = entity.ProcedureModelType,
                    ProcedureModelId = entity.ProcedureModelId,
                    TagId = entity.TagId,
                };
                _DbContext.ProcedureTag.Add(model);
                _DbContext.SaveChanges();

                return model.ProcedureTagId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateProcedureTag(ProcedureTagDto entity)
        {
            try
            {
                var model = _DbContext.ProcedureTag.Find(entity.ProcedureTagId);
                if (model == null)
                {
                    throw new BusinessException("Service.ProcedureTag_RecordNotExist");
                }

                var tag = _DbContext.Tag.Find(entity.TagId);
                if (tag == null)
                {
                    throw new BusinessException("Service.Tag_RecordNotExist");
                }

                model.ProcedureModelType = entity.ProcedureModelType;
                model.ProcedureModelId = entity.ProcedureModelId;
                model.TagId = entity.TagId;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteProcedureTagByID(int id)
        {
            try
            {
                var model = _DbContext.ProcedureTag.Find(id);
                if (model == null)
                {
                    throw new BusinessException("Service.ProcedureTag_RecordNotExist");
                }

                _DbContext.ProcedureTag.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public ProcedureTagDto GetProcedureTagByID(int id)
        {
            try
            {
                var query = from a in _DbContext.ProcedureTag.AsNoTracking()
                            join b in _DbContext.Tag.AsNoTracking() on a.TagId equals b.TagId
                            where a.ProcedureTagId == id
                            select new ProcedureTagDto
                            {
                                ProcedureTagId = a.ProcedureTagId,
                                ProcedureModelType = a.ProcedureModelType,
                                ProcedureModelId = a.ProcedureModelId,
                                TagId = a.TagId,
                                TagName = b.TagName,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("Service.ProcedureTag_RecordNotExist");
                }
                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<ProcedureTagDto> GetProcedureTagList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.ProcedureTag.AsNoTracking()
                            join b in _DbContext.Tag.AsNoTracking() on a.TagId equals b.TagId
                            select new ProcedureTagDto
                            {
                                ProcedureTagId = a.ProcedureTagId,
                                ProcedureModelType = a.ProcedureModelType,
                                ProcedureModelId = a.ProcedureModelId,
                                TagId = a.TagId,
                                TagName = b.TagName,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Bom

        public List<Core.EnumEntry<Core.ToleranceCtlType, int>> GetToleranceCtlTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ToleranceCtlType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.ProductType, int>> GetProductTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ProductType, int>();
            }
            catch
            {
                throw;
            }
        }

        public int CreateBom(BomDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 产品检查
                    if (!_DbContext.Inventory.Any(m => m.InventoryId == entity.ProductId))
                        throw new BusinessException("当前选择的产品不存在，请检查。");

                    // 版本重复检查
                    if (_DbContext.Bom.Any(p => p.ProductId == entity.ProductId && p.BomVersion == entity.BomVersion))
                        throw new BusinessException("当前选择的产品对应的Bom的版本已存在，请检查。");

                    // 创建Bom
                    var model = new Bom()
                    {
                        BomId = 0,
                        ProductId = entity.ProductId,
                        BomCode = entity.BomCode,
                        BomName = entity.BomName,
                        BomStatus = Core.BomStatus.Design.ToInt32(),
                        BomDesignNo = entity.BomDesignNo,
                        BomVersion = entity.BomVersion,
                        Memo = entity.Memo ?? "",
                    };

                    // Bom联副产品
                    if (entity.BomOutput != null && entity.BomOutput.Count > 0)
                    {
                        foreach (var item in entity.BomOutput)
                        {
                            // 联副产品检查
                            if (!_DbContext.Inventory.Any(m => m.InventoryId == item.ProductId))
                                throw new BusinessException("当前选择的联副产品不存在，请检查。");

                            // 创建BomOutputItem
                            model.BomOutput.Add(new BomOutput()
                            {
                                BomOutputId = 0,
                                BomId = model.BomId,
                                ProductId = item.ProductId,
                                ProductType = item.ProductType,
                                NQuantity = item.NQuantity,
                                DQuantity = item.DQuantity,
                                Memo = item.Memo ?? "",
                            });
                        }
                    }

                    // BomComponent
                    if (entity.BomComponent != null && entity.BomComponent.Count > 0)
                    {
                        foreach (var item in entity.BomComponent)
                        {
                            // 原材料检查
                            if (!_DbContext.Inventory.Any(m => m.InventoryId == item.MaterialId))
                                throw new BusinessException("当前选择的原材料不存在，请检查。");

                            // 创建BomComponent
                            model.BomComponent.Add(new BomComponent()
                            {
                                BomComponentId = 0,
                                BomId = model.BomId,
                                MaterialId = item.MaterialId,
                                NQuantity = item.NQuantity,
                                DQuantity = item.DQuantity,
                                ToleranceCtl = item.ToleranceCtl,
                                LowerLimit = item.LowerLimit,
                                UpperLimit = item.UpperLimit,
                                WastageRate = item.WastageRate,
                                Memo = item.Memo ?? "",
                            });
                        }
                    }

                    _DbContext.Bom.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();

                    return model.BomId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateBom(BomDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // Bom存在性检查(注意检查find的方法，find的方法不能关联查询出子表的信息)
                    var model = _DbContext.Bom
                        .Include(a => a.BomOutput)
                        .Include(a => a.BomComponent)
                        .FirstOrDefault(a => a.BomId == entity.BomId);
                    if (model == null)
                        throw new BusinessException("当前选择的Bom不存在，请检查。");

                    // 产品检查
                    if (!_DbContext.Inventory.Any(m => m.InventoryId == entity.ProductId))
                        throw new BusinessException("当前选择的产品不存在，请检查。");

                    // 重复版本检查
                    if (_DbContext.Bom.Any(p => p.ProductId == entity.ProductId && p.BomVersion == entity.BomVersion && p.BomId != entity.BomId))
                        throw new BusinessException("当前选择的产品对应的Bom的版本已存在，请检查。");

                    // Bom编辑
                    model.ProductId = entity.ProductId;
                    model.BomCode = entity.BomCode;
                    model.BomName = entity.BomName;
                    model.BomDesignNo = entity.BomDesignNo;
                    model.BomVersion = entity.BomVersion;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    // 已旧明细为目标取得删除明细
                    foreach (var itemOld in model.BomOutput)
                    {
                        if (!entity.BomOutput.Any(m => m.BomOutputId == itemOld.BomOutputId))
                        {
                            // 删除BomOutput
                            _DbContext.BomOutput.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.BomOutput != null && entity.BomOutput.Count > 0)
                    {
                        // 已新明细为目标执行新增与更新
                        foreach (var item in entity.BomOutput)
                        {
                            var output = model.BomOutput.FirstOrDefault(m => m.BomOutputId == item.BomOutputId);
                            if (output == null) // 不存在则新增
                            {
                                // 联副产品检查
                                if (!_DbContext.Inventory.Any(m => m.InventoryId == item.ProductId))
                                    throw new BusinessException("当前选择的联副产品不存在，请检查。");

                                model.BomOutput.Add(new BomOutput()
                                {
                                    BomOutputId = 0,
                                    BomId = model.BomId,
                                    ProductId = item.ProductId,
                                    ProductType = item.ProductType,
                                    NQuantity = item.NQuantity,
                                    DQuantity = item.DQuantity,
                                    Memo = item.Memo ?? ""
                                });

                                _DbContext.SaveChanges();
                            }
                            else // 存在则修改
                            {
                                output.BomId = model.BomId;
                                output.ProductId = item.ProductId;
                                output.ProductType = item.ProductType;
                                output.NQuantity = item.NQuantity;
                                output.DQuantity = item.DQuantity;
                                output.Memo = item.Memo;

                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    // 已旧明细为目标取得删除明细
                    foreach (var itemOld in model.BomComponent)
                    {
                        if (!entity.BomComponent.Any(m => m.BomComponentId == itemOld.BomComponentId))
                        {
                            // 删除对应的替代料（暂缓实现）
                            // 删除Bom明细
                            _DbContext.BomComponent.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.BomComponent != null && entity.BomComponent.Count > 0)
                    {
                        // 已新明细为目标执行新增与更新
                        foreach (var item in entity.BomComponent)
                        {
                            var detail = model.BomComponent.FirstOrDefault(m => m.BomComponentId == item.BomComponentId);
                            if (detail == null) // 不存在则新增
                            {
                                // 原材料检查
                                if (!_DbContext.Inventory.Any(m => m.InventoryId == item.MaterialId))
                                    throw new BusinessException("当前选择的原材料不存在，请检查。");

                                model.BomComponent.Add(new BomComponent()
                                {
                                    BomComponentId = 0,
                                    BomId = model.BomId,
                                    MaterialId = item.MaterialId,
                                    NQuantity = item.NQuantity,
                                    DQuantity = item.DQuantity,
                                    ToleranceCtl = item.ToleranceCtl,
                                    LowerLimit = item.LowerLimit,
                                    UpperLimit = item.UpperLimit,
                                    WastageRate = item.WastageRate,
                                    Memo = item.Memo
                                });

                                _DbContext.SaveChanges();
                            }
                            else // 存在则修改
                            {
                                detail.BomId = model.BomId;
                                detail.MaterialId = item.MaterialId;
                                detail.NQuantity = item.NQuantity;
                                detail.DQuantity = item.DQuantity;
                                detail.ToleranceCtl = item.ToleranceCtl;
                                detail.LowerLimit = item.LowerLimit;
                                detail.UpperLimit = item.UpperLimit;
                                detail.WastageRate = item.WastageRate;
                                detail.Memo = item.Memo;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CheckBom(int id, int userid)
        {
            try
            {
                // 存在性检查
                var model = _DbContext.Bom.Find(id);
                if (model == null)
                    throw new BusinessException("当前选择的Bom不存在，请检查。");

                // 判断当前状态是否允许审核
                if (model.BomStatus != Core.BomStatus.Design.ToInt32())
                    throw new BusinessException("当前选择的Bom不是设计状态，不可审核。");

                model.BomStatus = Core.BomStatus.Review.ToInt32();
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnCheckBom(int id, int userid)
        {
            try
            {
                // 存在性检查
                var model = _DbContext.Bom.Find(id);
                if (model == null)
                    throw new BusinessException("当前选择的Bom不存在，请检查。");

                // 判断当前状态是否允许撤审
                if (model.BomStatus != Core.BomStatus.Review.ToInt32())
                    throw new BusinessException("当前选择的Bom不是审核状态，不可撤审。");

                model.BomStatus = Core.BomStatus.Design.ToInt32();
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteBomById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 存在性检查
                    var model = _DbContext.Bom.Find(id);
                    if (model == null)
                        throw new BusinessException("当前选择的Bom不存在，请检查。");

                    // 判断当前状态是否允许删除
                    if (model.BomStatus != Core.BomStatus.Design.ToInt32())
                        throw new BusinessException("当前选择的Bom不是新建状态，不可删除。");

                    // 删除BomComponent
                    _DbContext.BomComponent.RemoveRange(_DbContext.BomComponent.Where(p => p.BomId == id));
                    _DbContext.SaveChanges();

                    // 删除联副产品BomOutput
                    _DbContext.BomOutput.RemoveRange(_DbContext.BomOutput.Where(p => p.BomId == id));
                    _DbContext.SaveChanges();

                    // 删除Bom
                    _DbContext.Bom.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public BomDto GetBomById(int id)
        {
            try
            {
                var query = from a in _DbContext.Bom.AsNoTracking()
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            join c in _DbContext.Unit.AsNoTracking() on b.MainUnitId equals c.UnitId
                            where a.BomId == id
                            select new BomDto
                            {
                                BomId = a.BomId,
                                ProductId = a.ProductId,
                                ProductCode = b.InventoryCode,
                                ProductName = b.InventoryName,
                                UnitCode = c.UnitCode,
                                UnitName = c.UnitName,
                                BomCode = a.BomCode,
                                BomName = a.BomName,
                                BomStatus = a.BomStatus,
                                BomDesignNo = a.BomDesignNo,
                                BomVersion = a.BomVersion,
                                Memo = a.Memo,
                                BomOutput = (from aa in _DbContext.BomOutput.AsNoTracking()
                                             join ab in _DbContext.Inventory.AsNoTracking() on aa.ProductId equals ab.InventoryId
                                             join ac in _DbContext.Unit.AsNoTracking() on ab.MainUnitId equals ac.UnitId
                                             where aa.BomId == a.BomId
                                             select new BomOutputDto
                                             {
                                                 BomOutputId = aa.BomOutputId,
                                                 BomId = aa.BomId,
                                                 ProductId = aa.ProductId,
                                                 ProductCode = ab.InventoryCode,
                                                 ProductName = ab.InventoryName,
                                                 UnitCode = ac.UnitCode,
                                                 UnitName = ac.UnitName,
                                                 ProductType = aa.ProductType,
                                                 NQuantity = aa.NQuantity,
                                                 DQuantity = aa.DQuantity,
                                                 Memo = aa.Memo,
                                             }).ToList(),
                                BomComponent = (from ba in _DbContext.BomComponent.AsNoTracking()
                                                join bb in _DbContext.Inventory.AsNoTracking() on ba.MaterialId equals bb.InventoryId
                                                join bc in _DbContext.Unit.AsNoTracking() on bb.MainUnitId equals bc.UnitId
                                                where ba.BomId == a.BomId
                                                select new BomComponentDto
                                                {
                                                    BomComponentId = ba.BomComponentId,
                                                    BomId = ba.BomId,
                                                    MaterialId = ba.MaterialId,
                                                    MaterialCode = bb.InventoryCode,
                                                    MaterialName = bb.InventoryName,
                                                    MaterialModelNo = bb.InventoryModelNo,
                                                    IsSelf = bb.IsSelf,
                                                    IsPurchase = bb.IsPurchase,
                                                    UnitCode = bc.UnitCode,
                                                    UnitName = bc.UnitName,
                                                    NQuantity = ba.NQuantity,
                                                    DQuantity = ba.DQuantity,
                                                    ToleranceCtl = ba.ToleranceCtl,
                                                    LowerLimit = ba.LowerLimit,
                                                    UpperLimit = ba.UpperLimit,
                                                    WastageRate = ba.WastageRate,
                                                    Memo = ba.Memo,
                                                }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("当前选择的Bom不存在，请检查。");

                return model;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public QueryResult<BomDto> GetBomList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Bom.AsNoTracking()
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            select new BomDto
                            {
                                BomId = a.BomId,
                                ProductId = a.ProductId,
                                ProductCode = b.InventoryCode,
                                ProductName = b.InventoryName,
                                BomCode = a.BomCode,
                                BomName = a.BomName,
                                BomStatus = a.BomStatus,
                                BomDesignNo = a.BomDesignNo,
                                BomVersion = a.BomVersion,
                                Memo = a.Memo,
                                BomOutput = (from aa in _DbContext.BomOutput.AsNoTracking()
                                             join ab in _DbContext.Inventory.AsNoTracking() on aa.ProductId equals ab.InventoryId
                                             join ac in _DbContext.Unit.AsNoTracking() on ab.MainUnitId equals ac.UnitId
                                             where aa.BomId == a.BomId
                                             select new BomOutputDto
                                             {
                                                 BomOutputId = aa.BomOutputId,
                                                 BomId = aa.BomId,
                                                 ProductId = aa.ProductId,
                                                 ProductCode = ab.InventoryCode,
                                                 ProductName = ab.InventoryName,
                                                 UnitCode = ac.UnitCode,
                                                 UnitName = ac.UnitName,
                                                 ProductType = aa.ProductType,
                                                 NQuantity = aa.NQuantity,
                                                 DQuantity = aa.DQuantity,
                                                 Memo = aa.Memo,
                                             }).ToList(),
                                BomComponent = (from ba in _DbContext.BomComponent.AsNoTracking()
                                                join bb in _DbContext.Inventory.AsNoTracking() on ba.MaterialId equals bb.InventoryId
                                                join bc in _DbContext.Unit.AsNoTracking() on bb.MainUnitId equals bc.UnitId
                                                where ba.BomId == a.BomId
                                                select new BomComponentDto
                                                {
                                                    BomComponentId = ba.BomComponentId,
                                                    BomId = ba.BomId,
                                                    MaterialId = ba.MaterialId,
                                                    MaterialCode = bb.InventoryCode,
                                                    MaterialName = bb.InventoryName,
                                                    UnitCode = bc.UnitCode,
                                                    UnitName = bc.UnitName,
                                                    NQuantity = ba.NQuantity,
                                                    DQuantity = ba.DQuantity,
                                                    ToleranceCtl = ba.ToleranceCtl,
                                                    LowerLimit = ba.LowerLimit,
                                                    UpperLimit = ba.UpperLimit,
                                                    WastageRate = ba.WastageRate,
                                                    Memo = ba.Memo,
                                                }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region RecipeProcedure

        public List<Core.EnumEntry<Core.RecipeModelType, int>> GetRecipeModelTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.RecipeModelType, int>();
            }
            catch
            {
                throw;
            }
        }

        public int CreateRecipeProcedure(RecipeProcedureDto entity)
        {
            try
            {
                var procedure = _DbContext.Procedure.Find(entity.ProcedureId);
                if (procedure == null)
                    throw new BusinessException("Service.Procedure_RecordNotExist");

                var product = _DbContext.Inventory.Find(entity.ProductId);
                if (product == null)
                    throw new BusinessException("Service.Process_RecordNotExist");

                var model = new RecipeProcedure()
                {
                    RecipeProcedureId = 0,
                    ProcedureId = entity.ProcedureId,
                    ProductId = entity.ProductId,
                    RecipeName = entity.RecipeName,
                    RecipeStatus = Core.RecipeStatus.Design.ToInt32(),
                    RecipeVersion = entity.RecipeVersion,
                };
                _DbContext.RecipeProcedure.Add(model);
                _DbContext.SaveChanges();

                return model.RecipeProcedureId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRecipeProcedure(RecipeProcedureDto entity)
        {
            try
            {
                var model = _DbContext.RecipeProcedure.Find(entity.RecipeProcedureId);
                if (model == null)
                    throw new BusinessException("Service.RecipeProcedure_RecordNotExist");

                var procedure = _DbContext.Procedure.Find(entity.ProcedureId);
                if (procedure == null)
                    throw new BusinessException("Service.Procedure_RecordNotExist");

                var product = _DbContext.Inventory.Find(entity.ProductId);
                if (product == null)
                    throw new BusinessException("Service.Process_RecordNotExist");

                model.ProcedureId = entity.ProcedureId;
                model.ProductId = entity.ProductId;
                model.RecipeName = entity.RecipeName;
                model.RecipeVersion = entity.RecipeVersion;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRecipeProcedureByID(int id)
        {
            try
            {
                var model = _DbContext.RecipeProcedure.Find(id);
                if (model == null)
                    throw new BusinessException("Service.RecipeProcedure_RecordNotExist");

                _DbContext.RecipeProcedure.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RecipeProcedureDto GetRecipeProcedureByID(int id)
        {
            try
            {
                var query = from a in _DbContext.RecipeProcedure.AsNoTracking()
                            join b in _DbContext.Procedure.AsNoTracking() on a.ProcedureId equals b.ProcedureId
                            join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                            join d in _DbContext.WorkCenter.AsNoTracking() on b.WorkCenterId equals d.WorkCenterId
                            where a.RecipeProcedureId == id
                            select new RecipeProcedureDto
                            {
                                RecipeProcedureId = a.RecipeProcedureId,
                                ProcedureId = a.ProcedureId,
                                ProcedureName = b.ProcedureName,
                                WorkCenterId = b.WorkCenterId,
                                WorkCenterCode = d.WorkCenterCode,
                                WorkCenterName = d.WorkCenterName,
                                ProductId = a.ProductId,
                                ProductCode = c.InventoryCode,
                                ProductName = c.InventoryName,
                                RecipeName = a.RecipeName,
                                RecipeStatus = a.RecipeStatus,
                                RecipeVersion = a.RecipeVersion
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("Service.RecipeProcedure_RecordNotExist");
                }
                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RecipeProcedureDto> GetRecipeProcedureList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RecipeProcedure.AsNoTracking()
                            join b in _DbContext.Procedure.AsNoTracking() on a.ProcedureId equals b.ProcedureId
                            join c in _DbContext.Inventory.AsNoTracking() on a.ProductId equals c.InventoryId
                            join d in _DbContext.WorkCenter.AsNoTracking() on b.WorkCenterId equals d.WorkCenterId
                            select new RecipeProcedureDto
                            {
                                RecipeProcedureId = a.RecipeProcedureId,
                                ProcedureId = a.ProcedureId,
                                ProcedureName = b.ProcedureName,
                                WorkCenterId = b.WorkCenterId,
                                WorkCenterCode = d.WorkCenterCode,
                                WorkCenterName = d.WorkCenterName,
                                ProductId = a.ProductId,
                                ProductCode = c.InventoryCode,
                                ProductName = c.InventoryName,
                                RecipeName = a.RecipeName,
                                RecipeStatus = a.RecipeStatus,
                                RecipeVersion = a.RecipeVersion
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region RecipeUnitProcedure

        public int CreateRecipeUnitProcedure(RecipeUnitProcedureDto entity)
        {
            try
            {
                var recipeProcedure = _DbContext.RecipeProcedure.Find(entity.RecipeProcedureId);
                if (recipeProcedure == null)
                    throw new BusinessException("Service.RecipeProcedure_RecordNotExist");

                var unitProcedure = _DbContext.UnitProcedure.Find(entity.UnitProcedureId);
                if (unitProcedure == null)
                    throw new BusinessException("Service.UnitProcedure_RecordNotExist");

                var model = new RecipeUnitProcedure()
                {
                    RecipeUnitProcedureId = 0,
                    RecipeProcedureId = entity.RecipeProcedureId,
                    UnitProcedureId = entity.UnitProcedureId,
                };
                _DbContext.RecipeUnitProcedure.Add(model);
                _DbContext.SaveChanges();

                return model.RecipeUnitProcedureId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRecipeUnitProcedure(RecipeUnitProcedureDto entity)
        {
            try
            {
                var model = _DbContext.RecipeUnitProcedure.Find(entity.RecipeUnitProcedureId);
                if (model == null)
                    throw new BusinessException("Service.RecipeUnitProcedure_RecordNotExist");

                var recipeProcedure = _DbContext.RecipeProcedure.Find(entity.RecipeProcedureId);
                if (recipeProcedure == null)
                    throw new BusinessException("Service.RecipeProcedure_RecordNotExist");

                var unitProcedure = _DbContext.UnitProcedure.Find(entity.UnitProcedureId);
                if (unitProcedure == null)
                    throw new BusinessException("Service.UnitProcedure_RecordNotExist");

                model.RecipeProcedureId = entity.RecipeProcedureId;
                model.UnitProcedureId = entity.UnitProcedureId;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRecipeUnitProcedureByID(int id)
        {
            try
            {
                var model = _DbContext.RecipeUnitProcedure.Find(id);
                if (model == null)
                {
                    throw new BusinessException("Service.RecipeUnitProcedure_RecordNotExist");
                }

                _DbContext.RecipeUnitProcedure.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RecipeUnitProcedureDto GetRecipeUnitProcedureByID(int id)
        {
            try
            {
                var query = from a in _DbContext.RecipeUnitProcedure.AsNoTracking()
                            join b in _DbContext.UnitProcedure.AsNoTracking() on a.UnitProcedureId equals b.UnitProcedureId
                            join c in _DbContext.WorkUnit.AsNoTracking() on b.WorkUnitId equals c.WorkUnitId
                            where a.RecipeUnitProcedureId == id
                            select new RecipeUnitProcedureDto
                            {
                                RecipeUnitProcedureId = a.RecipeUnitProcedureId,
                                RecipeProcedureId = a.RecipeProcedureId,
                                UnitProcedureId = a.UnitProcedureId,
                                UnitProcedureName = b.UnitProcedureName,
                                WorkUnitId = b.WorkUnitId,
                                WorkUnitCode = c.WorkUnitCode,
                                WorkUnitName = c.WorkUnitName,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("Service.RecipeUnitProcedure_RecordNotExist");
                }
                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RecipeUnitProcedureDto> GetRecipeUnitProcedureList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RecipeUnitProcedure.AsNoTracking()
                            join b in _DbContext.UnitProcedure.AsNoTracking() on a.UnitProcedureId equals b.UnitProcedureId
                            join c in _DbContext.WorkUnit.AsNoTracking() on b.WorkUnitId equals c.WorkUnitId
                            select new RecipeUnitProcedureDto
                            {
                                RecipeUnitProcedureId = a.RecipeUnitProcedureId,
                                RecipeProcedureId = a.RecipeProcedureId,
                                UnitProcedureId = a.UnitProcedureId,
                                UnitProcedureName = b.UnitProcedureName,
                                WorkUnitId = b.WorkUnitId,
                                WorkUnitCode = c.WorkUnitCode,
                                WorkUnitName = c.WorkUnitName,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region RecipeParamItem

        public int CreateRecipeParamItem(RecipeParamItemDto entity)
        {
            try
            {
                var param = _DbContext.Param.Find(entity.ParamId);
                if (param == null)
                    throw new BusinessException("Service.Param_RecordNotExist");

                var tag = _DbContext.Tag.Find(entity.TagId);
                if (tag == null)
                    throw new BusinessException("Service.Tag_RecordNotExist");

                var model = new RecipeParamItem()
                {
                    RecipeParamItemId = 0,
                    RecipeModelType = entity.RecipeModelType,
                    RecipeModelId = entity.RecipeModelId,
                    ParamId = entity.ParamId,
                    TagId = entity.TagId,
                    ParamValue = entity.ParamValue ?? "",
                };
                _DbContext.RecipeParamItem.Add(model);
                _DbContext.SaveChanges();

                return model.RecipeParamItemId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRecipeParamItem(RecipeParamItemDto entity)
        {
            try
            {
                var model = _DbContext.RecipeParamItem.Find(entity.RecipeParamItemId);
                if (model == null)
                    throw new BusinessException("Service.RecipeParamItem_RecordNotExist");

                var param = _DbContext.Param.Find(entity.ParamId);
                if (param == null)
                    throw new BusinessException("Service.Param_RecordNotExist");

                var tag = _DbContext.Tag.Find(entity.TagId);
                if (tag == null)
                    throw new BusinessException("Service.Tag_RecordNotExist");

                model.RecipeModelType = entity.RecipeModelType;
                model.RecipeModelId = entity.RecipeModelId;
                model.ParamId = entity.ParamId;
                model.TagId = entity.TagId;
                model.ParamValue = entity.ParamValue;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRecipeParamItemByID(int id)
        {
            try
            {
                var model = _DbContext.RecipeParamItem.Find(id);
                if (model == null)
                    throw new BusinessException("Service.RecipeParamItem_RecordNotExist");

                _DbContext.RecipeParamItem.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RecipeParamItemDto GetRecipeParamItemByID(int id)
        {
            try
            {
                var query = from a in _DbContext.RecipeParamItem.AsNoTracking()
                            join b in _DbContext.Param.AsNoTracking() on a.ParamId equals b.ParamId
                            join c in _DbContext.Tag.AsNoTracking() on a.TagId equals c.TagId
                            where a.RecipeParamItemId == id
                            select new RecipeParamItemDto
                            {
                                RecipeParamItemId = a.RecipeParamItemId,
                                RecipeModelType = a.RecipeModelType,
                                RecipeModelId = a.RecipeModelId,
                                ParamId = a.ParamId,
                                ParamName = b.ParamName,
                                TagId = a.TagId,
                                TagName = c.TagName,
                                ParamValue = a.ParamValue
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                {
                    throw new BusinessException("Service.RecipeParamItem_RecordNotExist");
                }
                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RecipeParamItemDto> GetRecipeParamItemList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RecipeParamItem.AsNoTracking()
                            join b in _DbContext.Param.AsNoTracking() on a.ParamId equals b.ParamId
                            join c in _DbContext.Tag.AsNoTracking() on a.TagId equals c.TagId
                            select new RecipeParamItemDto
                            {
                                RecipeParamItemId = a.RecipeParamItemId,
                                RecipeModelType = a.RecipeModelType,
                                RecipeModelId = a.RecipeModelId,
                                ParamId = a.ParamId,
                                ParamName = b.ParamName,
                                TagId = a.TagId,
                                TagName = c.TagName,
                                ParamValue = a.ParamValue
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Routing

        public List<Core.EnumEntry<Core.RoutingType, int>> GetRoutingTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.RoutingType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.RoutingScope, int>> GetRoutingScopeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.RoutingScope, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.RoutingStatus, int>> GetRoutingStatusList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.RoutingStatus, int>();
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// 创建工艺路线及其工序、工步等完整层级数据，逐层解析并处理。
        /// 层级：Routing -> RoutingOperation -> RoutingOpNode / RoutingCenterAsgmt / RoutingParamAsgmt / OperationStep -> WorkInstruction / RoutingInputAsgmt / RoutingCheckpointAsgmt / RoutingToolingAsgmt
        /// </summary>
        public int CreateRouting(RoutingDto entity)
        {
            if (entity == null)
                throw new BusinessException("工艺路线数据不能为空");

            using (var ts = _DbContext.Database.BeginTransaction())
            {
                try
                {
                    // ========== 第一层：工艺路线 ==========
                    var routing = new Routing()
                    {
                        RoutingId = 0,
                        ProductId = entity.ProductId,
                        RoutingCode = entity.RoutingCode,
                        RoutingName = entity.RoutingName,
                        RoutingDesignNo = entity.RoutingDesignNo,
                        RoutingType = entity.RoutingType,
                        RoutingScope = entity.RoutingScope,
                        RoutingStatus = Core.RoutingStatus.Design.ToInt32(),
                        RoutingVersion = entity.RoutingVersion,
                        Memo = entity.Memo,
                    };
                    _DbContext.Routing.Add(routing);
                    _DbContext.SaveChanges();

                    var transRcd = new RoutingTransRcd()
                    {
                        Id = 0,
                        RoutingId = routing.RoutingId,
                        RoutingStatus = Core.RoutingStatus.Design.ToInt32(),
                        OpUserId = entity.OpUserId,
                        OpDateTime = entity.OpDateTime,
                    };
                    _DbContext.RoutingTransRcd.Add(transRcd);
                    _DbContext.SaveChanges();

                    var operations = entity.RoutingOperation ?? new List<RoutingOperationDto>();
                    if (operations.Count == 0)
                    {
                        ts.Commit();
                        return routing.RoutingId;
                    }

                    // 工序名称 -> 新生成的 OperationId（用于工序节点、工作中心、参数等关联）
                    var opNameToId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                    // ========== 第二层：工序 ==========
                    foreach (var opDto in operations.OrderBy(o => o.OperationSn))
                    {
                        var opModel = new RoutingOperation()
                        {
                            OperationId = 0,
                            RoutingId = routing.RoutingId,
                            OperationExecMode = opDto.OperationExecMode,
                            OperationName = opDto.OperationName,
                            OperationSn = opDto.OperationSn,
                            SetupTime = opDto.SetupTime,
                            TeardownTime = opDto.TeardownTime,
                            RunTime = opDto.RunTime,
                            LaborTime = opDto.LaborTime,
                            StandardTime = opDto.StandardTime,
                            Memo = opDto.Memo,
                        };
                        _DbContext.RoutingOperation.Add(opModel);
                        _DbContext.SaveChanges();

                        if (!string.IsNullOrWhiteSpace(opDto.OperationName))
                            opNameToId[opDto.OperationName.Trim()] = opModel.OperationId;
                    }

                    // ========== 第二层子项：工序节点、工作中心、参数、工步及工步子项 ==========
                    foreach (var opDto in operations)
                    {
                        var currentOpId = string.IsNullOrWhiteSpace(opDto.OperationName)
                            ? 0
                            : opNameToId.GetValueOrDefault(opDto.OperationName.Trim());
                        if (currentOpId == 0)
                            continue;

                        // 工序节点（父子关系，按名称解析父工序）
                        var nodeList = opDto.RoutingOpNode ?? new List<RoutingOpNodeDto>();
                        foreach (var node in nodeList)
                        {
                            var parentOpId = node.ParentOpId > 0
                                ? node.ParentOpId
                                : (string.IsNullOrWhiteSpace(node.ParentOpName) ? 0 : opNameToId.GetValueOrDefault(node.ParentOpName.Trim()));
                            if (parentOpId == 0)
                                continue;
                            _DbContext.RoutingOpNode.Add(new RoutingOpNode()
                            {
                                Id = 0,
                                CurrentOpId = currentOpId,
                                ParentOpId = parentOpId,
                            });
                        }
                        _DbContext.SaveChanges();

                        // 工作中心分配
                        var centerList = opDto.RoutingCenterAsgmt ?? new List<RoutingCenterAsgmtDto>();
                        foreach (var c in centerList)
                        {
                            _DbContext.RoutingCenterAsgmt.Add(new RoutingCenterAsgmt()
                            {
                                Id = 0,
                                OperationId = currentOpId,
                                WorkCenterId = c.WorkCenterId,
                            });
                        }
                        _DbContext.SaveChanges();

                        // 产出分配
                        var outputList = opDto.RoutingOutputAsgmt ?? new List<RoutingOutputAsgmtDto>();
                        foreach (var o in outputList)
                        {
                            _DbContext.RoutingOutputAsgmt.Add(new RoutingOutputAsgmt()
                            {
                                Id = 0,
                                OperationId = currentOpId,
                                ProductId = o.ProductId,
                                NQuantity = o.NQuantity,
                                DQuantity = o.DQuantity
                            });
                        }
                        _DbContext.SaveChanges();

                        // 参数分配
                        var paramList = opDto.RoutingParamAsgmt ?? new List<RoutingParamAsgmtDto>();
                        foreach (var p in paramList)
                        {
                            _DbContext.RoutingParamAsgmt.Add(new RoutingParamAsgmt()
                            {
                                Id = 0,
                                OperationId = currentOpId,
                                ParamId = p.ParamId,
                                ParamValue = p.ParamValue,
                            });
                        }
                        _DbContext.SaveChanges();

                        // 第三层：工步及工步下的工作说明书、投料、质检、工装
                        var steps = opDto.OperationStep ?? new List<OperationStepDto>();
                        foreach (var stepDto in steps.OrderBy(s => s.StepSn))
                        {
                            var stepModel = new OperationStep()
                            {
                                StepId = 0,
                                OperationId = currentOpId,
                                StepName = stepDto.StepName,
                                StepSn = stepDto.StepSn,
                                Memo = stepDto.Memo ?? "",
                            };
                            _DbContext.OperationStep.Add(stepModel);
                            _DbContext.SaveChanges();
                            var stepId = stepModel.StepId;

                            // 工作说明书
                            var wiList = stepDto.WorkInstruction ?? new List<WorkInstructionDto>();
                            foreach (var wi in wiList)
                            {
                                _DbContext.WorkInstruction.Add(new WorkInstruction()
                                {
                                    WiId = 0,
                                    StepId = stepId,
                                    WiType = wi.WiType,
                                    WiSn = wi.WiSn,
                                    WiCode = wi.WiCode,
                                    WiTitle = wi.WiTitle,
                                    WiContent = wi.WiContent,
                                    WiFilePath = wi.WiFilePath,
                                    WiFileUrl = wi.WiFileUrl,
                                    Memo = wi.Memo ?? "",
                                });
                            }
                            _DbContext.SaveChanges();

                            // 工步投料
                            var compList = stepDto.RoutingInputAsgmt ?? new List<RoutingInputAsgmtDto>();
                            foreach (var comp in compList)
                            {
                                _DbContext.RoutingInputAsgmt.Add(new RoutingInputAsgmt()
                                {
                                    Id = 0,
                                    StepId = stepId,
                                    MaterialId = comp.MaterialId,
                                    NQuantity = comp.NQuantity,
                                    DQuantity = comp.DQuantity
                                });
                            }
                            _DbContext.SaveChanges();

                            // 工步质检SIP
                            var cpList = stepDto.RoutingCheckpointAsgmt ?? new List<RoutingCheckpointAsgmtDto>();
                            foreach (var cp in cpList)
                            {
                                _DbContext.RoutingCheckpointAsgmt.Add(new RoutingCheckpointAsgmt()
                                {
                                    Id = 0,
                                    StepId = stepId,
                                    SipId = cp.SipId,
                                });
                            }
                            _DbContext.SaveChanges();

                            // 工步工装
                            var toolList = stepDto.RoutingToolingAsgmt ?? new List<RoutingToolingAsgmtDto>();
                            foreach (var tool in toolList)
                            {
                                _DbContext.RoutingToolingAsgmt.Add(new RoutingToolingAsgmt()
                                {
                                    Id = 0,
                                    StepId = stepId,
                                    ToolingTypeId = tool.ToolingTypeId,
                                    ToolingId = tool.ToolingId,
                                });
                            }
                            _DbContext.SaveChanges();
                        }
                    }

                    ts.Commit();
                    return routing.RoutingId;
                }
                catch
                {
                    ts.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// 更新工艺路线及其工序、工步等完整层级数据，增量更新（非全删全插）。
        /// 仅删除 DTO 中已不存在的子项，对存在的子项做更新或新增。
        /// </summary>
        public void UpdateRouting(RoutingDto entity)
        {
            if (entity == null)
                throw new BusinessException("工艺路线数据不能为空");
            if (entity.RoutingId <= 0)
                throw new BusinessException("工艺路线Id无效");

            using (var ts = _DbContext.Database.BeginTransaction())
            {
                try
                {
                    // ========== 第一层：工艺路线主表 ==========
                    var routing = _DbContext.Routing.FirstOrDefault(a => a.RoutingId == entity.RoutingId);
                    if (routing == null)
                        throw new BusinessException("工艺路线不存在，请检查");

                    if (routing.RoutingStatus != Core.RoutingStatus.Design.ToInt32())
                        throw new BusinessException("只有编制状态（RoutingStatus=100）的工艺路线才能修改");

                    if (_DbContext.Routing.Any(p => p.RoutingCode == entity.RoutingCode && p.RoutingName == entity.RoutingName && p.RoutingVersion == entity.RoutingVersion && p.RoutingId != entity.RoutingId))
                        throw new BusinessException("工艺路线编码重复，请检查");

                    routing.ProductId = entity.ProductId;
                    routing.RoutingCode = entity.RoutingCode;
                    routing.RoutingName = entity.RoutingName;
                    routing.RoutingDesignNo = entity.RoutingDesignNo;
                    routing.RoutingType = entity.RoutingType;
                    routing.RoutingScope = entity.RoutingScope;
                    routing.RoutingVersion = entity.RoutingVersion;
                    routing.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    var operations = entity.RoutingOperation ?? new List<RoutingOperationDto>();
                    var routingId = entity.RoutingId;

                    // 工序名称 -> OperationId（含已有 + 本次新增），用于节点父工序解析
                    var opNameToId = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    var existingOpIds = _DbContext.RoutingOperation.Where(a => a.RoutingId == routingId).Select(a => a.OperationId).ToHashSet();
                    var dtoOpIds = operations.Where(o => o.OperationId > 0).Select(o => o.OperationId).ToHashSet();

                    // ========== 删除 DTO 中已不存在的工序（及其全部子数据） ==========
                    foreach (var opIdToRemove in existingOpIds.Except(dtoOpIds).ToList())
                    {
                        var stepIds = _DbContext.OperationStep.Where(s => s.OperationId == opIdToRemove).Select(s => s.StepId).ToList();
                        _DbContext.WorkInstruction.RemoveRange(_DbContext.WorkInstruction.Where(wi => stepIds.Contains(wi.StepId)));
                        _DbContext.RoutingInputAsgmt.RemoveRange(_DbContext.RoutingInputAsgmt.Where(rc => stepIds.Contains(rc.StepId)));
                        _DbContext.RoutingCheckpointAsgmt.RemoveRange(_DbContext.RoutingCheckpointAsgmt.Where(rc => stepIds.Contains(rc.StepId)));
                        _DbContext.RoutingToolingAsgmt.RemoveRange(_DbContext.RoutingToolingAsgmt.Where(rt => stepIds.Contains(rt.StepId)));
                        _DbContext.OperationStep.RemoveRange(_DbContext.OperationStep.Where(s => s.OperationId == opIdToRemove));
                        _DbContext.RoutingParamAsgmt.RemoveRange(_DbContext.RoutingParamAsgmt.Where(rp => rp.OperationId == opIdToRemove));
                        _DbContext.RoutingCenterAsgmt.RemoveRange(_DbContext.RoutingCenterAsgmt.Where(rc => rc.OperationId == opIdToRemove));
                        _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(n => n.CurrentOpId == opIdToRemove));
                        _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(n => n.ParentOpId == opIdToRemove));
                        _DbContext.RoutingOperation.Remove(_DbContext.RoutingOperation.Find(opIdToRemove));
                        _DbContext.SaveChanges();
                    }

                    // ========== 第二层：工序 更新/新增，并维护 opNameToId ==========
                    foreach (var opDto in operations.OrderBy(o => o.OperationSn))
                    {
                        int currentOpId;
                        var existingOp = opDto.OperationId > 0 ? _DbContext.RoutingOperation.FirstOrDefault(a => a.RoutingId == routingId && a.OperationId == opDto.OperationId) : null;

                        if (existingOp != null)
                        {
                            existingOp.OperationExecMode = opDto.OperationExecMode;
                            existingOp.OperationName = opDto.OperationName;
                            existingOp.OperationSn = opDto.OperationSn;
                            existingOp.SetupTime = opDto.SetupTime;
                            existingOp.TeardownTime = opDto.TeardownTime;
                            existingOp.RunTime = opDto.RunTime;
                            existingOp.LaborTime = opDto.LaborTime;
                            existingOp.StandardTime = opDto.StandardTime;
                            existingOp.Memo = opDto.Memo;
                            _DbContext.SaveChanges();
                            currentOpId = existingOp.OperationId;
                        }
                        else
                        {
                            var newOp = new RoutingOperation()
                            {
                                OperationId = 0,
                                RoutingId = routingId,
                                OperationExecMode = opDto.OperationExecMode,
                                OperationName = opDto.OperationName,
                                OperationSn = opDto.OperationSn,
                                SetupTime = opDto.SetupTime,
                                RunTime = opDto.RunTime,
                                LaborTime = opDto.LaborTime,
                                StandardTime = opDto.StandardTime,
                                Memo = opDto.Memo,
                            };
                            _DbContext.RoutingOperation.Add(newOp);
                            _DbContext.SaveChanges();
                            currentOpId = newOp.OperationId;
                        }

                        if (!string.IsNullOrWhiteSpace(opDto.OperationName))
                            opNameToId[opDto.OperationName.Trim()] = currentOpId;

                        // ---------- 工序节点：增量更新 ----------
                        var nodeList = opDto.RoutingOpNode ?? new List<RoutingOpNodeDto>();
                        var existingNodeIds = _DbContext.RoutingOpNode.Where(n => n.CurrentOpId == currentOpId).Select(n => n.Id).ToHashSet();
                        var dtoNodeIds = nodeList.Where(n => n.Id > 0).Select(n => n.Id).ToHashSet();
                        foreach (var id in existingNodeIds.Except(dtoNodeIds))
                        {
                            var node = _DbContext.RoutingOpNode.Find(id);
                            if (node != null) _DbContext.RoutingOpNode.Remove(node);
                        }
                        _DbContext.SaveChanges();

                        foreach (var node in nodeList)
                        {
                            var parentOpId = node.ParentOpId > 0 ? node.ParentOpId : (string.IsNullOrWhiteSpace(node.ParentOpName) ? 0 : opNameToId.GetValueOrDefault(node.ParentOpName.Trim()));
                            if (parentOpId == 0) continue;

                            var existingNode = node.Id > 0 ? _DbContext.RoutingOpNode.FirstOrDefault(n => n.Id == node.Id && n.CurrentOpId == currentOpId) : null;
                            if (existingNode != null)
                            {
                                existingNode.ParentOpId = parentOpId;
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                _DbContext.RoutingOpNode.Add(new RoutingOpNode()
                                { Id = 0, CurrentOpId = currentOpId, ParentOpId = parentOpId });
                                _DbContext.SaveChanges();
                            }
                        }

                        // ---------- 工作中心分配：增量更新 ----------
                        var centerList = opDto.RoutingCenterAsgmt ?? new List<RoutingCenterAsgmtDto>();
                        var existingCenterIds = _DbContext.RoutingCenterAsgmt.Where(rc => rc.OperationId == currentOpId).Select(rc => rc.Id).ToHashSet();
                        var dtoCenterIds = centerList.Where(c => c.Id > 0).Select(c => c.Id).ToHashSet();
                        foreach (var id in existingCenterIds.Except(dtoCenterIds))
                        {
                            var e = _DbContext.RoutingCenterAsgmt.Find(id);
                            if (e != null) _DbContext.RoutingCenterAsgmt.Remove(e);
                        }
                        _DbContext.SaveChanges();
                        foreach (var c in centerList)
                        {
                            var e = c.Id > 0 ? _DbContext.RoutingCenterAsgmt.FirstOrDefault(x => x.Id == c.Id && x.OperationId == currentOpId) : null;
                            if (e != null) { e.WorkCenterId = c.WorkCenterId; _DbContext.SaveChanges(); }
                            else { _DbContext.RoutingCenterAsgmt.Add(new RoutingCenterAsgmt() { Id = 0, OperationId = currentOpId, WorkCenterId = c.WorkCenterId }); _DbContext.SaveChanges(); }
                        }

                        var outputList = opDto.RoutingOutputAsgmt ?? new List<RoutingOutputAsgmtDto>();
                        var existingOutputIds = _DbContext.RoutingOutputAsgmt.Where(rc => rc.OperationId == currentOpId).Select(rc => rc.Id).ToHashSet();
                        var dtoOutputIds = outputList.Where(c => c.Id > 0).Select(c => c.Id).ToHashSet();
                        foreach (var id in existingOutputIds.Except(dtoOutputIds))
                        {
                            var e = _DbContext.RoutingOutputAsgmt.Find(id);
                            if (e != null) _DbContext.RoutingOutputAsgmt.Remove(e);
                        }
                        _DbContext.SaveChanges();
                        foreach (var c in outputList)
                        {
                            var e = c.Id > 0 ? _DbContext.RoutingOutputAsgmt.FirstOrDefault(x => x.Id == c.Id && x.OperationId == currentOpId) : null;
                            if (e != null) { e.ProductId = c.ProductId; e.NQuantity = c.NQuantity; e.DQuantity = c.DQuantity; _DbContext.SaveChanges(); }
                            else { _DbContext.RoutingOutputAsgmt.Add(new RoutingOutputAsgmt() { Id = 0, OperationId = currentOpId, ProductId = c.ProductId, NQuantity = c.NQuantity, DQuantity = c.DQuantity }); _DbContext.SaveChanges(); }
                        }

                        // ---------- 参数分配：增量更新 ----------
                        var paramList = opDto.RoutingParamAsgmt ?? new List<RoutingParamAsgmtDto>();
                        var existingParamIds = _DbContext.RoutingParamAsgmt.Where(rp => rp.OperationId == currentOpId).Select(rp => rp.Id).ToHashSet();
                        var dtoParamIds = paramList.Where(p => p.Id > 0).Select(p => p.Id).ToHashSet();
                        foreach (var id in existingParamIds.Except(dtoParamIds))
                        {
                            var e = _DbContext.RoutingParamAsgmt.Find(id);
                            if (e != null) _DbContext.RoutingParamAsgmt.Remove(e);
                        }
                        _DbContext.SaveChanges();
                        foreach (var p in paramList)
                        {
                            var e = p.Id > 0 ? _DbContext.RoutingParamAsgmt.FirstOrDefault(x => x.Id == p.Id && x.OperationId == currentOpId) : null;
                            if (e != null) { e.ParamId = p.ParamId; e.ParamValue = p.ParamValue; _DbContext.SaveChanges(); }
                            else { _DbContext.RoutingParamAsgmt.Add(new RoutingParamAsgmt() { Id = 0, OperationId = currentOpId, ParamId = p.ParamId, ParamValue = p.ParamValue }); _DbContext.SaveChanges(); }
                        }

                        // ---------- 第三层：工步 增量更新 ----------
                        var steps = opDto.OperationStep ?? new List<OperationStepDto>();
                        var existingStepIds = _DbContext.OperationStep.Where(s => s.OperationId == currentOpId).Select(s => s.StepId).ToHashSet();
                        var dtoStepIds = steps.Where(s => s.StepId > 0).Select(s => s.StepId).ToHashSet();
                        foreach (var stepIdToRemove in existingStepIds.Except(dtoStepIds).ToList())
                        {
                            _DbContext.WorkInstruction.RemoveRange(_DbContext.WorkInstruction.Where(wi => wi.StepId == stepIdToRemove));
                            _DbContext.RoutingInputAsgmt.RemoveRange(_DbContext.RoutingInputAsgmt.Where(rc => rc.StepId == stepIdToRemove));
                            _DbContext.RoutingCheckpointAsgmt.RemoveRange(_DbContext.RoutingCheckpointAsgmt.Where(rc => rc.StepId == stepIdToRemove));
                            _DbContext.RoutingToolingAsgmt.RemoveRange(_DbContext.RoutingToolingAsgmt.Where(rt => rt.StepId == stepIdToRemove));
                            var stepEntity = _DbContext.OperationStep.Find(stepIdToRemove);
                            if (stepEntity != null) _DbContext.OperationStep.Remove(stepEntity);
                            _DbContext.SaveChanges();
                        }

                        foreach (var stepDto in steps.OrderBy(s => s.StepSn))
                        {
                            int stepId;
                            var existingStep = stepDto.StepId > 0 ? _DbContext.OperationStep.FirstOrDefault(s => s.OperationId == currentOpId && s.StepId == stepDto.StepId) : null;
                            if (existingStep != null)
                            {
                                existingStep.StepName = stepDto.StepName;
                                existingStep.StepSn = stepDto.StepSn;
                                existingStep.Memo = stepDto.Memo ?? "";
                                _DbContext.SaveChanges();
                                stepId = existingStep.StepId;
                            }
                            else
                            {
                                var newStep = new OperationStep()
                                {
                                    StepId = 0,
                                    OperationId = currentOpId,
                                    StepName = stepDto.StepName,
                                    StepSn = stepDto.StepSn,
                                    Memo = stepDto.Memo ?? "",
                                };
                                _DbContext.OperationStep.Add(newStep);
                                _DbContext.SaveChanges();
                                stepId = newStep.StepId;
                            }

                            // 工作说明书：增量更新
                            var wiList = stepDto.WorkInstruction ?? new List<WorkInstructionDto>();
                            var existingWiIds = _DbContext.WorkInstruction.Where(wi => wi.StepId == stepId).Select(wi => wi.WiId).ToHashSet();
                            var dtoWiIds = wiList.Where(wi => wi.WiId > 0).Select(wi => wi.WiId).ToHashSet();
                            foreach (var id in existingWiIds.Except(dtoWiIds))
                            {
                                var e = _DbContext.WorkInstruction.Find(id);
                                if (e != null) _DbContext.WorkInstruction.Remove(e);
                            }
                            _DbContext.SaveChanges();
                            foreach (var wi in wiList)
                            {
                                var e = wi.WiId > 0 ? _DbContext.WorkInstruction.FirstOrDefault(x => x.WiId == wi.WiId && x.StepId == stepId) : null;
                                if (e != null)
                                {
                                    e.WiType = wi.WiType; e.WiSn = wi.WiSn; e.WiCode = wi.WiCode; e.WiTitle = wi.WiTitle;
                                    e.WiContent = wi.WiContent; e.WiFilePath = wi.WiFilePath; e.WiFileUrl = wi.WiFileUrl; e.Memo = wi.Memo;
                                    _DbContext.SaveChanges();
                                }
                                else
                                {
                                    _DbContext.WorkInstruction.Add(new WorkInstruction()
                                    {
                                        WiId = 0,
                                        StepId = stepId,
                                        WiType = wi.WiType,
                                        WiSn = wi.WiSn,
                                        WiCode = wi.WiCode,
                                        WiTitle = wi.WiTitle,
                                        WiContent = wi.WiContent,
                                        WiFilePath = wi.WiFilePath,
                                        WiFileUrl = wi.WiFileUrl,
                                        Memo = wi.Memo ?? "",
                                    });
                                    _DbContext.SaveChanges();
                                }
                            }

                            // 工步投料：增量更新
                            var compList = stepDto.RoutingInputAsgmt ?? new List<RoutingInputAsgmtDto>();
                            var existingCompIds = _DbContext.RoutingInputAsgmt.Where(rc => rc.StepId == stepId).Select(rc => rc.Id).ToHashSet();
                            var dtoCompIds = compList.Where(c => c.Id > 0).Select(c => c.Id).ToHashSet();
                            foreach (var id in existingCompIds.Except(dtoCompIds))
                            {
                                var e = _DbContext.RoutingInputAsgmt.Find(id);
                                if (e != null) _DbContext.RoutingInputAsgmt.Remove(e);
                            }
                            _DbContext.SaveChanges();
                            foreach (var comp in compList)
                            {
                                var e = comp.Id > 0 ? _DbContext.RoutingInputAsgmt.FirstOrDefault(x => x.Id == comp.Id && x.StepId == stepId) : null;
                                if (e != null)
                                {
                                    e.MaterialId = comp.MaterialId;
                                    e.NQuantity = comp.NQuantity;
                                    e.DQuantity = comp.DQuantity;
                                    _DbContext.SaveChanges();
                                }
                                else { _DbContext.RoutingInputAsgmt.Add(new RoutingInputAsgmt() { Id = 0, StepId = stepId, MaterialId = comp.MaterialId, NQuantity = comp.NQuantity, DQuantity = comp.DQuantity }); _DbContext.SaveChanges(); }
                            }

                            // 工步质检SIP：增量更新
                            var cpList = stepDto.RoutingCheckpointAsgmt ?? new List<RoutingCheckpointAsgmtDto>();
                            var existingCpIds = _DbContext.RoutingCheckpointAsgmt.Where(rc => rc.StepId == stepId).Select(rc => rc.Id).ToHashSet();
                            var dtoCpIds = cpList.Where(c => c.Id > 0).Select(c => c.Id).ToHashSet();
                            foreach (var id in existingCpIds.Except(dtoCpIds))
                            {
                                var e = _DbContext.RoutingCheckpointAsgmt.Find(id);
                                if (e != null) _DbContext.RoutingCheckpointAsgmt.Remove(e);
                            }
                            _DbContext.SaveChanges();
                            foreach (var cp in cpList)
                            {
                                var e = cp.Id > 0 ? _DbContext.RoutingCheckpointAsgmt.FirstOrDefault(x => x.Id == cp.Id && x.StepId == stepId) : null;
                                if (e != null) { e.SipId = cp.SipId; _DbContext.SaveChanges(); }
                                else { _DbContext.RoutingCheckpointAsgmt.Add(new RoutingCheckpointAsgmt() { Id = 0, StepId = stepId, SipId = cp.SipId }); _DbContext.SaveChanges(); }
                            }

                            // 工步工装：增量更新
                            var toolList = stepDto.RoutingToolingAsgmt ?? new List<RoutingToolingAsgmtDto>();
                            var existingToolIds = _DbContext.RoutingToolingAsgmt.Where(rt => rt.StepId == stepId).Select(rt => rt.Id).ToHashSet();
                            var dtoToolIds = toolList.Where(t => t.Id > 0).Select(t => t.Id).ToHashSet();
                            foreach (var id in existingToolIds.Except(dtoToolIds))
                            {
                                var e = _DbContext.RoutingToolingAsgmt.Find(id);
                                if (e != null) _DbContext.RoutingToolingAsgmt.Remove(e);
                            }
                            _DbContext.SaveChanges();
                            foreach (var tool in toolList)
                            {
                                var e = tool.Id > 0 ? _DbContext.RoutingToolingAsgmt.FirstOrDefault(x => x.Id == tool.Id && x.StepId == stepId) : null;
                                if (e != null) { e.ToolingTypeId = tool.ToolingTypeId; e.ToolingId = tool.ToolingId; _DbContext.SaveChanges(); }
                                else { _DbContext.RoutingToolingAsgmt.Add(new RoutingToolingAsgmt() { Id = 0, StepId = stepId, ToolingTypeId = tool.ToolingTypeId, ToolingId = tool.ToolingId }); _DbContext.SaveChanges(); }
                            }
                        }
                    }

                    ts.Commit();
                }
                catch
                {
                    ts.Rollback();
                    throw;
                }
            }
        }

        public void CheckRouting(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Routing.Find(id);
                    if (model == null)
                        throw new BusinessException("工艺路线不存在，请检查");

                    model.RoutingStatus = 200;
                    _DbContext.SaveChanges();

                    // 增加单据变更记录
                    var transRcd = new RoutingTransRcd()
                    {
                        Id = 0,
                        RoutingId = model.RoutingId,
                        RoutingStatus = Core.RoutingStatus.Review.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.RoutingTransRcd.Add(transRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UnCheckRouting(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Routing.Find(id);
                    if (model == null)
                        throw new BusinessException("工艺路线不存在，请检查");

                    model.RoutingStatus = 100;
                    _DbContext.SaveChanges();

                    // 增加单据变更记录
                    var transRcd = new RoutingTransRcd()
                    {
                        Id = 0,
                        RoutingId = model.RoutingId,
                        RoutingStatus = Core.RoutingStatus.Design.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.RoutingTransRcd.Add(transRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 删除工艺路线及其工序、工步等全部层级数据。仅当工艺路线为编制状态（RoutingStatus=100）时允许删除。
        /// </summary>
        public void DeleteRoutingById(int routingId)
        {
            if (routingId <= 0)
                throw new BusinessException("工艺路线Id无效");

            using (var ts = _DbContext.Database.BeginTransaction())
            {
                try
                {
                    var routing = _DbContext.Routing.FirstOrDefault(a => a.RoutingId == routingId);
                    if (routing == null)
                        throw new BusinessException("工艺路线不存在，请检查");

                    if (routing.RoutingStatus != Core.RoutingStatus.Design.ToInt32())
                        throw new BusinessException("只有编制状态的工艺路线才能删除");

                    var operationIds = _DbContext.RoutingOperation.Where(a => a.RoutingId == routingId).Select(a => a.OperationId).ToList();
                    var stepIds = _DbContext.OperationStep.Where(s => operationIds.Contains(s.OperationId)).Select(s => s.StepId).ToList();

                    _DbContext.WorkInstruction.RemoveRange(_DbContext.WorkInstruction.Where(wi => stepIds.Contains(wi.StepId)));
                    _DbContext.RoutingInputAsgmt.RemoveRange(_DbContext.RoutingInputAsgmt.Where(rc => stepIds.Contains(rc.StepId)));
                    _DbContext.RoutingCheckpointAsgmt.RemoveRange(_DbContext.RoutingCheckpointAsgmt.Where(rc => stepIds.Contains(rc.StepId)));
                    _DbContext.RoutingToolingAsgmt.RemoveRange(_DbContext.RoutingToolingAsgmt.Where(rt => stepIds.Contains(rt.StepId)));
                    _DbContext.SaveChanges();

                    _DbContext.OperationStep.RemoveRange(_DbContext.OperationStep.Where(s => operationIds.Contains(s.OperationId)));
                    _DbContext.RoutingParamAsgmt.RemoveRange(_DbContext.RoutingParamAsgmt.Where(rp => operationIds.Contains(rp.OperationId)));
                    _DbContext.RoutingCenterAsgmt.RemoveRange(_DbContext.RoutingCenterAsgmt.Where(rc => operationIds.Contains(rc.OperationId)));
                    _DbContext.RoutingOutputAsgmt.RemoveRange(_DbContext.RoutingOutputAsgmt.Where(rc => operationIds.Contains(rc.OperationId)));
                    _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(n => operationIds.Contains(n.CurrentOpId) || operationIds.Contains(n.ParentOpId)));
                    _DbContext.RoutingOperation.RemoveRange(_DbContext.RoutingOperation.Where(o => o.RoutingId == routingId));
                    _DbContext.RoutingTransRcd.RemoveRange(_DbContext.RoutingTransRcd.Where(a => a.RoutingId == routingId));
                    _DbContext.Routing.Remove(routing);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
                catch
                {
                    ts.Rollback();
                    throw;
                }
            }

        }

        /// <summary>
        /// 根据工艺路线Id获取工艺路线及其工序、工步等完整层级数据（与 Create/Update/Delete 一致的层级结构）。
        /// 层级：Routing -> RoutingOperation -> RoutingOpNode / RoutingCenterAsgmt / RoutingParamAsgmt / OperationStep -> WorkInstruction / RoutingInputAsgmt / RoutingCheckpointAsgmt / RoutingToolingAsgmt
        /// </summary>
        public RoutingDto GetRoutingById(int id)
        {
            try
            {
                var model = _DbContext.Routing
                    .AsNoTracking()
                    .Where(r => r.RoutingId == id)
                    .Select(r => new RoutingDto
                    {
                        RoutingId = r.RoutingId,
                        ProductId = r.ProductId,
                        ProductCode = r.Product.InventoryCode,
                        ProductName = r.Product.InventoryName,
                        ProductModelNo = r.Product.InventoryModelNo,
                        RoutingCode = r.RoutingCode,
                        RoutingName = r.RoutingName,
                        RoutingDesignNo = r.RoutingDesignNo,
                        RoutingType = r.RoutingType,
                        RoutingScope = r.RoutingScope,
                        RoutingStatus = r.RoutingStatus,
                        RoutingVersion = r.RoutingVersion,
                        Memo = r.Memo,
                        RoutingOperation = r.RoutingOperation
                            .OrderBy(o => o.OperationSn)
                            .Select(o => new RoutingOperationDto
                            {
                                OperationId = o.OperationId,
                                RoutingId = o.RoutingId,
                                OperationExecMode = o.OperationExecMode,
                                OperationName = o.OperationName,
                                OperationSn = o.OperationSn,
                                SetupTime = o.SetupTime,
                                TeardownTime = o.TeardownTime,
                                RunTime = o.RunTime,
                                LaborTime = o.LaborTime,
                                StandardTime = o.StandardTime,
                                Memo = o.Memo,
                                RoutingOpNode = o.RoutingOpNodeCurrentOp
                                    .Select(n => new RoutingOpNodeDto
                                    {
                                        Id = n.Id,
                                        CurrentOpId = n.CurrentOpId,
                                        CurrentOpName = o.OperationName,
                                        ParentOpId = n.ParentOpId,
                                        ParentOpName = n.ParentOp != null ? n.ParentOp.OperationName : null,
                                    })
                                    .ToList(),
                                RoutingCenterAsgmt = o.RoutingCenterAsgmt
                                    .Select(rc => new RoutingCenterAsgmtDto
                                    {
                                        Id = rc.Id,
                                        OperationId = rc.OperationId,
                                        WorkCenterId = rc.WorkCenterId,
                                        WorkCenterName = rc.WorkCenter != null ? rc.WorkCenter.WorkCenterName : null,
                                        AreaId = rc.WorkCenter != null ? rc.WorkCenter.AreaId : 0,
                                        AreaName = rc.WorkCenter != null ? rc.WorkCenter.Area.AreaName : "",
                                    })
                                    .ToList(),
                                RoutingOutputAsgmt = o.RoutingOutputAsgmt
                                    .Select(rc => new RoutingOutputAsgmtDto
                                    {
                                        Id = rc.Id,
                                        OperationId = rc.OperationId,
                                        ProductId = rc.ProductId,
                                        ProductCode = rc.Product.InventoryCode,
                                        ProductName = rc.Product.InventoryName,
                                        ProductModelNo = rc.Product.InventoryModelNo,
                                        UnitName = rc.Product.MainUnit.UnitName,
                                        DQuantity = rc.DQuantity,
                                        NQuantity = rc.NQuantity
                                    })
                                    .ToList(),
                                RoutingParamAsgmt = o.RoutingParamAsgmt
                                    .Select(rp => new RoutingParamAsgmtDto
                                    {
                                        Id = rp.Id,
                                        OperationId = rp.OperationId,
                                        ParamId = rp.ParamId,
                                        ParamName = rp.Param != null ? rp.Param.ParamName : null,
                                        ParamValue = rp.ParamValue,
                                    })
                                    .ToList(),
                                OperationStep = o.OperationStep
                                    .OrderBy(s => s.StepSn)
                                    .Select(s => new OperationStepDto
                                    {
                                        StepId = s.StepId,
                                        OperationId = s.OperationId,
                                        StepName = s.StepName,
                                        StepSn = s.StepSn,
                                        Memo = s.Memo,
                                        WorkInstruction = s.WorkInstruction
                                            .Select(wi => new WorkInstructionDto
                                            {
                                                WiId = wi.WiId,
                                                StepId = wi.StepId,
                                                WiType = wi.WiType,
                                                WiSn = wi.WiSn,
                                                WiCode = wi.WiCode,
                                                WiTitle = wi.WiTitle,
                                                WiContent = wi.WiContent,
                                                WiFilePath = wi.WiFilePath,
                                                WiFileUrl = wi.WiFileUrl,
                                                Memo = wi.Memo,
                                            })
                                            .ToList(),
                                        RoutingInputAsgmt = s.RoutingInputAsgmt
                                            .Select(rca => new RoutingInputAsgmtDto
                                            {
                                                Id = rca.Id,
                                                StepId = rca.StepId,
                                                MaterialId = rca.MaterialId,
                                                MaterialName = rca.Material.InventoryName,
                                                MaterialCode = rca.Material.InventoryCode,
                                                MaterialModelNo = rca.Material.InventoryModelNo,
                                                NQuantity = rca.NQuantity,
                                                DQuantity = rca.DQuantity,
                                            })
                                            .ToList(),
                                        RoutingCheckpointAsgmt = s.RoutingCheckpointAsgmt
                                            .Select(rcp => new RoutingCheckpointAsgmtDto
                                            {
                                                Id = rcp.Id,
                                                StepId = rcp.StepId,
                                                SipId = rcp.SipId,
                                                SipName = rcp.Sip != null ? rcp.Sip.SipName : null,
                                                SipType = rcp.Sip != null ? rcp.Sip.SipType : 0,
                                            })
                                            .ToList(),
                                        RoutingToolingAsgmt = s.RoutingToolingAsgmt
                                            .Select(rta => new RoutingToolingAsgmtDto
                                            {
                                                Id = rta.Id,
                                                StepId = rta.StepId,
                                                ToolingTypeId = rta.ToolingTypeId,
                                                ToolingTypeName = rta.ToolingType != null ? rta.ToolingType.ToolingTypeName : null,
                                                ToolingId = rta.ToolingId,
                                                ToolingName = rta.Tooling != null ? rta.Tooling.ToolingName : null,
                                            })
                                            .ToList(),
                                    })
                                    .ToList(),
                            })
                            .ToList(),
                    })
                    .FirstOrDefault();

                if (model == null)
                    throw new BusinessException("工艺路线不存在，请检查");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingDto> GetRoutingList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Routing.AsNoTracking()
                            join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId
                            select new RoutingDto
                            {
                                RoutingId = a.RoutingId,
                                ProductId = a.ProductId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                ProductModelNo = a.Product.InventoryModelNo,
                                RoutingCode = a.RoutingCode,
                                RoutingName = a.RoutingName,
                                RoutingDesignNo = a.RoutingDesignNo,
                                RoutingType = a.RoutingType,
                                RoutingScope = a.RoutingScope,
                                RoutingStatus = a.RoutingStatus,
                                RoutingVersion = a.RoutingVersion,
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

        #region RoutingOperation

        public int CreateRoutingOperation(RoutingOperationDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new RoutingOperation()
                    {
                        OperationId = 0,
                        RoutingId = entity.RoutingId,
                        OperationExecMode = entity.OperationExecMode,
                        OperationName = entity.OperationName,
                        OperationSn = entity.OperationSn,
                        SetupTime = entity.SetupTime,
                        RunTime = entity.RunTime,
                        LaborTime = entity.LaborTime,
                        StandardTime = entity.StandardTime,
                        Memo = entity.Memo,
                    };

                    if (entity.RoutingOpNode != null && entity.RoutingOpNode.Count > 0)
                    {
                        foreach (var item in entity.RoutingOpNode)
                        {
                            model.RoutingOpNodeParentOp.Add(new RoutingOpNode()
                            {
                                Id = 0,
                                CurrentOpId = model.OperationId,
                                ParentOpId = item.ParentOpId,
                            });
                        }
                    }

                    _DbContext.RoutingOperation.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();

                    return model.OperationId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRoutingOperation(RoutingOperationDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingOperation
                        .Include(a => a.RoutingOpNodeCurrentOp)
                        .FirstOrDefault(a => a.OperationId == entity.OperationId);
                    if (model == null)
                        throw new BusinessException($"��ǰ���ղ�����");

                    model.RoutingId = entity.RoutingId;
                    model.OperationExecMode = entity.OperationExecMode;
                    model.OperationName = entity.OperationName;
                    model.OperationSn = entity.OperationSn;
                    model.SetupTime = entity.SetupTime;
                    model.RunTime = entity.RunTime;
                    model.LaborTime = entity.LaborTime;
                    model.StandardTime = entity.StandardTime;
                    model.Memo = entity.Memo;

                    _DbContext.SaveChanges();

                    //已旧明细为目标取得删除明细
                    foreach (var itemOld in model.RoutingOpNodeCurrentOp)
                    {
                        if (!entity.RoutingOpNode.Any(m => m.Id == itemOld.Id))
                        {
                            _DbContext.RoutingOpNode.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    //更新明细
                    if (entity.RoutingOpNode != null && entity.RoutingOpNode.Count > 0)
                    {
                        //已新明细为目标执行新增与更新
                        foreach (var item in entity.RoutingOpNode)
                        {
                            var routingOpNode = model.RoutingOpNodeCurrentOp.FirstOrDefault(m => m.Id == item.Id);
                            if (routingOpNode == null)
                            {
                                var opNode = new RoutingOpNode()
                                {
                                    Id = 0,
                                    CurrentOpId = model.OperationId,
                                    ParentOpId = item.ParentOpId,
                                };
                                _DbContext.RoutingOpNode.Add(opNode);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                routingOpNode.ParentOpId = item.ParentOpId;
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

        public void DeleteRoutingOperationById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingOperation.Find(id);
                    if (model == null)
                        throw new BusinessException($"当前工艺路线不存在");

                    _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(a => a.CurrentOpId == id));
                    _DbContext.SaveChanges();

                    _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(a => a.ParentOpId == id));
                    _DbContext.SaveChanges();

                    _DbContext.RoutingOperation.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RoutingOperationDto GetRoutingOperationById(int id)
        {
            try
            {
                var query = from a in _DbContext.RoutingOperation.AsNoTracking()
                            where a.OperationId == id
                            select new RoutingOperationDto
                            {
                                OperationId = a.OperationId,
                                RoutingId = a.RoutingId,
                                OperationExecMode = a.OperationExecMode,
                                OperationName = a.OperationName,
                                OperationSn = a.OperationSn,
                                SetupTime = a.SetupTime,
                                RunTime = a.RunTime,
                                LaborTime = a.LaborTime,
                                StandardTime = a.StandardTime,
                                Memo = a.Memo,
                                RoutingOpNode = (from aa in _DbContext.RoutingOpNode.AsNoTracking()
                                                 where aa.CurrentOpId == a.OperationId
                                                 select new RoutingOpNodeDto
                                                 {
                                                     Id = aa.Id,
                                                     CurrentOpId = aa.CurrentOpId,
                                                     ParentOpId = aa.ParentOpId,
                                                 }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���ղ�����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingOperationDto> GetRoutingOperationList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RoutingOperation.AsNoTracking()
                            select new RoutingOperationDto
                            {
                                OperationId = a.OperationId,
                                RoutingId = a.RoutingId,
                                OperationExecMode = a.OperationExecMode,
                                OperationName = a.OperationName,
                                OperationSn = a.OperationSn,
                                SetupTime = a.SetupTime,
                                RunTime = a.RunTime,
                                LaborTime = a.LaborTime,
                                StandardTime = a.StandardTime,
                                Memo = a.Memo,
                                RoutingOpNode = (from aa in _DbContext.RoutingOpNode.AsNoTracking()
                                                 where aa.CurrentOpId == a.OperationId
                                                 select new RoutingOpNodeDto
                                                 {
                                                     Id = aa.Id,
                                                     CurrentOpId = aa.CurrentOpId,
                                                     ParentOpId = aa.ParentOpId,
                                                 }).ToList(),
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveRoutingOperation(int routingId, List<RoutingOperationDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 根据routingId找到旧的记录
                    var oldRoutingOperations = _DbContext.RoutingOperation.Where(a => a.RoutingId == routingId).ToList();

                    // 已旧明细为目标取得删除明细
                    foreach (var oldRoutingOperation in oldRoutingOperations)
                    {
                        if (!entities.Any(a => a.OperationId == oldRoutingOperation.OperationId))
                        {
                            var routingOperationIds = _DbContext.RoutingOperation.Where(a => a.OperationId == oldRoutingOperation.OperationId).Select(a => a.OperationId).ToList();

                            var operationStepIds = _DbContext.OperationStep.Where(a => routingOperationIds.Contains(a.OperationId)).Select(a => a.StepId).ToList();

                            _DbContext.WorkInstruction.RemoveRange(_DbContext.WorkInstruction.Where(a => operationStepIds.Contains(a.StepId)));

                            _DbContext.RoutingInputAsgmt.RemoveRange(_DbContext.RoutingInputAsgmt.Where(a => operationStepIds.Contains(a.StepId)));

                            _DbContext.RoutingCheckpointAsgmt.RemoveRange(_DbContext.RoutingCheckpointAsgmt.Where(a => operationStepIds.Contains(a.StepId)));

                            _DbContext.RoutingToolingAsgmt.RemoveRange(_DbContext.RoutingToolingAsgmt.Where(a => operationStepIds.Contains(a.StepId)));

                            _DbContext.RoutingParamAsgmt.RemoveRange(_DbContext.RoutingParamAsgmt.Where(a => a.OperationId == oldRoutingOperation.OperationId));

                            _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(a => a.CurrentOpId == oldRoutingOperation.OperationId));

                            _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(a => a.ParentOpId == oldRoutingOperation.OperationId));

                            _DbContext.RoutingOperation.RemoveRange(_DbContext.RoutingOperation.Where(a => a.OperationId == oldRoutingOperation.OperationId));
                        }

                        _DbContext.SaveChanges();
                    }

                    //先创建除了关联节点以外的信息，并删除所有的关联节点的信息
                    foreach (var entity in entities)
                    {
                        //判断RoutingOperation是否存在，存在则修改，不存在则新增
                        var routingOperation = _DbContext.RoutingOperation.FirstOrDefault(a => a.OperationId == entity.OperationId);

                        if (routingOperation == null)
                        {
                            //创建工序信息
                            var model = new RoutingOperation()
                            {
                                OperationId = 0,
                                RoutingId = entity.RoutingId,
                                OperationExecMode = entity.OperationExecMode,
                                OperationName = entity.OperationName,
                                OperationSn = entity.OperationSn,
                                SetupTime = entity.SetupTime,
                                RunTime = entity.RunTime,
                                LaborTime = entity.LaborTime,
                                StandardTime = entity.StandardTime,
                                Memo = entity.Memo,
                            };
                            _DbContext.RoutingOperation.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            routingOperation.RoutingId = entity.RoutingId;
                            routingOperation.OperationExecMode = entity.OperationExecMode;
                            routingOperation.OperationName = entity.OperationName;
                            routingOperation.OperationSn = entity.OperationSn;
                            routingOperation.SetupTime = entity.SetupTime;
                            routingOperation.RunTime = entity.RunTime;
                            routingOperation.LaborTime = entity.LaborTime;
                            routingOperation.StandardTime = entity.StandardTime;
                            routingOperation.Memo = entity.Memo;
                            _DbContext.SaveChanges();

                            //删除关联节点的信息
                            _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(a => a.CurrentOpId == routingOperation.OperationId));
                            _DbContext.RoutingOpNode.RemoveRange(_DbContext.RoutingOpNode.Where(a => a.ParentOpId == routingOperation.OperationId));
                            _DbContext.SaveChanges();
                        }
                    }

                    //创建关联节点的信息
                    foreach (var entity in entities)
                    {
                        if (entity.RoutingOpNode != null && entity.RoutingOpNode.Count > 0)
                        {
                            foreach (var item in entity.RoutingOpNode)
                            {
                                //根据CurrentName找到当前节点的信息
                                var current = _DbContext.RoutingOperation.FirstOrDefault(a => a.RoutingId == routingId && a.OperationName == item.CurrentOpName);
                                //根据ParentName找到父级节点的信息
                                var parent = _DbContext.RoutingOperation.FirstOrDefault(a => a.RoutingId == routingId && a.OperationName == item.ParentOpName);
                                if (current != null && parent != null)
                                {
                                    var opNode = new RoutingOpNode()
                                    {
                                        Id = 0,
                                        CurrentOpId = current.OperationId,
                                        ParentOpId = parent.OperationId,
                                    };
                                    _DbContext.RoutingOpNode.Add(opNode);
                                    _DbContext.SaveChanges();
                                }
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

        #endregion

        #region OperationStep

        public List<Core.EnumEntry<Core.WiType, int>> GetWiTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.WiType, int>();
            }
            catch
            {
                throw;
            }
        }

        public int CreateOperationStep(OperationStepDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new OperationStep()
                    {
                        StepId = 0,
                        OperationId = entity.OperationId,
                        StepName = entity.StepName,
                        StepSn = entity.StepSn,
                        Memo = entity.Memo ?? "",
                    };

                    _DbContext.OperationStep.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();

                    return model.StepId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateOperationStep(OperationStepDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.OperationStep
                        .FirstOrDefault(a => a.StepId == entity.StepId);

                    if (model == null)
                        throw new BusinessException($"当前工艺不存在");

                    //工艺路线编辑
                    model.OperationId = entity.OperationId;
                    model.StepName = entity.StepName;
                    model.StepSn = entity.StepSn;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteOperationStepById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.OperationStep.Find(id);
                    if (model == null)
                        throw new BusinessException($"当前工艺路线不存在");

                    _DbContext.OperationStep.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public OperationStepDto GetOperationStepById(int id)
        {
            try
            {
                var query = from a in _DbContext.OperationStep.AsNoTracking()
                            where a.StepId == id
                            select new OperationStepDto
                            {
                                StepId = a.StepId,
                                OperationId = a.OperationId,
                                StepName = a.StepName,
                                StepSn = a.StepSn,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���ղ�����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<OperationStepDto> GetOperationStepList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.OperationStep.AsNoTracking()
                            select new OperationStepDto
                            {
                                StepId = a.StepId,
                                OperationId = a.OperationId,
                                StepName = a.StepName,
                                StepSn = a.StepSn,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveOperationStep(int operationId, List<OperationStepDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 根据OperationId找到旧的记录
                    var oldOperationSteps = _DbContext.OperationStep.Where(a => a.OperationId == operationId).ToList();

                    //已旧明细为目标取得删除明细
                    foreach (var oldOperationStep in oldOperationSteps)
                    {
                        if (!entities.Any(m => m.StepId == oldOperationStep.StepId))
                        {

                            _DbContext.WorkInstruction.RemoveRange(_DbContext.WorkInstruction.Where(a => a.StepId == oldOperationStep.StepId));

                            _DbContext.RoutingInputAsgmt.RemoveRange(_DbContext.RoutingInputAsgmt.Where(a => a.StepId == oldOperationStep.StepId));

                            _DbContext.RoutingCheckpointAsgmt.RemoveRange(_DbContext.RoutingCheckpointAsgmt.Where(a => a.StepId == oldOperationStep.StepId));

                            _DbContext.RoutingToolingAsgmt.RemoveRange(_DbContext.RoutingToolingAsgmt.Where(a => a.StepId == oldOperationStep.StepId));

                            _DbContext.OperationStep.RemoveRange(_DbContext.OperationStep.Where(a => a.StepId == oldOperationStep.StepId));
                        }

                        _DbContext.SaveChanges();
                    }

                    foreach (var entity in entities)
                    {
                        //工艺路线存在性检查
                        var step = _DbContext.OperationStep
                            .FirstOrDefault(a => a.StepId == entity.StepId);

                        if (step == null)
                        {
                            //创建工艺路线信息
                            var model = new OperationStep()
                            {
                                StepId = 0,
                                OperationId = entity.OperationId,
                                StepName = entity.StepName,
                                StepSn = entity.StepSn,
                                Memo = entity.Memo ?? "",
                            };
                            _DbContext.OperationStep.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            //工艺路线编辑
                            step.OperationId = entity.OperationId;
                            step.StepName = entity.StepName;
                            step.StepSn = entity.StepSn;
                            step.Memo = entity.Memo;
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

        #endregion

        #region RoutingCenterAsgmt

        public void CreateRoutingCenterAsgmt(RoutingCenterAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new RoutingCenterAsgmt()
                    {
                        Id = 0,
                        OperationId = entity.OperationId,
                        WorkCenterId = entity.WorkCenterId,
                    };

                    _DbContext.RoutingCenterAsgmt.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRoutingCenterAsgmt(RoutingCenterAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingCenterAsgmt
                        .FirstOrDefault(a => a.Id == entity.Id);

                    if (model == null)
                        throw new BusinessException($"��ǰ���ղ�����");

                    model.OperationId = entity.OperationId;
                    model.WorkCenterId = entity.WorkCenterId;

                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRoutingCenterAsgmtById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingCenterAsgmt.Find(id);
                    if (model == null)
                        throw new BusinessException($"��ǰ����·�߲�����");

                    _DbContext.RoutingCenterAsgmt.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RoutingCenterAsgmtDto GetRoutingCenterAsgmtById(int id)
        {
            try
            {
                var query = from a in _DbContext.RoutingCenterAsgmt.AsNoTracking()
                            where a.Id == id
                            select new RoutingCenterAsgmtDto
                            {
                                Id = a.Id,
                                OperationId = a.OperationId,
                                WorkCenterId = a.WorkCenterId,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���ղ�����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingCenterAsgmtDto> GetRoutingCenterAsgmtList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RoutingCenterAsgmt.AsNoTracking()
                            select new RoutingCenterAsgmtDto
                            {
                                Id = a.Id,
                                OperationId = a.OperationId,
                                WorkCenterId = a.WorkCenterId,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveRoutingCenterAsgmt(int operationId, List<RoutingCenterAsgmtDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var operation = _DbContext.RoutingOperation.FirstOrDefault(a => a.OperationId == operationId);
                    if (operation == null)
                        throw new BusinessException("");

                    // 找到工艺路线的类型
                    var routing = _DbContext.Routing.FirstOrDefault(a => a.RoutingId == operation.RoutingId);
                    if (routing == null)
                        throw new BusinessException("");

                    if (routing.RoutingType == Core.RoutingType.StandardRouting.ToInt32())
                    {
                        // 根据OperationId找到旧的记录
                        var oldRoutingCenterAsgmts = _DbContext.RoutingCenterAsgmt.Where(a => a.OperationId == operationId).ToList();

                        //已旧明细为目标取得删除明细
                        foreach (var oldRoutingCenterAsgmt in oldRoutingCenterAsgmts)
                        {
                            if (!entities.Any(m => m.Id == oldRoutingCenterAsgmt.Id))
                            {
                                _DbContext.RoutingCenterAsgmt.Remove(oldRoutingCenterAsgmt);
                            }

                            _DbContext.SaveChanges();
                        }

                        foreach (var entity in entities)
                        {
                            var center = _DbContext.RoutingCenterAsgmt
                               .FirstOrDefault(a => a.Id == entity.Id);

                            if (center == null)
                            {
                                var model = new RoutingCenterAsgmt()
                                {
                                    Id = 0,
                                    OperationId = entity.OperationId,
                                    WorkCenterId = entity.WorkCenterId,
                                };

                                _DbContext.RoutingCenterAsgmt.Add(model);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                center.WorkCenterId = entity.WorkCenterId;

                                _DbContext.SaveChanges();
                            }
                        }
                    }
                    else
                    {
                        var center = _DbContext.RoutingCenterAsgmt.FirstOrDefault(a => a.OperationId == operationId);
                        if (center == null)
                        {
                            var model = new RoutingCenterAsgmt()
                            {
                                Id = 0,
                                OperationId = entities[0].OperationId,
                                WorkCenterId = entities[0].WorkCenterId,
                            };

                            _DbContext.RoutingCenterAsgmt.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            center.WorkCenterId = entities[0].WorkCenterId;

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

        #endregion

        #region RoutingOutputAsgmt

        public void CreateRoutingOutputAsgmt(RoutingOutputAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new RoutingOutputAsgmt()
                    {
                        Id = 0,
                        OperationId = entity.OperationId,
                        ProductId = entity.ProductId,
                        NQuantity = entity.NQuantity,
                        DQuantity = entity.DQuantity
                    };

                    _DbContext.RoutingOutputAsgmt.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRoutingOutputAsgmt(RoutingOutputAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingOutputAsgmt
                        .FirstOrDefault(a => a.Id == entity.Id);

                    if (model == null)
                        throw new BusinessException($"未查询到相关信息");

                    model.OperationId = entity.OperationId;
                    model.ProductId = entity.ProductId;
                    model.NQuantity = entity.NQuantity;
                    model.DQuantity = entity.DQuantity;

                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRoutingOutputAsgmtById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingOutputAsgmt.Find(id);
                    if (model == null)
                        throw new BusinessException($"未查询到相关信息");

                    _DbContext.RoutingOutputAsgmt.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RoutingOutputAsgmtDto GetRoutingOutputAsgmtById(int id)
        {
            try
            {
                var query = from a in _DbContext.RoutingOutputAsgmt.AsNoTracking()
                            where a.Id == id
                            select new RoutingOutputAsgmtDto
                            {
                                Id = a.Id,
                                OperationId = a.OperationId,
                                ProductId = a.ProductId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                ProductModelNo = a.Product.InventoryModelNo,
                                UnitName = a.Product.MainUnit.UnitName,
                                NQuantity = a.NQuantity,
                                DQuantity = a.DQuantity
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未查询到相关信息");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingOutputAsgmtDto> GetRoutingOutputAsgmtList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RoutingOutputAsgmt.AsNoTracking()
                            select new RoutingOutputAsgmtDto
                            {
                                Id = a.Id,
                                OperationId = a.OperationId,
                                ProductId = a.ProductId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                ProductModelNo = a.Product.InventoryModelNo,
                                UnitName = a.Product.MainUnit.UnitName,
                                NQuantity = a.NQuantity,
                                DQuantity = a.DQuantity
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveRoutingOutputAsgmt(int operationId, List<RoutingOutputAsgmtDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var operation = _DbContext.RoutingOperation.FirstOrDefault(a => a.OperationId == operationId);
                    if (operation == null)
                        throw new BusinessException("");

                    // 找到工艺路线的类型
                    var routing = _DbContext.Routing.FirstOrDefault(a => a.RoutingId == operation.RoutingId);
                    if (routing == null)
                        throw new BusinessException("");

                    if (routing.RoutingType == Core.RoutingType.StandardRouting.ToInt32())
                    {
                        // 根据OperationId找到旧的记录
                        var oldRoutingOutputAsgmts = _DbContext.RoutingOutputAsgmt.Where(a => a.OperationId == operationId).ToList();

                        //已旧明细为目标取得删除明细
                        foreach (var oldRoutingOutputAsgmt in oldRoutingOutputAsgmts)
                        {
                            if (!entities.Any(m => m.Id == oldRoutingOutputAsgmt.Id))
                            {
                                _DbContext.RoutingOutputAsgmt.Remove(oldRoutingOutputAsgmt);
                            }

                            _DbContext.SaveChanges();
                        }

                        foreach (var entity in entities)
                        {
                            var output = _DbContext.RoutingOutputAsgmt
                               .FirstOrDefault(a => a.Id == entity.Id);

                            if (output == null)
                            {
                                var model = new RoutingOutputAsgmt()
                                {
                                    Id = 0,
                                    OperationId = entity.OperationId,
                                    ProductId = entity.ProductId,
                                    NQuantity = entity.NQuantity,
                                    DQuantity = entity.DQuantity
                                };

                                _DbContext.RoutingOutputAsgmt.Add(model);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                output.OperationId = entity.OperationId;
                                output.ProductId = entity.ProductId;
                                output.NQuantity = entity.NQuantity;
                                output.DQuantity = entity.DQuantity;
                                _DbContext.SaveChanges();
                            }
                        }
                    }
                    else
                    {
                        var output = _DbContext.RoutingOutputAsgmt.FirstOrDefault(a => a.OperationId == operationId);
                        if (output == null)
                        {
                            var model = new RoutingOutputAsgmt()
                            {
                                Id = 0,
                                OperationId = entities[0].OperationId,
                                ProductId = entities[0].ProductId,
                                NQuantity = entities[0].NQuantity,
                                DQuantity = entities[0].DQuantity
                            };

                            _DbContext.RoutingOutputAsgmt.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            output.OperationId = entities[0].OperationId;
                            output.ProductId = entities[0].ProductId;
                            output.NQuantity = entities[0].NQuantity;
                            output.DQuantity = entities[0].DQuantity;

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

        #endregion

        #region RoutingParamAsgmt

        public void CreateRoutingParamAsgmt(RoutingParamAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new RoutingParamAsgmt()
                    {
                        Id = 0,
                        OperationId = entity.OperationId,
                        ParamId = entity.ParamId,
                        ParamValue = entity.ParamValue,
                    };

                    _DbContext.RoutingParamAsgmt.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRoutingParamAsgmt(RoutingParamAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingParamAsgmt
                        .FirstOrDefault(a => a.Id == entity.Id);

                    if (model == null)
                        throw new BusinessException($"��ǰ���ղ�����");

                    model.OperationId = entity.OperationId;
                    model.ParamId = entity.ParamId;
                    model.ParamValue = entity.ParamValue;

                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRoutingParamAsgmtById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingParamAsgmt.Find(id);
                    if (model == null)
                        throw new BusinessException($"��ǰ����·�߲�����");

                    _DbContext.RoutingParamAsgmt.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RoutingParamAsgmtDto GetRoutingParamAsgmtById(int id)
        {
            try
            {
                var query = from a in _DbContext.RoutingParamAsgmt.AsNoTracking()
                            where a.Id == id
                            select new RoutingParamAsgmtDto
                            {
                                Id = a.Id,
                                OperationId = a.OperationId,
                                ParamId = a.ParamId,
                                ParamValue = a.ParamValue,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���ղ�����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingParamAsgmtDto> GetRoutingParamAsgmtList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RoutingParamAsgmt.AsNoTracking()
                            select new RoutingParamAsgmtDto
                            {
                                Id = a.Id,
                                OperationId = a.OperationId,
                                ParamId = a.ParamId,
                                ParamValue = a.ParamValue,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveRoutingParamAsgmt(int operationId, List<RoutingParamAsgmtDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 根据OperationId找到旧的记录
                    var oldRoutingParamAsgmts = _DbContext.RoutingParamAsgmt.Where(a => a.OperationId == operationId).ToList();

                    //已旧明细为目标取得删除明细
                    foreach (var oldRoutingParamAsgmt in oldRoutingParamAsgmts)
                    {
                        if (!entities.Any(m => m.Id == oldRoutingParamAsgmt.Id))
                        {
                            _DbContext.RoutingParamAsgmt.Remove(oldRoutingParamAsgmt);
                        }

                        _DbContext.SaveChanges();
                    }

                    foreach (var entity in entities)
                    {
                        var param = _DbContext.RoutingParamAsgmt
                           .FirstOrDefault(a => a.Id == entity.Id);

                        if (param == null)
                        {
                            var model = new RoutingParamAsgmt()
                            {
                                Id = 0,
                                OperationId = entity.OperationId,
                                ParamId = entity.ParamId,
                                ParamValue = entity.ParamValue,
                            };

                            _DbContext.RoutingParamAsgmt.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            param.OperationId = entity.OperationId;
                            param.ParamId = entity.ParamId;
                            param.ParamValue = entity.ParamValue;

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

        #endregion

        #region RoutingUnitAsgmt

        public void CreateRoutingUnitAsgmt(RoutingUnitAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new RoutingUnitAsgmt()
                    {
                        Id = 0,
                        StepId = entity.StepId,
                        WorkUnitId = entity.WorkUnitId,
                    };

                    _DbContext.RoutingUnitAsgmt.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRoutingUnitAsgmt(RoutingUnitAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingUnitAsgmt
                        .FirstOrDefault(a => a.Id == entity.Id);

                    if (model == null)
                        throw new BusinessException($"��ǰ���ղ�����");

                    model.StepId = entity.StepId;
                    model.WorkUnitId = entity.WorkUnitId;

                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRoutingUnitAsgmtById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingUnitAsgmt.Find(id);
                    if (model == null)
                        throw new BusinessException($"��ǰ����·�߲�����");

                    _DbContext.RoutingUnitAsgmt.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RoutingUnitAsgmtDto GetRoutingUnitAsgmtById(int id)
        {
            try
            {
                var query = from a in _DbContext.RoutingUnitAsgmt.AsNoTracking()
                            where a.Id == id
                            select new RoutingUnitAsgmtDto
                            {
                                Id = a.Id,
                                StepId = a.StepId,
                                WorkUnitId = a.WorkUnitId,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���ղ�����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingUnitAsgmtDto> GetRoutingUnitAsgmtList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RoutingUnitAsgmt.AsNoTracking()
                            select new RoutingUnitAsgmtDto
                            {
                                Id = a.Id,
                                StepId = a.StepId,
                                WorkUnitId = a.WorkUnitId,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveRoutingUnitAsgmt(int stepId, List<RoutingUnitAsgmtDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var step = _DbContext.OperationStep.FirstOrDefault(a => a.StepId == stepId);
                    if (step == null)
                        throw new BusinessException("");

                    // 找到工艺路线的类型
                    var routingOperation = _DbContext.RoutingOperation.FirstOrDefault(a => a.OperationId == step.OperationId);
                    if (routingOperation == null)
                        throw new BusinessException("");

                    var routing = _DbContext.Routing.FirstOrDefault(a => a.RoutingId == routingOperation.RoutingId);
                    if (routing == null)
                        throw new BusinessException("");

                    if (routing.RoutingType == Core.RoutingType.DetailedRouting.ToInt32())
                    {
                        // 根据OperationId找到旧的记录
                        var oldRoutingUnitAsgmts = _DbContext.RoutingUnitAsgmt.Where(a => a.StepId == stepId).ToList();

                        //已旧明细为目标取得删除明细
                        foreach (var oldRoutingUnitAsgmt in oldRoutingUnitAsgmts)
                        {
                            if (!entities.Any(m => m.Id == oldRoutingUnitAsgmt.Id))
                            {
                                _DbContext.RoutingUnitAsgmt.Remove(oldRoutingUnitAsgmt);
                            }

                            _DbContext.SaveChanges();
                        }

                        foreach (var entity in entities)
                        {
                            var unit = _DbContext.RoutingUnitAsgmt
                               .FirstOrDefault(a => a.Id == entity.Id);

                            if (unit == null)
                            {
                                var model = new RoutingUnitAsgmt()
                                {
                                    Id = 0,
                                    StepId = entity.StepId,
                                    WorkUnitId = entity.WorkUnitId,
                                };

                                _DbContext.RoutingUnitAsgmt.Add(model);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                unit.WorkUnitId = entity.WorkUnitId;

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

        #endregion

        #region RoutingInputAsgmt

        public void CreateRoutingInputAsgmt(RoutingInputAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new RoutingInputAsgmt()
                    {
                        Id = 0,
                        StepId = entity.StepId,
                        MaterialId = entity.MaterialId,
                        NQuantity = entity.NQuantity,
                        DQuantity = entity.DQuantity,
                    };

                    _DbContext.RoutingInputAsgmt.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRoutingInputAsgmt(RoutingInputAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingInputAsgmt
                        .FirstOrDefault(a => a.Id == entity.Id);

                    if (model == null)
                        throw new BusinessException($"未查询到相关信息");

                    model.StepId = entity.StepId;
                    model.MaterialId = entity.MaterialId;
                    model.NQuantity = entity.NQuantity;
                    model.DQuantity = entity.DQuantity;

                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRoutingInputAsgmtById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingInputAsgmt.Find(id);
                    if (model == null)
                        throw new BusinessException($"未查询到相关信息");

                    _DbContext.RoutingInputAsgmt.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RoutingInputAsgmtDto GetRoutingInputAsgmtById(int id)
        {
            try
            {
                var query = from a in _DbContext.RoutingInputAsgmt.AsNoTracking()
                            where a.Id == id
                            select new RoutingInputAsgmtDto
                            {
                                Id = a.Id,
                                StepId = a.StepId,
                                MaterialId = a.MaterialId,
                                NQuantity = a.NQuantity,
                                DQuantity = a.DQuantity
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("未查询到相关信息");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingInputAsgmtDto> GetRoutingInputAsgmtList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RoutingInputAsgmt.AsNoTracking()
                            select new RoutingInputAsgmtDto
                            {
                                Id = a.Id,
                                StepId = a.StepId,
                                MaterialId = a.MaterialId,
                                NQuantity = a.NQuantity,
                                DQuantity = a.DQuantity
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveRoutingInputAsgmt(int stepId, List<RoutingInputAsgmtDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 根据StepId找到旧的记录
                    var oldRoutingInputAsgmts = _DbContext.RoutingInputAsgmt.Where(a => a.StepId == stepId).ToList();

                    //已旧明细为目标取得删除明细
                    foreach (var oldRoutingInputAsgmt in oldRoutingInputAsgmts)
                    {
                        if (!entities.Any(m => m.Id == oldRoutingInputAsgmt.Id))
                        {
                            _DbContext.RoutingInputAsgmt.Remove(oldRoutingInputAsgmt);
                        }

                        _DbContext.SaveChanges();
                    }

                    foreach (var entity in entities)
                    {

                        var component = _DbContext.RoutingInputAsgmt
                           .FirstOrDefault(a => a.Id == entity.Id);

                        if (component == null)
                        {
                            var model = new RoutingInputAsgmt()
                            {
                                Id = 0,
                                StepId = entity.StepId,
                                MaterialId = entity.MaterialId,
                                NQuantity = entity.NQuantity,
                                DQuantity = entity.DQuantity
                            };

                            _DbContext.RoutingInputAsgmt.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            component.MaterialId = entity.MaterialId;
                            component.NQuantity = entity.NQuantity;
                            component.DQuantity = entity.DQuantity;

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

        #endregion

        #region RoutingCheckpointAsgmt

        public void CreateRoutingCheckpointAsgmt(RoutingCheckpointAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new RoutingCheckpointAsgmt()
                    {
                        Id = 0,
                        StepId = entity.StepId,
                        SipId = entity.SipId,
                    };

                    _DbContext.RoutingCheckpointAsgmt.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRoutingCheckpointAsgmt(RoutingCheckpointAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingCheckpointAsgmt
                        .FirstOrDefault(a => a.Id == entity.Id);

                    if (model == null)
                        throw new BusinessException($"��ǰ���ղ�����");

                    model.StepId = entity.StepId;
                    model.SipId = entity.SipId;

                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRoutingCheckpointAsgmtById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingCheckpointAsgmt.Find(id);
                    if (model == null)
                        throw new BusinessException($"��ǰ����·�߲�����");

                    _DbContext.RoutingCheckpointAsgmt.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RoutingCheckpointAsgmtDto GetRoutingCheckpointAsgmtById(int id)
        {
            try
            {
                var query = from a in _DbContext.RoutingCheckpointAsgmt.AsNoTracking()
                            where a.Id == id
                            select new RoutingCheckpointAsgmtDto
                            {
                                Id = a.Id,
                                StepId = a.StepId,
                                SipId = a.SipId,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���ղ�����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingCheckpointAsgmtDto> GetRoutingCheckpointAsgmtList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RoutingCheckpointAsgmt.AsNoTracking()
                            select new RoutingCheckpointAsgmtDto
                            {
                                Id = a.Id,
                                StepId = a.StepId,
                                SipId = a.SipId,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveRoutingCheckpointAsgmt(int stepId, List<RoutingCheckpointAsgmtDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 根据StepId找到旧的记录
                    var oldRoutingCheckpointAsgmts = _DbContext.RoutingCheckpointAsgmt.Where(a => a.StepId == stepId).ToList();

                    //已旧明细为目标取得删除明细
                    foreach (var oldRoutingCheckpointAsgmt in oldRoutingCheckpointAsgmts)
                    {
                        if (!entities.Any(m => m.Id == oldRoutingCheckpointAsgmt.Id))
                        {
                            _DbContext.RoutingCheckpointAsgmt.Remove(oldRoutingCheckpointAsgmt);
                        }

                        _DbContext.SaveChanges();
                    }

                    foreach (var entity in entities)
                    {

                        var checkpoint = _DbContext.RoutingCheckpointAsgmt
                           .FirstOrDefault(a => a.Id == entity.Id);

                        if (checkpoint == null)
                        {
                            var model = new RoutingCheckpointAsgmt()
                            {
                                Id = 0,
                                StepId = entity.StepId,
                                SipId = entity.SipId,
                            };

                            _DbContext.RoutingCheckpointAsgmt.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            checkpoint.SipId = entity.SipId;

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

        #endregion

        #region RoutingToolingAsgmt

        public void CreateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new RoutingToolingAsgmt()
                    {
                        Id = 0,
                        StepId = entity.StepId,
                        ToolingTypeId = entity.ToolingTypeId,
                        ToolingId = entity.ToolingId,
                    };

                    _DbContext.RoutingToolingAsgmt.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateRoutingToolingAsgmt(RoutingToolingAsgmtDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingToolingAsgmt
                        .FirstOrDefault(a => a.Id == entity.Id);

                    if (model == null)
                        throw new BusinessException($"��ǰ���ղ�����");

                    model.StepId = entity.StepId;
                    model.ToolingTypeId = entity.ToolingTypeId;
                    model.ToolingId = entity.ToolingId;

                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteRoutingToolingAsgmtById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.RoutingToolingAsgmt.Find(id);
                    if (model == null)
                        throw new BusinessException($"��ǰ����·�߲�����");

                    _DbContext.RoutingToolingAsgmt.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public RoutingToolingAsgmtDto GetRoutingToolingAsgmtById(int id)
        {
            try
            {
                var query = from a in _DbContext.RoutingToolingAsgmt.AsNoTracking()
                            where a.Id == id
                            select new RoutingToolingAsgmtDto
                            {
                                Id = a.Id,
                                StepId = a.StepId,
                                ToolingTypeId = a.ToolingTypeId,
                                ToolingId = a.ToolingId,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���ղ�����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<RoutingToolingAsgmtDto> GetRoutingToolingAsgmtList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.RoutingToolingAsgmt.AsNoTracking()
                            select new RoutingToolingAsgmtDto
                            {
                                Id = a.Id,
                                StepId = a.StepId,
                                ToolingTypeId = a.ToolingTypeId,
                                ToolingId = a.ToolingId,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveRoutingToolingAsgmt(int stepId, List<RoutingToolingAsgmtDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 根据StepId找到旧的记录
                    var oldRoutingToolingAsgmts = _DbContext.RoutingToolingAsgmt.Where(a => a.StepId == stepId).ToList();

                    //已旧明细为目标取得删除明细
                    foreach (var oldRoutingToolingAsgmt in oldRoutingToolingAsgmts)
                    {
                        if (!entities.Any(m => m.Id == oldRoutingToolingAsgmt.Id))
                        {
                            _DbContext.RoutingToolingAsgmt.Remove(oldRoutingToolingAsgmt);
                        }

                        _DbContext.SaveChanges();
                    }

                    foreach (var entity in entities)
                    {

                        var tooling = _DbContext.RoutingToolingAsgmt
                           .FirstOrDefault(a => a.Id == entity.Id);

                        if (tooling == null)
                        {
                            var model = new RoutingToolingAsgmt()
                            {
                                Id = 0,
                                StepId = entity.StepId,
                                ToolingTypeId = entity.ToolingTypeId,
                                ToolingId = entity.ToolingId,
                            };

                            _DbContext.RoutingToolingAsgmt.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            tooling.ToolingTypeId = entity.ToolingTypeId;
                            tooling.ToolingId = entity.ToolingId;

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

        #endregion

        #region WorkInstruction

        public void CreateWorkInstruction(WorkInstructionDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new WorkInstruction()
                    {
                        WiId = 0,
                        StepId = entity.StepId,
                        WiType = entity.WiType,
                        WiSn = entity.WiSn,
                        WiCode = entity.WiCode,
                        WiTitle = entity.WiTitle,
                        WiContent = entity.WiContent,
                        WiFilePath = entity.WiFilePath,
                        WiFileUrl = entity.WiFileUrl,
                        Memo = entity.Memo ?? "",
                    };

                    _DbContext.WorkInstruction.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateWorkInstruction(WorkInstructionDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.WorkInstruction
                        .FirstOrDefault(a => a.WiId == entity.WiId);

                    if (model == null)
                        throw new BusinessException($"��ǰ���ղ�����");

                    model.StepId = entity.StepId;
                    model.WiType = entity.WiType;
                    model.WiSn = entity.WiSn;
                    model.WiCode = entity.WiCode;
                    model.WiTitle = entity.WiTitle;
                    model.WiContent = entity.WiContent;
                    model.WiFilePath = entity.WiFilePath;
                    model.WiFileUrl = entity.WiFileUrl;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteWorkInstructionById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.WorkInstruction.Find(id);
                    if (model == null)
                        throw new BusinessException($"��ǰ����·�߲�����");

                    _DbContext.WorkInstruction.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public WorkInstructionDto GetWorkInstructionById(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkInstruction.AsNoTracking()
                            where a.WiId == id
                            select new WorkInstructionDto
                            {
                                WiId = a.WiId,
                                StepId = a.StepId,
                                WiType = a.WiType,
                                WiSn = a.WiSn,
                                WiCode = a.WiCode,
                                WiTitle = a.WiTitle,
                                WiContent = a.WiContent,
                                WiFilePath = a.WiFilePath,
                                WiFileUrl = a.WiFileUrl,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("���ղ�����");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<WorkInstructionDto> GetWorkInstructionList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkInstruction.AsNoTracking()
                            select new WorkInstructionDto
                            {
                                WiId = a.WiId,
                                StepId = a.StepId,
                                WiType = a.WiType,
                                WiSn = a.WiSn,
                                WiCode = a.WiCode,
                                WiTitle = a.WiTitle,
                                WiContent = a.WiContent,
                                WiFilePath = a.WiFilePath,
                                WiFileUrl = a.WiFileUrl,
                                Memo = a.Memo,
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveWorkInstruction(int stepId, List<WorkInstructionDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 根据StepId找到旧的记录
                    var oldWorkInstructions = _DbContext.WorkInstruction.Where(a => a.StepId == stepId).ToList();

                    //已旧明细为目标取得删除明细
                    foreach (var oldWorkInstruction in oldWorkInstructions)
                    {
                        if (!entities.Any(m => m.WiId == oldWorkInstruction.WiId))
                        {
                            _DbContext.WorkInstruction.Remove(oldWorkInstruction);
                        }

                        _DbContext.SaveChanges();
                    }

                    foreach (var entity in entities)
                    {

                        var wi = _DbContext.WorkInstruction
                           .FirstOrDefault(a => a.WiId == entity.WiId);

                        if (wi == null)
                        {
                            var model = new WorkInstruction()
                            {
                                WiId = 0,
                                StepId = entity.StepId,
                                WiType = entity.WiType,
                                WiSn = entity.WiSn,
                                WiCode = entity.WiCode,
                                WiTitle = entity.WiTitle,
                                WiContent = entity.WiContent,
                                WiFilePath = entity.WiFilePath,
                                WiFileUrl = entity.WiFileUrl,
                                Memo = entity.Memo ?? "",
                            };

                            _DbContext.WorkInstruction.Add(model);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            wi.WiType = entity.WiType;
                            wi.WiSn = entity.WiSn;
                            wi.WiCode = entity.WiCode;
                            wi.WiTitle = entity.WiTitle;
                            wi.WiContent = entity.WiContent;
                            wi.WiFilePath = entity.WiFilePath;
                            wi.WiFileUrl = entity.WiFileUrl;
                            wi.Memo = entity.Memo;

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

        #endregion

        #region TuningOrder

        //public void CreateEqTuningOrder(EqTuningOrderDto entity)
        //{
        //    try
        //    {
        //        using (var ts = _DbContext.Database.BeginTransaction())
        //        {
        //            // 存在性检查
        //            var eq = _DbContext.Eq.Find(entity.EqId);
        //            if (eq == null)
        //                throw new BusinessException("当前选择的设备不存在，请检查。");

        //            var model = new EqTuningOrder()
        //            {
        //                EqTuningOrderId = 0,
        //                OrderNo = entity.OrderNo,
        //                OrderDate = entity.OrderDate,
        //                EqId = entity.EqId,
        //                IsApproved = entity.IsApproved,
        //                OperateUserId = entity.OperateUserId,
        //                OperateDateTime = DateTime.Now,
        //                Memo = entity.Memo ?? "",
        //            };

        //            if (entity.ProductId != 0)
        //            {
        //                model.EqTuningProduct.Add(new EqTuningProduct()
        //                {
        //                    EqTuningProductId = 0,
        //                    EqTuningOrderId = model.EqTuningOrderId,
        //                    ProductId = entity.ProductId
        //                });
        //            }

        //            if (entity.ToolingId != 0)
        //            {
        //                model.EqTuningTooling.Add(new EqTuningTooling()
        //                {
        //                    EqTuningToolingId = 0,
        //                    EqTuningOrderId = model.EqTuningOrderId,
        //                    ToolingId = entity.ToolingId
        //                });
        //            }

        //            if (entity.EqTuningParamItem != null && entity.EqTuningParamItem.Count > 0)
        //            {
        //                foreach (var item in entity.EqTuningParamItem)
        //                {
        //                    model.EqTuningParamItem.Add(new EqTuningParamItem()
        //                    {
        //                        EqTuningParamItemId = 0,
        //                        EqTuningOrderId = model.EqTuningOrderId,
        //                        ParamId = item.ParamId,
        //                        ParamValue = item.ParamValue
        //                    });
        //                }
        //            }

        //            _DbContext.EqTuningOrder.Add(model);
        //            _DbContext.SaveChanges();

        //            if (entity.EqTuningOrderImage != null && entity.EqTuningOrderImage.Count > 0)
        //            {
        //                foreach (var item in entity.EqTuningOrderImage)
        //                {
        //                    if (!string.IsNullOrEmpty(item.ServerPath))
        //                    {
        //                        _DbContext.Attachment.Add(new Attachment()
        //                        {
        //                            AttachmentId = 0,
        //                            SourceType = "EqTuningOrder",
        //                            SourceId = model.EqTuningOrderId,
        //                            ServerPath = item.ServerPath,
        //                            FileType = Path.GetExtension(item.ServerPath),
        //                            FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
        //                            FileMD5 = "",
        //                            ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
        //                            UploadDateTime = DateTime.Now,
        //                            Memo = item.Memo ?? "",
        //                        });

        //                        _DbContext.SaveChanges();
        //                    }
        //                }
        //            }

        //            ts.Commit();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //public void UpdateEqTuningOrder(EqTuningOrderDto entity)
        //{
        //    try
        //    {
        //        using (var ts = _DbContext.Database.BeginTransaction())
        //        {
        //            var model = _DbContext.EqTuningOrder
        //                .Include(a => a.EqTuningProduct)
        //                .Include(a => a.EqTuningTooling)
        //                .Include(a => a.EqTuningParamItem)
        //                .FirstOrDefault(a => a.EqTuningOrderId == entity.EqTuningOrderId);
        //            if (model == null)
        //                throw new BusinessException("当前选择的设备调机记录不存在，请检查。");

        //            // 查询附件
        //            var attachments = _DbContext.Attachment.Where(p => p.SourceType == "EqTuningOrder" && p.SourceId == entity.EqTuningOrderId).ToList();

        //            model.OrderNo = entity.OrderNo;
        //            model.OrderDate = entity.OrderDate;
        //            model.EqId = entity.EqId;
        //            model.IsApproved = entity.IsApproved;
        //            model.OperateUserId = entity.OperateUserId;
        //            model.OperateDateTime = entity.OperateDateTime;
        //            model.Memo = entity.Memo;

        //            _DbContext.SaveChanges();

        //            if (entity.ProductId != 0)
        //            {
        //                // 不存在则新增
        //                if (model.EqTuningProduct == null || model.EqTuningProduct.Count <= 0)
        //                {
        //                    model.EqTuningProduct.Add(new EqTuningProduct()
        //                    {
        //                        EqTuningProductId = 0,
        //                        EqTuningOrderId = model.EqTuningOrderId,
        //                        ProductId = entity.ProductId
        //                    });

        //                    _DbContext.SaveChanges();
        //                }
        //                else
        //                {
        //                    var tool = model.EqTuningProduct.FirstOrDefault();
        //                    tool.ProductId = entity.ProductId;

        //                    _DbContext.SaveChanges();
        //                }
        //            }

        //            if (entity.ToolingId != 0)
        //            {
        //                // 不存在则新增
        //                if (model.EqTuningTooling == null || model.EqTuningTooling.Count <= 0)
        //                {
        //                    model.EqTuningTooling.Add(new EqTuningTooling()
        //                    {
        //                        EqTuningToolingId = 0,
        //                        EqTuningOrderId = model.EqTuningOrderId,
        //                        ToolingId = entity.ToolingId
        //                    });

        //                    _DbContext.SaveChanges();
        //                }
        //                else
        //                {
        //                    var tooling = model.EqTuningTooling.FirstOrDefault();
        //                    tooling.ToolingId = entity.ToolingId;

        //                    _DbContext.SaveChanges();
        //                }
        //            }

        //            foreach (var itemOld in model.EqTuningParamItem)
        //            {
        //                if (!entity.EqTuningParamItem.Any(m => m.EqTuningParamItemId == itemOld.EqTuningParamItemId))
        //                {
        //                    _DbContext.EqTuningParamItem.Remove(itemOld);
        //                }
        //            }
        //            _DbContext.SaveChanges();

        //            if (entity.EqTuningParamItem != null && entity.EqTuningParamItem.Count > 0)
        //            {
        //                foreach (var item in entity.EqTuningParamItem)
        //                {
        //                    var paramItem = model.EqTuningParamItem.FirstOrDefault(m => m.EqTuningParamItemId == item.EqTuningParamItemId);
        //                    if (paramItem == null)
        //                    {
        //                        var paramItemModel = new EqTuningParamItem()
        //                        {
        //                            EqTuningParamItemId = 0,
        //                            EqTuningOrderId = model.EqTuningOrderId,
        //                            ParamId = item.ParamId,
        //                            ParamValue = item.ParamValue
        //                        };
        //                        model.EqTuningParamItem.Add(paramItemModel);
        //                        _DbContext.SaveChanges();
        //                    }
        //                    else
        //                    {
        //                        paramItem.ParamId = item.ParamId;
        //                        paramItem.ParamValue = item.ParamValue;
        //                        _DbContext.SaveChanges();
        //                    }
        //                }
        //            }

        //            foreach (var itemOld in attachments)
        //            {
        //                if (!entity.EqTuningOrderImage.Any(m => m.FileName == itemOld.FileName))
        //                {
        //                    _DbContext.Attachment.Remove(itemOld);
        //                }
        //            }
        //            _DbContext.SaveChanges();

        //            if (entity.EqTuningOrderImage != null && entity.EqTuningOrderImage.Count > 0)
        //            {
        //                foreach (var item in entity.EqTuningOrderImage)
        //                {
        //                    var image = attachments.FirstOrDefault(m => m.FileName == item.FileName);
        //                    if (image == null)
        //                    {
        //                        if (!string.IsNullOrEmpty(item.ServerPath))
        //                        {
        //                            _DbContext.Attachment.Add(new Attachment()
        //                            {
        //                                AttachmentId = 0,
        //                                SourceType = "EqTuningOrder",
        //                                SourceId = model.EqTuningOrderId,
        //                                ServerPath = item.ServerPath,
        //                                FileType = Path.GetExtension(item.ServerPath),
        //                                FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
        //                                FileMD5 = "",
        //                                ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
        //                                UploadDateTime = DateTime.Now,
        //                                Memo = item.Memo ?? "",
        //                            });

        //                            _DbContext.SaveChanges();
        //                        }
        //                    }
        //                    else
        //                    {
        //                        image.ServerPath = item.ServerPath;
        //                        image.FileType = Path.GetExtension(item.ServerPath);
        //                        image.FileName = Path.GetFileNameWithoutExtension(item.ServerPath);
        //                        image.ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath);
        //                        image.UploadDateTime = DateTime.Now;
        //                        image.Memo = item.Memo;

        //                        _DbContext.SaveChanges();
        //                    }
        //                }
        //            }

        //            ts.Commit();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //public void DeleteEqTuningOrderByID(int id)
        //{
        //    try
        //    {
        //        using (var ts = _DbContext.Database.BeginTransaction())
        //        {
        //            var model = _DbContext.EqTuningOrder.Find(id);
        //            if (model == null)
        //                throw new BusinessException("�设备不存在������¼������");

        //            _DbContext.EqTuningProduct.RemoveRange(_DbContext.EqTuningProduct.Where(a => a.EqTuningOrderId == model.EqTuningOrderId));
        //            _DbContext.SaveChanges();

        //            _DbContext.EqTuningTooling.RemoveRange(_DbContext.EqTuningTooling.Where(a => a.EqTuningOrderId == model.EqTuningOrderId));
        //            _DbContext.SaveChanges();

        //            _DbContext.EqTuningParamItem.RemoveRange(_DbContext.EqTuningParamItem.Where(a => a.EqTuningOrderId == model.EqTuningOrderId));
        //            _DbContext.SaveChanges();

        //            _DbContext.Attachment.RemoveRange(_DbContext.Attachment.Where(a => a.SourceType == "EqTuningOrder" && a.SourceId == model.EqTuningOrderId));
        //            _DbContext.SaveChanges();

        //            _DbContext.EqTuningOrder.Remove(model);
        //            _DbContext.SaveChanges();

        //            ts.Commit();
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //public EqTuningOrderDto GetEqTuningOrderByID(int id)
        //{
        //    try
        //    {
        //        var query = from a in _DbContext.EqTuningOrder.AsNoTracking()
        //                    join b in _DbContext.Eq.AsNoTracking() on a.EqId equals b.EqId
        //                    join c in _DbContext.EqToDe.AsNoTracking() on a.EqId equals c.EqId
        //                    join d in _DbContext.DigitalEntity.AsNoTracking() on c.DigitalEntityId equals d.DigitalEntityId
        //                    join e in _DbContext.DigitalEntityType.AsNoTracking() on d.DigitalEntityTypeId equals e.DigitalEntityTypeId
        //                    join f in _DbContext.User.AsNoTracking() on a.OperateUserId equals f.UserId into fTemp
        //                    from fs in fTemp.DefaultIfEmpty()
        //                    join g in _DbContext.EqTuningProduct.AsNoTracking() on a.EqTuningOrderId equals g.EqTuningOrderId into gTemp
        //                    from gs in gTemp.DefaultIfEmpty()
        //                    join h in _DbContext.Inventory.AsNoTracking() on gs.ProductId equals h.InventoryId into hTemp
        //                    from hs in hTemp.DefaultIfEmpty()
        //                    join j in _DbContext.EqTuningTooling.AsNoTracking() on a.EqTuningOrderId equals j.EqTuningOrderId into jTemp
        //                    from js in jTemp.DefaultIfEmpty()
        //                    join k in _DbContext.Tooling.AsNoTracking() on js.ToolingId equals k.ToolingId into kTemp
        //                    from ks in kTemp.DefaultIfEmpty()
        //                    where a.EqTuningOrderId == id
        //                    select new EqTuningOrderDto
        //                    {
        //                        EqTuningOrderId = a.EqTuningOrderId,
        //                        OrderNo = a.OrderNo,
        //                        OrderDate = a.OrderDate,
        //                        EqId = a.EqId,
        //                        DigitalEntityId = c.DigitalEntityId,
        //                        DigitalEntityTypeId = d.DigitalEntityTypeId,
        //                        DigitalEntityTypeCode = e.DigitalEntityTypeCode,
        //                        DigitalEntityTypeName = e.DigitalEntityTypeName,
        //                        DigitalEntityTypeIcon = e.DigitalEntityTypeIcon,
        //                        EqCode = b.EqCode,
        //                        EqName = b.EqName,
        //                        EqSpec = b.EqSpec,
        //                        IsApproved = a.IsApproved,
        //                        OperateUserId = a.OperateUserId,
        //                        OperateUserCode = fs.UserCode,
        //                        OperateUserName = fs.UserName,
        //                        OperateDateTime = a.OperateDateTime,
        //                        Memo = a.Memo,
        //                        ProductId = gs.ProductId,
        //                        ProductCode = hs.InventoryCode,
        //                        ProductName = hs.InventoryName,
        //                        ToolingId = js.ToolingId,
        //                        ToolingCode = ks.ToolingCode,
        //                        ToolingName = ks.ToolingName,
        //                        EqTuningParamItem = (from ca in _DbContext.EqTuningParamItem.AsNoTracking()
        //                                             join cb in _DbContext.Param.AsNoTracking() on ca.ParamId equals cb.ParamId
        //                                             where ca.EqTuningOrderId == a.EqTuningOrderId
        //                                             select new EqTuningParamItemDto
        //                                             {
        //                                                 EqTuningParamItemId = ca.EqTuningParamItemId,
        //                                                 EqTuningOrderId = ca.EqTuningOrderId,
        //                                                 ParamId = ca.ParamId,
        //                                                 ParamCode = cb.ParamCode,
        //                                                 ParamName = cb.ParamName,
        //                                                 ParamValue = ca.ParamValue
        //                                             }).ToList(),
        //                        EqTuningOrderImage = (from da in _DbContext.Attachment.AsNoTracking()
        //                                              where da.SourceType == "EqTuningOrder" && da.SourceId == a.EqTuningOrderId
        //                                              select new AttachmentDto
        //                                              {
        //                                                  AttachmentId = da.AttachmentId,
        //                                                  FileMD5 = da.FileMD5,
        //                                                  FileName = da.FileName,
        //                                                  FileType = da.FileType,
        //                                                  Memo = da.Memo,
        //                                                  ServerFileName = da.ServerFileName,
        //                                                  ServerPath = da.ServerPath,
        //                                                  SourceId = da.SourceId,
        //                                                  SourceType = da.SourceType,
        //                                                  UploadDateTime = da.UploadDateTime
        //                                              }).ToList(),
        //                    };

        //        var model = query.FirstOrDefault();
        //        if (model == null)
        //            throw new BusinessException("�设备不存在������¼������");

        //        return model;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        //public QueryResult<EqTuningOrderDto> GetEqTuningOrderList(QueryCondition queryCondition)
        //{
        //    try
        //    {
        //        var query = from a in _DbContext.EqTuningOrder.AsNoTracking()
        //                    join b in _DbContext.Eq.AsNoTracking() on a.EqId equals b.EqId
        //                    join c in _DbContext.User.AsNoTracking() on a.OperateUserId equals c.UserId into cTemp
        //                    from cs in cTemp.DefaultIfEmpty()
        //                    join d in _DbContext.EqTuningProduct.AsNoTracking() on a.EqTuningOrderId equals d.EqTuningOrderId into dTemp
        //                    from ds in dTemp.DefaultIfEmpty()
        //                    join e in _DbContext.Inventory.AsNoTracking() on ds.ProductId equals e.InventoryId into eTemp
        //                    from es in eTemp.DefaultIfEmpty()
        //                    join f in _DbContext.EqTuningTooling.AsNoTracking() on a.EqTuningOrderId equals f.EqTuningOrderId into fTemp
        //                    from fs in fTemp.DefaultIfEmpty()
        //                    join g in _DbContext.Tooling.AsNoTracking() on fs.ToolingId equals g.ToolingId into gTemp
        //                    from gs in gTemp.DefaultIfEmpty()
        //                    select new EqTuningOrderDto
        //                    {
        //                        EqTuningOrderId = a.EqTuningOrderId,
        //                        OrderNo = a.OrderNo,
        //                        OrderDate = a.OrderDate,
        //                        EqId = a.EqId,
        //                        EqCode = b.EqCode,
        //                        EqName = b.EqName,
        //                        EqSpec = b.EqSpec,
        //                        IsApproved = a.IsApproved,
        //                        OperateUserId = a.OperateUserId,
        //                        OperateUserCode = cs.UserCode,
        //                        OperateUserName = cs.UserName,
        //                        OperateDateTime = a.OperateDateTime,
        //                        Memo = a.Memo,
        //                        ProductId = ds.ProductId,
        //                        ProductCode = es.InventoryCode,
        //                        ProductName = es.InventoryName,
        //                        ToolingId = fs.ToolingId,
        //                        ToolingCode = gs.ToolingCode,
        //                        ToolingName = gs.ToolingName,
        //                    };

        //        return query.ToQueryResultByCondition(queryCondition);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        #endregion
    }
}
