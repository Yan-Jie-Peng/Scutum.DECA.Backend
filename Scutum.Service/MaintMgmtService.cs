using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class MaintMgmtService : IMaintMgmtService
    {
        private const string SystemUserCode = "admin";
        private const string SystemGeneratedMemo = "系统定时生成";
        private const string AttachmentSourceEqInspOrder = "EqInspOrder";
        private const string AttachmentSourceEqMaintOrder = "EqMaintOrder";
        private const string AttachmentSourceEqRepairReq = "EqRepairReq";
        private const string AttachmentSourceEqRepairOrder = "EqRepairOrder";

        private readonly ScutumContext _DbContext;
        private readonly IHttpContextAccessor _HttpContext;
        private readonly ISystemMgmtService _SystemMgmtService;
        private readonly ILogger<MaintMgmtService> _Logger;

        public MaintMgmtService(ScutumContext context, IHttpContextAccessor httpContext, ISystemMgmtService systemMgmtService, ILogger<MaintMgmtService> logger)
        {
            _DbContext = context;
            _HttpContext = httpContext;
            _SystemMgmtService = systemMgmtService;
            _Logger = logger;
        }

        private void EnsureOpUserExists(int userId)
        {
            if (userId <= 0) throw new BusinessException("操作人不能为空，请检查。");
            if (!_DbContext.User.Any(x => x.UserId == userId))
                throw new BusinessException("操作人不存在，请检查。");
        }

        private static EqInspDetailDto ToEqInspDetailDto(EqInspDetail detail)
        {
            var item = detail.EqInspItem;
            return new EqInspDetailDto
            {
                EqInspDetailId = detail.EqInspDetailId,
                EqInspOrderId = detail.EqInspOrderId,
                EqInspItemId = detail.EqInspItemId,
                EqInspItemSn = item?.EqInspItemSn ?? 0,
                EqInspItemName = item?.EqInspItemName,
                ValueType = item?.ValueType ?? 0,
                ValuePrecision = item?.ValuePrecision ?? 0,
                NominalValue = item?.NominalValue,
                LslValue = item?.LslValue,
                UslValue = item?.UslValue,
                IsRequired = item?.IsRequired ?? false,
                EqInspValue = detail.EqInspValue,
                EqInspResult = detail.EqInspResult,
                Remark = detail.Remark
            };
        }

        #region 枚举

        public List<Core.EnumEntry<Core.EqSpecStatus, int>> GetEqSpecStatusList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.EqSpecStatus, int>();

        public List<Core.EnumEntry<Core.EqInspOrderStatus, int>> GetEqInspOrderStatusList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.EqInspOrderStatus, int>();

        public List<Core.EnumEntry<Core.EqMaintOrderStatus, int>> GetEqMaintOrderStatusList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.EqMaintOrderStatus, int>();

        public List<Core.EnumEntry<Core.EqRepairReqStatus, int>> GetEqRepairReqStatusList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.EqRepairReqStatus, int>();

        public List<Core.EnumEntry<Core.EqRepairOrderStatus, int>> GetEqRepairOrderStatusList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.EqRepairOrderStatus, int>();

        public List<Core.EnumEntry<Core.EqMaintCycleType, int>> GetEqMaintCycleTypeList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.EqMaintCycleType, int>();

        //public List<Core.EnumEntry<Core.InspItemType, int>> GetInspItemTypeList() =>
        //    Core.EnumHelper.ConvertEnumToEntryList<Core.InspItemType, int>();

        public List<Core.EnumEntry<Core.InspValueType, int>> GetInspValueTypeList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.InspValueType, int>();

        public List<Core.EnumEntry<Core.DefectSeverity, int>> GetDefectSeverityList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.DefectSeverity, int>();

        #endregion

        #region EqClass

        public void CreateEqClass(EqClassDto entity)
        {
            try
            {
                if (_DbContext.EqClass.Any(a => a.EqClassCode == entity.EqClassCode))
                    throw new BusinessException("编码已存在.");

                var model = new EqClass()
                {
                    EqClassId = 0,
                    EqClassCode = entity.EqClassCode,
                    EqClassName = entity.EqClassName,
                    ParentId = entity.ParentId,
                    Memo = entity.Memo ?? "",
                };

                _DbContext.EqClass.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEqClass(EqClassDto entity)
        {
            try
            {
                var model = _DbContext.EqClass.Find(entity.EqClassId);
                if (model == null)
                    throw new BusinessException("未找到记录.");

                if (_DbContext.EqClass.Any(a => a.EqClassCode == entity.EqClassCode && a.EqClassId != entity.EqClassId))
                    throw new BusinessException("编码已存在.");

                model.EqClassCode = entity.EqClassCode;
                model.EqClassName = entity.EqClassName;
                model.ParentId = entity.ParentId;
                model.Memo = entity.Memo;

                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteEqClassByID(int id)
        {
            try
            {
                var entity = _DbContext.EqClass.Find(id);
                if (entity == null)
                    throw new BusinessException("未找到记录.");

                if (_DbContext.Eq.Any(m => m.EqClassId == id))
                    throw new BusinessException("设备分类下存在设备信息，不允许删除");

                if (_DbContext.EqInspSpec.Any(m => m.EqClassId == id))
                    throw new BusinessException("该设备分类已创建点检规程，不允许删除");

                if (_DbContext.EqMaintSpec.Any(m => m.EqClassId == id))
                    throw new BusinessException("该设备分类已创建保养规程，不允许删除");

                _DbContext.EqClass.Remove(entity);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqClassDto GetEqClassByID(int id)
        {
            try
            {
                var query = from a in _DbContext.EqClass.AsNoTracking()
                            where a.EqClassId == id
                            select new EqClassDto
                            {
                                EqClassId = a.EqClassId,
                                EqClassCode = a.EqClassCode,
                                EqClassName = a.EqClassName,
                                ParentId = a.ParentId,
                                Memo = a.Memo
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

        public QueryResult<EqClassDto> GetEqClassList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.EqClass.AsNoTracking()
                            select new EqClassDto
                            {
                                EqClassId = a.EqClassId,
                                EqClassCode = a.EqClassCode,
                                EqClassName = a.EqClassName,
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

        #region Eq

        public List<Core.EnumEntry<Core.EqStatus, int>> GetEqStatusList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.EqStatus, int>();
            }
            catch
            {
                throw;
            }
        }

        #endregion

        #region EqFailure

        public void CreateEqFailure(EqFailureDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("故障代码数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.EqFailureCode)) throw new BusinessException("故障代码编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.EqFailureName)) throw new BusinessException("故障代码名称不能为空");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("未找到记录.");
                if (_DbContext.EqFailure.Any(x => x.EqFailureCode == entity.EqFailureCode))
                    throw new BusinessException("编码已存在.");

                var model = new EqFailure
                {
                    EqClassId = entity.EqClassId,
                    EqFailureCode = entity.EqFailureCode,
                    EqFailureName = entity.EqFailureName,
                    EqFailureSeverity = entity.EqFailureSeverity > 0 ? entity.EqFailureSeverity : (int)DefectSeverity.Major,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.EqFailure.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEqFailure(EqFailureDto entity)
        {
            try
            {
                if (entity == null || entity.EqFailureId <= 0) throw new BusinessException("数据无效");
                var model = _DbContext.EqFailure.Find(entity.EqFailureId);
                if (model == null) throw new BusinessException("未找到记录.");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("未找到记录.");
                if (_DbContext.EqFailure.Any(x => x.EqFailureCode == entity.EqFailureCode && x.EqFailureId != entity.EqFailureId))
                    throw new BusinessException("编码已存在.");

                model.EqClassId = entity.EqClassId;
                model.EqFailureCode = entity.EqFailureCode;
                model.EqFailureName = entity.EqFailureName;
                model.EqFailureSeverity = entity.EqFailureSeverity > 0 ? entity.EqFailureSeverity : model.EqFailureSeverity;
                model.Memo = entity.Memo ?? "";
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteEqFailureById(int id)
        {
            try
            {
                var model = _DbContext.EqFailure.Find(id);
                if (model == null) throw new BusinessException("未找到记录.");
                if (_DbContext.EqRepairReq.Any(x => x.EqFailureId == id))
                    throw new BusinessException("故障代码已被维修申请引用，不能删除.");
                _DbContext.EqFailure.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqFailureDto GetEqFailureById(int id)
        {
            var query = from a in _DbContext.EqFailure.AsNoTracking()
                        join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId
                        where a.EqFailureId == id
                        select new EqFailureDto
                        {
                            EqFailureId = a.EqFailureId,
                            EqClassId = a.EqClassId,
                            EqClassCode = c.EqClassCode,
                            EqClassName = c.EqClassName,
                            EqFailureCode = a.EqFailureCode,
                            EqFailureName = a.EqFailureName,
                            EqFailureSeverity = a.EqFailureSeverity,
                            Memo = a.Memo
                        };
            return query.FirstOrDefault();
        }

        public QueryResult<EqFailureDto> GetEqFailureList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqFailure.AsNoTracking()
                        join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId
                        select new EqFailureDto
                        {
                            EqFailureId = a.EqFailureId,
                            EqClassId = a.EqClassId,
                            EqClassCode = c.EqClassCode,
                            EqClassName = c.EqClassName,
                            EqFailureCode = a.EqFailureCode,
                            EqFailureName = a.EqFailureName,
                            EqFailureSeverity = a.EqFailureSeverity,
                            Memo = a.Memo
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        #endregion

        #region EqInspSpec

        public int CreateEqInspSpec(EqInspSpecDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("点检规程数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.EqInspSpecCode)) throw new BusinessException("规程编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.EqInspSpecName)) throw new BusinessException("规程名称不能为空");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("未找到记录.");
                EnsureOpUserExists(entity.DesignedBy);

                var version = entity.EqInspSpecVersion ?? "";
                if (_DbContext.EqInspSpec.Any(x => x.EqInspSpecCode == entity.EqInspSpecCode && x.EqInspSpecVersion == version))
                    throw new BusinessException("编码已存在.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = new EqInspSpec
                    {
                        EqClassId = entity.EqClassId,
                        EqInspSpecCode = entity.EqInspSpecCode,
                        EqInspSpecName = entity.EqInspSpecName,
                        EqInspSpecVersion = version,
                        InspCycleType = entity.InspCycleType,
                        CycleValue = entity.CycleValue ?? "",
                        EqInspSpecStatus = (int)EqSpecStatus.Design,
                        DesignedAt = DateTime.Now,
                        DesignedBy = entity.DesignedBy,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqInspSpec.Add(spec);
                    _DbContext.SaveChanges();

                    if (entity.EqInspItem != null)
                    {
                        foreach (var item in entity.EqInspItem)
                        {
                            if (item == null) continue;
                            _DbContext.EqInspItem.Add(new EqInspItem
                            {
                                EqInspSpecId = spec.EqInspSpecId,
                                EqInspItemSn = item.EqInspItemSn,
                                EqInspItemName = item.EqInspItemName ?? "",
                                ValueType = item.ValueType > 0 ? item.ValueType : (int)InspValueType.String,
                                ValuePrecision = item.ValuePrecision,
                                NominalValue = item.NominalValue ?? "",
                                LslValue = item.LslValue ?? "",
                                UslValue = item.UslValue ?? "",
                                InspMethodDesc = item.InspMethodDesc ?? "",
                                IsRequired = item.IsRequired,
                                Memo = item.Memo ?? ""
                            });
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return spec.EqInspSpecId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEqInspSpec(EqInspSpecDto entity)
        {
            try
            {
                if (entity == null || entity.EqInspSpecId <= 0) throw new BusinessException("数据无效");
                var spec = _DbContext.EqInspSpec.Include(x => x.EqInspItem)
                    .FirstOrDefault(x => x.EqInspSpecId == entity.EqInspSpecId);
                if (spec == null) throw new BusinessException("未找到记录.");
                if (spec.EqInspSpecStatus != (int)EqSpecStatus.Design)
                    throw new BusinessException("只有设计状态的点检规程才能修改.");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("未找到记录.");

                var version = entity.EqInspSpecVersion ?? spec.EqInspSpecVersion;
                if (_DbContext.EqInspSpec.Any(x => x.EqInspSpecCode == entity.EqInspSpecCode && x.EqInspSpecVersion == version && x.EqInspSpecId != entity.EqInspSpecId))
                    throw new BusinessException("编码已存在.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    spec.EqClassId = entity.EqClassId;
                    spec.EqInspSpecCode = entity.EqInspSpecCode;
                    spec.EqInspSpecName = entity.EqInspSpecName;
                    spec.EqInspSpecVersion = version;
                    spec.InspCycleType = entity.InspCycleType;
                    spec.CycleValue = entity.CycleValue ?? "";
                    spec.Memo = entity.Memo ?? "";

                    foreach (var old in spec.EqInspItem.ToList())
                    {
                        if (entity.EqInspItem == null || !entity.EqInspItem.Any(x => x.EqInspItemId == old.EqInspItemId && old.EqInspItemId > 0))
                            _DbContext.EqInspItem.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    if (entity.EqInspItem != null)
                    {
                        foreach (var item in entity.EqInspItem)
                        {
                            if (item == null) continue;
                            var existing = item.EqInspItemId > 0
                                ? spec.EqInspItem.FirstOrDefault(x => x.EqInspItemId == item.EqInspItemId)
                                : null;
                            if (existing == null)
                            {
                                _DbContext.EqInspItem.Add(new EqInspItem
                                {
                                    EqInspSpecId = spec.EqInspSpecId,
                                    EqInspItemSn = item.EqInspItemSn,
                                    EqInspItemName = item.EqInspItemName ?? "",
                                    ValueType = item.ValueType > 0 ? item.ValueType : (int)InspValueType.String,
                                    ValuePrecision = item.ValuePrecision,
                                    NominalValue = item.NominalValue ?? "",
                                    LslValue = item.LslValue ?? "",
                                    UslValue = item.UslValue ?? "",
                                    InspMethodDesc = item.InspMethodDesc ?? "",
                                    IsRequired = item.IsRequired,
                                    Memo = item.Memo ?? ""
                                });
                            }
                            else
                            {
                                existing.EqInspItemSn = item.EqInspItemSn;
                                existing.EqInspItemName = item.EqInspItemName ?? "";
                                existing.ValueType = item.ValueType > 0 ? item.ValueType : existing.ValueType;
                                existing.ValuePrecision = item.ValuePrecision;
                                existing.NominalValue = item.NominalValue ?? "";
                                existing.LslValue = item.LslValue ?? "";
                                existing.UslValue = item.UslValue ?? "";
                                existing.InspMethodDesc = item.InspMethodDesc ?? "";
                                existing.IsRequired = item.IsRequired;
                                existing.Memo = item.Memo ?? "";
                            }
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteEqInspSpecById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqInspSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqInspSpecStatus != (int)EqSpecStatus.Design)
                        throw new BusinessException("不在建立状态，不能删除.");
                    if (_DbContext.EqInspOrder.Any(x => x.EqInspSpecId == id))
                        throw new BusinessException("点检规程已被点检单引用，不能删除.");

                    _DbContext.EqInspItem.RemoveRange(_DbContext.EqInspItem.Where(x => x.EqInspSpecId == id));
                    _DbContext.EqInspSpec.Remove(spec);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqInspSpecDto GetEqInspSpecById(int id)
        {
            var dto = (from a in _DbContext.EqInspSpec.AsNoTracking()
                       join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId
                       join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                       from du in duTemp.DefaultIfEmpty()
                       join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                       from ru in ruTemp.DefaultIfEmpty()
                       join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                       from rlu in rluTemp.DefaultIfEmpty()
                       join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                       from ou in ouTemp.DefaultIfEmpty()
                       where a.EqInspSpecId == id
                       select new EqInspSpecDto
                       {
                           EqInspSpecId = a.EqInspSpecId,
                           EqClassParentId = c.ParentId,
                           EqClassId = a.EqClassId,
                           EqClassCode = c.EqClassCode,
                           EqClassName = c.EqClassName,
                           EqInspSpecCode = a.EqInspSpecCode,
                           EqInspSpecName = a.EqInspSpecName,
                           EqInspSpecVersion = a.EqInspSpecVersion,
                           InspCycleType = a.InspCycleType,
                           CycleValue = a.CycleValue,
                           EqInspSpecStatus = a.EqInspSpecStatus,
                           Memo = a.Memo,
                           DesignedBy = a.DesignedBy,
                           DesignedAt = a.DesignedAt,
                           DesignedByName = du != null ? du.UserName : null,
                           ReviewedBy = a.ReviewedBy,
                           ReviewedAt = a.ReviewedAt,
                           ReviewedByName = ru != null ? ru.UserName : null,
                           ReleasedBy = a.ReleasedBy,
                           ReleasedAt = a.ReleasedAt,
                           ReleasedByName = rlu != null ? rlu.UserName : null,
                           ObsoletedBy = a.ObsoletedBy,
                           ObsoletedAt = a.ObsoletedAt,
                           ObsoletedByName = ou != null ? ou.UserName : null,
                       }).FirstOrDefault();
            if (dto == null) return null;

            dto.EqInspItem = _DbContext.EqInspItem.AsNoTracking()
                .Where(x => x.EqInspSpecId == id)
                .OrderBy(x => x.EqInspItemSn)
                .Select(x => new EqInspItemDto
                {
                    EqInspItemId = x.EqInspItemId,
                    EqInspSpecId = x.EqInspSpecId,
                    EqInspItemSn = x.EqInspItemSn,
                    EqInspItemName = x.EqInspItemName,
                    ValueType = x.ValueType,
                    ValuePrecision = x.ValuePrecision,
                    NominalValue = x.NominalValue,
                    LslValue = x.LslValue,
                    UslValue = x.UslValue,
                    InspMethodDesc = x.InspMethodDesc,
                    IsRequired = x.IsRequired,
                    Memo = x.Memo
                }).ToList();
            return dto;
        }

        public QueryResult<EqInspSpecDto> GetEqInspSpecList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqInspSpec.AsNoTracking()
                        join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId
                        join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                        from du in duTemp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                        from ru in ruTemp.DefaultIfEmpty()
                        join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                        from rlu in rluTemp.DefaultIfEmpty()
                        join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                        from ou in ouTemp.DefaultIfEmpty()
                        select new EqInspSpecDto
                        {
                            EqInspSpecId = a.EqInspSpecId,
                            EqClassParentId = c.ParentId,
                            EqClassId = a.EqClassId,
                            EqClassCode = c.EqClassCode,
                            EqClassName = c.EqClassName,
                            EqInspSpecCode = a.EqInspSpecCode,
                            EqInspSpecName = a.EqInspSpecName,
                            EqInspSpecVersion = a.EqInspSpecVersion,
                            InspCycleType = a.InspCycleType,
                            CycleValue = a.CycleValue,
                            EqInspSpecStatus = a.EqInspSpecStatus,
                            Memo = a.Memo,
                            DesignedBy = a.DesignedBy,
                            DesignedAt = a.DesignedAt,
                            DesignedByName = du != null ? du.UserName : null,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedAt = a.ReviewedAt,
                            ReviewedByName = ru != null ? ru.UserName : null,
                            ReleasedBy = a.ReleasedBy,
                            ReleasedAt = a.ReleasedAt,
                            ReleasedByName = rlu != null ? rlu.UserName : null,
                            ObsoletedBy = a.ObsoletedBy,
                            ObsoletedAt = a.ObsoletedAt,
                            ObsoletedByName = ou != null ? ou.UserName : null
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void ReviewEqInspSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqInspSpec.Include(x => x.EqInspItem).FirstOrDefault(x => x.EqInspSpecId == id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqInspSpecStatus != (int)EqSpecStatus.Design)
                        throw new BusinessException("只有设计状态的点检规程才能审核");
                    if (!spec.EqInspItem.Any())
                        throw new BusinessException("点检规程未维护检验项目，不能审核");

                    spec.EqInspSpecStatus = (int)EqSpecStatus.Review;
                    spec.ReviewedAt = DateTime.Now;
                    spec.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnReviewEqInspSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqInspSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqInspSpecStatus != (int)EqSpecStatus.Review)
                        throw new BusinessException("只有审核状态的点检规程才允许撤审");

                    spec.EqInspSpecStatus = (int)EqSpecStatus.Design;
                    spec.ReviewedAt = null;
                    spec.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ReleaseEqInspSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqInspSpec.Include(x => x.EqInspItem).FirstOrDefault(x => x.EqInspSpecId == id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqInspSpecStatus != (int)EqSpecStatus.Design)
                        throw new BusinessException("只有设计状态的点检规程才能发布");
                    if (!spec.EqInspItem.Any())
                        throw new BusinessException("点检规程未维护检验项目，不能发布");

                    spec.EqInspSpecStatus = (int)EqSpecStatus.Release;
                    spec.ReleasedAt = DateTime.Now;
                    spec.ReleasedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnReleaseEqInspSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqInspSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqInspSpecStatus != (int)EqSpecStatus.Release)
                        throw new BusinessException("只有发布状态的点检规程才允许取消发布");
                    if (_DbContext.EqInspOrder.Any(x => x.EqInspSpecId == id))
                        throw new BusinessException("点检规程已被点检单引用，不能取消发布");

                    spec.EqInspSpecStatus = (int)EqSpecStatus.Design;
                    spec.ReleasedAt = null;
                    spec.ReleasedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ObsoleteEqInspSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqInspSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqInspSpecStatus != (int)EqSpecStatus.Release)
                        throw new BusinessException("只有发布状态的点检规程才能废止");

                    spec.EqInspSpecStatus = (int)EqSpecStatus.Obsolete;
                    spec.ObsoletedAt = DateTime.Now;
                    spec.ObsoletedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region EqMaintSpec

        public int CreateEqMaintSpec(EqMaintSpecDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("保养规程数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.EqMaintSpecCode)) throw new BusinessException("规程编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.EqMaintSpecName)) throw new BusinessException("规程名称不能为空");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("未找到设备组.");
                EnsureOpUserExists(entity.DesignedBy);

                var version = entity.EqMaintSpecVersion ?? "";
                if (_DbContext.EqMaintSpec.Any(x => x.EqMaintSpecCode == entity.EqMaintSpecCode && x.EqMaintSpecVersion == version))
                    throw new BusinessException("编码已存在.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = new EqMaintSpec
                    {
                        EqClassId = entity.EqClassId,
                        EqMaintSpecCode = entity.EqMaintSpecCode,
                        EqMaintSpecName = entity.EqMaintSpecName,
                        EqMaintSpecVersion = version,
                        MaintCycleType = entity.MaintCycleType,
                        CycleValue = entity.CycleValue ?? "",
                        EqMaintSpecStatus = (int)EqSpecStatus.Design,
                        DesignedAt = DateTime.Now,
                        DesignedBy = entity.DesignedBy,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqMaintSpec.Add(spec);
                    _DbContext.SaveChanges();

                    if (entity.EqMaintItem != null)
                    {
                        foreach (var item in entity.EqMaintItem)
                        {
                            if (item == null) continue;
                            _DbContext.EqMaintItem.Add(new EqMaintItem
                            {
                                EqMaintSpecId = spec.EqMaintSpecId,
                                EqMaintItemSn = item.EqMaintItemSn,
                                EqMaintItemName = item.EqMaintItemName ?? "",
                                MaintStandard = item.MaintStandard ?? "",
                                EstHours = item.EstHours,
                                ToolMaterialDesc = item.ToolMaterialDesc ?? "",
                                Memo = item.Memo ?? ""
                            });
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return spec.EqMaintSpecId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEqMaintSpec(EqMaintSpecDto entity)
        {
            try
            {
                if (entity == null || entity.EqMaintSpecId <= 0) throw new BusinessException("数据无效");
                var spec = _DbContext.EqMaintSpec.Include(x => x.EqMaintItem)
                    .FirstOrDefault(x => x.EqMaintSpecId == entity.EqMaintSpecId);
                if (spec == null) throw new BusinessException("未找到记录.");
                if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Design)
                    throw new BusinessException("只有设计状态的保养规程才能修改.");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("未找到设备组.");

                var version = entity.EqMaintSpecVersion ?? spec.EqMaintSpecVersion;
                if (_DbContext.EqMaintSpec.Any(x => x.EqMaintSpecCode == entity.EqMaintSpecCode && x.EqMaintSpecVersion == version && x.EqMaintSpecId != entity.EqMaintSpecId))
                    throw new BusinessException("编码已存在.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    spec.EqClassId = entity.EqClassId;
                    spec.EqMaintSpecCode = entity.EqMaintSpecCode;
                    spec.EqMaintSpecName = entity.EqMaintSpecName;
                    spec.EqMaintSpecVersion = version;
                    spec.MaintCycleType = entity.MaintCycleType;
                    spec.CycleValue = entity.CycleValue ?? "";
                    spec.Memo = entity.Memo ?? "";

                    foreach (var old in spec.EqMaintItem.ToList())
                    {
                        if (entity.EqMaintItem == null || !entity.EqMaintItem.Any(x => x.EqMaintItemId == old.EqMaintItemId && old.EqMaintItemId > 0))
                            _DbContext.EqMaintItem.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    if (entity.EqMaintItem != null)
                    {
                        foreach (var item in entity.EqMaintItem)
                        {
                            if (item == null) continue;
                            var existing = item.EqMaintItemId > 0
                                ? spec.EqMaintItem.FirstOrDefault(x => x.EqMaintItemId == item.EqMaintItemId)
                                : null;
                            if (existing == null)
                            {
                                _DbContext.EqMaintItem.Add(new EqMaintItem
                                {
                                    EqMaintSpecId = spec.EqMaintSpecId,
                                    EqMaintItemSn = item.EqMaintItemSn,
                                    EqMaintItemName = item.EqMaintItemName ?? "",
                                    MaintStandard = item.MaintStandard ?? "",
                                    EstHours = item.EstHours,
                                    ToolMaterialDesc = item.ToolMaterialDesc ?? "",
                                    Memo = item.Memo ?? ""
                                });
                            }
                            else
                            {
                                existing.EqMaintItemSn = item.EqMaintItemSn;
                                existing.EqMaintItemName = item.EqMaintItemName ?? "";
                                existing.MaintStandard = item.MaintStandard ?? "";
                                existing.EstHours = item.EstHours;
                                existing.ToolMaterialDesc = item.ToolMaterialDesc ?? "";
                                existing.Memo = item.Memo ?? "";
                            }
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteEqMaintSpecById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqMaintSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Design)
                        throw new BusinessException("不在建立状态，不能删除.");
                    if (_DbContext.EqMaintOrder.Any(x => x.EqMaintSpecId == id))
                        throw new BusinessException("保养规程已被保养单引用，不能删除.");

                    _DbContext.EqMaintItem.RemoveRange(_DbContext.EqMaintItem.Where(x => x.EqMaintSpecId == id));
                    _DbContext.EqMaintSpec.Remove(spec);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqMaintSpecDto GetEqMaintSpecById(int id)
        {
            var dto = (from a in _DbContext.EqMaintSpec.AsNoTracking()
                       join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId
                       join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                       from du in duTemp.DefaultIfEmpty()
                       join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                       from ru in ruTemp.DefaultIfEmpty()
                       join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                       from rlu in rluTemp.DefaultIfEmpty()
                       join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                       from ou in ouTemp.DefaultIfEmpty()
                       where a.EqMaintSpecId == id
                       select new EqMaintSpecDto
                       {
                           EqMaintSpecId = a.EqMaintSpecId,
                           EqClassParentId = c.ParentId,
                           EqClassId = a.EqClassId,
                           EqClassCode = c.EqClassCode,
                           EqClassName = c.EqClassName,
                           EqMaintSpecCode = a.EqMaintSpecCode,
                           EqMaintSpecName = a.EqMaintSpecName,
                           EqMaintSpecVersion = a.EqMaintSpecVersion,
                           MaintCycleType = a.MaintCycleType,
                           CycleValue = a.CycleValue,
                           EqMaintSpecStatus = a.EqMaintSpecStatus,
                           Memo = a.Memo,
                           DesignedBy = a.DesignedBy,
                           DesignedAt = a.DesignedAt,
                           DesignedByName = du != null ? du.UserName : null,
                           ReviewedBy = a.ReviewedBy,
                           ReviewedAt = a.ReviewedAt,
                           ReviewedByName = ru != null ? ru.UserName : null,
                           ReleasedBy = a.ReleasedBy,
                           ReleasedAt = a.ReleasedAt,
                           ReleasedByName = rlu != null ? rlu.UserName : null,
                           ObsoletedBy = a.ObsoletedBy,
                           ObsoletedAt = a.ObsoletedAt,
                           ObsoletedByName = ou != null ? ou.UserName : null,
                       }).FirstOrDefault();
            if (dto == null) return null;

            dto.EqMaintItem = _DbContext.EqMaintItem.AsNoTracking()
                .Where(x => x.EqMaintSpecId == id)
                .OrderBy(x => x.EqMaintItemSn)
                .Select(x => new EqMaintItemDto
                {
                    EqMaintItemId = x.EqMaintItemId,
                    EqMaintSpecId = x.EqMaintSpecId,
                    EqMaintItemSn = x.EqMaintItemSn,
                    EqMaintItemName = x.EqMaintItemName,
                    MaintStandard = x.MaintStandard,
                    EstHours = x.EstHours,
                    ToolMaterialDesc = x.ToolMaterialDesc,
                    Memo = x.Memo
                }).ToList();
            return dto;
        }

        public QueryResult<EqMaintSpecDto> GetEqMaintSpecList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqMaintSpec.AsNoTracking()
                        join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId
                        join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                        from du in duTemp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                        from ru in ruTemp.DefaultIfEmpty()
                        join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                        from rlu in rluTemp.DefaultIfEmpty()
                        join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                        from ou in ouTemp.DefaultIfEmpty()
                        select new EqMaintSpecDto
                        {
                            EqMaintSpecId = a.EqMaintSpecId,
                            EqClassParentId = c.ParentId,
                            EqClassId = a.EqClassId,
                            EqClassCode = c.EqClassCode,
                            EqClassName = c.EqClassName,
                            EqMaintSpecCode = a.EqMaintSpecCode,
                            EqMaintSpecName = a.EqMaintSpecName,
                            EqMaintSpecVersion = a.EqMaintSpecVersion,
                            MaintCycleType = a.MaintCycleType,
                            CycleValue = a.CycleValue,
                            EqMaintSpecStatus = a.EqMaintSpecStatus,
                            Memo = a.Memo,
                            DesignedBy = a.DesignedBy,
                            DesignedAt = a.DesignedAt,
                            DesignedByName = du != null ? du.UserName : null,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedAt = a.ReviewedAt,
                            ReviewedByName = ru != null ? ru.UserName : null,
                            ReleasedBy = a.ReleasedBy,
                            ReleasedAt = a.ReleasedAt,
                            ReleasedByName = rlu != null ? rlu.UserName : null,
                            ObsoletedBy = a.ObsoletedBy,
                            ObsoletedAt = a.ObsoletedAt,
                            ObsoletedByName = ou != null ? ou.UserName : null
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void ReviewEqMaintSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqMaintSpec.Include(x => x.EqMaintItem).FirstOrDefault(x => x.EqMaintSpecId == id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Design)
                        throw new BusinessException("只有设计状态的保养规程才能审核");
                    if (!spec.EqMaintItem.Any())
                        throw new BusinessException("保养规程未维护保养项目，不能审核");

                    spec.EqMaintSpecStatus = (int)EqSpecStatus.Review;
                    spec.ReviewedAt = DateTime.Now;
                    spec.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnReviewEqMaintSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqMaintSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Review)
                        throw new BusinessException("只有审核状态的保养规程才允许撤审");

                    spec.EqMaintSpecStatus = (int)EqSpecStatus.Design;
                    spec.ReviewedAt = null;
                    spec.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ReleaseEqMaintSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqMaintSpec.Include(x => x.EqMaintItem).FirstOrDefault(x => x.EqMaintSpecId == id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Design)
                        throw new BusinessException("只有设计状态的保养规程才能发布");
                    if (!spec.EqMaintItem.Any())
                        throw new BusinessException("保养规程未维护保养项目，不能发布");

                    spec.EqMaintSpecStatus = (int)EqSpecStatus.Release;
                    spec.ReleasedAt = DateTime.Now;
                    spec.ReleasedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnReleaseEqMaintSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqMaintSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Release)
                        throw new BusinessException("只有发布状态的保养规程才允许取消发布");
                    if (_DbContext.EqMaintOrder.Any(x => x.EqMaintSpecId == id))
                        throw new BusinessException("保养规程已被保养单引用，不能取消发布");

                    spec.EqMaintSpecStatus = (int)EqSpecStatus.Design;
                    spec.ReleasedAt = null;
                    spec.ReleasedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ObsoleteEqMaintSpec(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var spec = _DbContext.EqMaintSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Release)
                        throw new BusinessException("只有发布状态的保养规程才能废止");

                    spec.EqMaintSpecStatus = (int)EqSpecStatus.Obsolete;
                    spec.ObsoletedAt = DateTime.Now;
                    spec.ObsoletedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region EqInspOrder

        private EqInspOrderDto BuildEqInspOrderDto(EqInspOrder order)
        {
            return new EqInspOrderDto
            {
                EqInspOrderId = order.EqInspOrderId,
                OrderNO = order.OrderNO,
                EqId = order.EqId,
                EqCode = order.Eq?.EqCode,
                EqName = order.Eq?.EqName,
                EqInspSpecId = order.EqInspSpecId,
                EqInspSpecCode = order.EqInspSpec?.EqInspSpecCode,
                EqInspSpecName = order.EqInspSpec?.EqInspSpecName,
                PlanDate = order.PlanDate,
                EqInspOrderStatus = order.EqInspOrderStatus,
                StartedBy = order.StartedBy,
                StartedByName = order.StartedByNavigation?.UserName,
                StartedAt = order.StartedAt,
                ReviewedAt = order.ReviewedAt,
                ReviewedBy = order.ReviewedBy,
                ReviewedByName = order.ReviewedByNavigation?.UserName,
                CreatedBy = order.CreatedBy,
                CreatedByName = order.CreatedByNavigation?.UserName,
                CreatedAt = order.CreatedAt,
                Memo = order.Memo,
                EqInspDetail = order.EqInspDetail
                    .OrderBy(x => x.EqInspItem?.EqInspItemSn ?? 0)
                    .Select(ToEqInspDetailDto)
                    .ToList(),
                Attachment = GetAttachments(AttachmentSourceEqInspOrder, order.EqInspOrderId)
            };
        }

        public int CreateEqInspOrder(EqInspOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("点检单数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.OrderNO)) throw new BusinessException("点检单号不能为空");
                if (entity.EqId <= 0) throw new BusinessException("设备不能为空");
                if (entity.EqInspSpecId <= 0) throw new BusinessException("点检规程不能为空");
                EnsureOpUserExists(entity.CreatedBy);
                if (entity.StartedBy > 0)
                    EnsureOpUserExists(entity.StartedBy.Value);

                if (_DbContext.EqInspOrder.Any(x => x.OrderNO == entity.OrderNO))
                    throw new BusinessException("点检单号已存在.");

                var eq = _DbContext.Eq.Find(entity.EqId);
                if (eq == null) throw new BusinessException("未找到设备.");

                var spec = _DbContext.EqInspSpec.Include(x => x.EqInspItem)
                    .FirstOrDefault(x => x.EqInspSpecId == entity.EqInspSpecId);
                if (spec == null) throw new BusinessException("未找到点检规程.");
                if (spec.EqInspSpecStatus != (int)EqSpecStatus.Release)
                    throw new BusinessException("只有已发布的点检规程才能创建点检单.");
                if (spec.EqClassId != eq.EqClassId)
                    throw new BusinessException("点检规程与设备分类不匹配");
                if (!spec.EqInspItem.Any())
                    throw new BusinessException("点检规程未维护检验项目.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = DateTime.Now;
                    var order = new EqInspOrder
                    {
                        OrderNO = entity.OrderNO,
                        EqId = entity.EqId,
                        EqInspSpecId = entity.EqInspSpecId,
                        PlanDate = entity.PlanDate != default ? entity.PlanDate : DateOnly.FromDateTime(now),
                        EqInspOrderStatus = (int)EqInspOrderStatus.Created,
                        CreatedAt = now,
                        CreatedBy = entity.CreatedBy,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqInspOrder.Add(order);
                    _DbContext.SaveChanges();

                    foreach (var item in spec.EqInspItem.OrderBy(x => x.EqInspItemSn))
                    {
                        _DbContext.EqInspDetail.Add(new EqInspDetail
                        {
                            EqInspOrderId = order.EqInspOrderId,
                            EqInspItemId = item.EqInspItemId,
                            EqInspValue = "",
                            EqInspResult = (int)InspItemResult.NotInspected,
                            Remark = ""
                        });
                    }

                    _DbContext.SaveChanges();
                    SaveAttachments(AttachmentSourceEqInspOrder, order.EqInspOrderId, entity.Attachment);
                    ts.Commit();
                    return order.EqInspOrderId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEqInspOrder(EqInspOrderDto entity)
        {
            try
            {
                if (entity == null || entity.EqInspOrderId <= 0) throw new BusinessException("数据无效");
                var order = _DbContext.EqInspOrder.Include(x => x.EqInspDetail)
                    .FirstOrDefault(x => x.EqInspOrderId == entity.EqInspOrderId);
                if (order == null) throw new BusinessException("未找到任何记录.");
                if (order.EqInspOrderStatus != (int)EqInspOrderStatus.Created &&
                    order.EqInspOrderStatus != (int)EqInspOrderStatus.InProcess)
                    throw new BusinessException("只有创建待作业或作业中的点检单才能作业.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyEqInspOrderData(order, entity);
                    order.EqInspOrderStatus = (int)EqInspOrderStatus.InProcess;
                    _DbContext.SaveChanges();
                    SaveAttachments(AttachmentSourceEqInspOrder, order.EqInspOrderId, entity.Attachment);
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteEqInspOrderById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqInspOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqInspOrderStatus != (int)EqInspOrderStatus.Created &&
                        order.EqInspOrderStatus != (int)EqInspOrderStatus.InProcess)
                        throw new BusinessException("只有创建待作业或作业中的点检单才能删除.");

                    DeleteAttachments(AttachmentSourceEqInspOrder, id);
                    _DbContext.EqInspDetail.RemoveRange(_DbContext.EqInspDetail.Where(x => x.EqInspOrderId == id));
                    _DbContext.EqInspOrder.Remove(order);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqInspOrderDto GetEqInspOrderById(int id)
        {
            var order = _DbContext.EqInspOrder.AsNoTracking()
                .Include(x => x.Eq)
                .Include(x => x.EqInspSpec)
                .Include(x => x.StartedByNavigation)
                .Include(x => x.ReviewedByNavigation)
                .Include(x => x.CreatedByNavigation)
                .Include(x => x.EqInspDetail).ThenInclude(x => x.EqInspItem)
                .FirstOrDefault(x => x.EqInspOrderId == id);
            return order == null ? null : BuildEqInspOrderDto(order);
        }

        public QueryResult<EqInspOrderDto> GetEqInspOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqInspOrder.AsNoTracking()
                        join e in _DbContext.Eq.AsNoTracking().Include(m => m.EqClass).Include(m => m.Dept) on a.EqId equals e.EqId
                        join s in _DbContext.EqInspSpec.AsNoTracking() on a.EqInspSpecId equals s.EqInspSpecId
                        join u in _DbContext.User.AsNoTracking() on a.CreatedBy equals u.UserId into cu
                        from u in cu.DefaultIfEmpty()
                        join op in _DbContext.User.AsNoTracking() on a.StartedBy equals op.UserId into opu
                        from op in opu.DefaultIfEmpty()
                        join rv in _DbContext.User.AsNoTracking() on a.ReviewedBy equals rv.UserId into rvu
                        from rv in rvu.DefaultIfEmpty()
                        select new EqInspOrderDto
                        {
                            EqInspOrderId = a.EqInspOrderId,
                            OrderNO = a.OrderNO,
                            EqClassId = e.EqClassId,
                            EqClassCode = e.EqClass.EqClassCode,
                            EqClassName = e.EqClass.EqClassName,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqInspSpecId = a.EqInspSpecId,
                            EqInspSpecCode = s.EqInspSpecCode,
                            EqInspSpecName = s.EqInspSpecName,
                            PlanDate = a.PlanDate,
                            EqInspOrderStatus = a.EqInspOrderStatus,
                            StartedBy = a.StartedBy,
                            StartedByName = op.UserName,
                            StartedAt = a.StartedAt,
                            ReviewedAt = a.ReviewedAt,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedByName = rv.UserName,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = u.UserName,
                            CreatedAt = a.CreatedAt,
                            Memo = a.Memo,
                            EqDeptId = e.DeptId,
                            EqDeptCode = e.Dept == null ? "" : e.Dept.DeptCode,
                            EqDeptName = e.Dept == null ? "" : e.Dept.DeptName
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void SubmitEqInspOrder(EqInspOrderDto entity)
        {
            try
            {
                if (entity == null || entity.EqInspOrderId <= 0) throw new BusinessException("数据无效");
                var order = _DbContext.EqInspOrder.Include(x => x.EqInspDetail)
                    .FirstOrDefault(x => x.EqInspOrderId == entity.EqInspOrderId);
                if (order == null) throw new BusinessException("未找到任何记录.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyEqInspOrderData(order, entity);
                    if (order.StartedBy == null || order.StartedBy <= 0)
                        throw new BusinessException("点检员不能为空");
                    order.EqInspOrderStatus = (int)EqInspOrderStatus.PendingReview;
                    _DbContext.SaveChanges();
                    SaveAttachments(AttachmentSourceEqInspOrder, order.EqInspOrderId, entity.Attachment);
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnSubmitEqInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqInspOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqInspOrderStatus != (int)EqInspOrderStatus.PendingReview)
                        throw new BusinessException("只有提交待审核的点检单才能撤销提交.");

                    order.EqInspOrderStatus = (int)EqInspOrderStatus.InProcess;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ReviewEqInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqInspOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqInspOrderStatus != (int)EqInspOrderStatus.PendingReview)
                        throw new BusinessException("只有提交待审核的点检单才能审核.");

                    order.EqInspOrderStatus = (int)EqInspOrderStatus.Reviewed;
                    order.ReviewedAt = DateTime.Now;
                    order.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnReviewEqInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqInspOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqInspOrderStatus != (int)EqInspOrderStatus.Reviewed)
                        throw new BusinessException("只有已审核状态的点检单才能撤审.");

                    order.EqInspOrderStatus = (int)EqInspOrderStatus.PendingReview;
                    order.ReviewedAt = null;
                    order.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ApplyEqInspOrderData(EqInspOrder order, EqInspOrderDto entity)
        {
            order.PlanDate = entity.PlanDate != default ? entity.PlanDate : order.PlanDate;
            if (entity.StartedBy > 0 && order.StartedBy == null)
            {
                EnsureOpUserExists(entity.StartedBy.Value);
                order.StartedBy = entity.StartedBy;
            }
            if (entity.StartedAt.HasValue && order.StartedAt == null)
                order.StartedAt = DateTime.Now;
            order.Memo = entity.Memo ?? order.Memo;

            if (entity.EqInspDetail == null) return;
            foreach (var item in entity.EqInspDetail)
            {
                if (item == null) continue;
                var detail = item.EqInspDetailId > 0
                    ? order.EqInspDetail.FirstOrDefault(x => x.EqInspDetailId == item.EqInspDetailId)
                    : null;
                if (detail == null) continue;
                detail.EqInspValue = item.EqInspValue ?? "";
                detail.EqInspResult = item.EqInspResult;
                detail.Remark = item.Remark ?? "";
            }
        }

        #endregion

        #region EqMaintOrder

        private EqMaintOrderDto BuildEqMaintOrderDto(EqMaintOrder order)
        {
            return new EqMaintOrderDto
            {
                EqMaintOrderId = order.EqMaintOrderId,
                OrderNO = order.OrderNO,
                EqId = order.EqId,
                EqCode = order.Eq?.EqCode,
                EqName = order.Eq?.EqName,
                EqMaintSpecId = order.EqMaintSpecId,
                EqMaintSpecCode = order.EqMaintSpec?.EqMaintSpecCode,
                EqMaintSpecName = order.EqMaintSpec?.EqMaintSpecName,
                PlanDate = order.PlanDate,
                EqMaintOrderStatus = order.EqMaintOrderStatus,
                StartedBy = order.StartedBy,
                StartedByName = order.StartedByNavigation?.UserName,
                StartedAt = order.StartedAt,
                ReviewedAt = order.ReviewedAt,
                ReviewedBy = order.ReviewedBy,
                ReviewedByName = order.ReviewedByNavigation?.UserName,
                CreatedBy = order.CreatedBy,
                CreatedByName = order.CreatedByNavigation?.UserName,
                CreatedAt = order.CreatedAt,
                Memo = order.Memo,
                EqMaintOrderDetail = order.EqMaintOrderDetail.OrderBy(x => x.EqMaintItem?.EqMaintItemSn ?? 0).Select(d => new EqMaintOrderDetailDto
                {
                    EqMaintOrderDetailId = d.EqMaintOrderDetailId,
                    EqMaintOrderId = d.EqMaintOrderId,
                    EqMaintItemId = d.EqMaintItemId,
                    EqMaintItemSn = d.EqMaintItem?.EqMaintItemSn ?? 0,
                    EqMaintItemName = d.EqMaintItem?.EqMaintItemName,
                    IsDone = d.IsDone,
                    Remark = d.Remark
                }).ToList(),
                Attachment = GetAttachments(AttachmentSourceEqMaintOrder, order.EqMaintOrderId)
            };
        }

        public int CreateEqMaintOrder(EqMaintOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("保养单数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.OrderNO)) throw new BusinessException("保养单号不能为空");
                if (entity.EqId <= 0) throw new BusinessException("设备不能为空");
                if (entity.EqMaintSpecId <= 0) throw new BusinessException("保养规程不能为空");
                EnsureOpUserExists(entity.CreatedBy);
                if (entity.StartedBy > 0)
                    EnsureOpUserExists(entity.StartedBy.Value);

                if (_DbContext.EqMaintOrder.Any(x => x.OrderNO == entity.OrderNO))
                    throw new BusinessException("编码已存在.");

                var eq = _DbContext.Eq.Find(entity.EqId);
                if (eq == null) throw new BusinessException("未找到设备.");

                var spec = _DbContext.EqMaintSpec.Include(x => x.EqMaintItem)
                    .FirstOrDefault(x => x.EqMaintSpecId == entity.EqMaintSpecId);
                if (spec == null) throw new BusinessException("未找到保养规程.");
                if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Release)
                    throw new BusinessException("只有已发布的保养规程才能创建保养单");
                if (spec.EqClassId != eq.EqClassId)
                    throw new BusinessException("保养规程与设备分类不匹配");
                if (!spec.EqMaintItem.Any())
                    throw new BusinessException("保养规程未维护保养项目.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = DateTime.Now;
                    var order = new EqMaintOrder
                    {
                        OrderNO = entity.OrderNO,
                        EqId = entity.EqId,
                        EqMaintSpecId = entity.EqMaintSpecId,
                        PlanDate = entity.PlanDate != default ? entity.PlanDate : DateOnly.FromDateTime(now),
                        EqMaintOrderStatus = (int)EqMaintOrderStatus.Created,
                        StartedBy = entity.StartedBy > 0 ? entity.StartedBy : null,
                        StartedAt = entity.StartedAt,
                        CreatedAt = now,
                        CreatedBy = entity.CreatedBy,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqMaintOrder.Add(order);
                    _DbContext.SaveChanges();

                    foreach (var item in spec.EqMaintItem.OrderBy(x => x.EqMaintItemSn))
                    {
                        _DbContext.EqMaintOrderDetail.Add(new EqMaintOrderDetail
                        {
                            EqMaintOrderId = order.EqMaintOrderId,
                            EqMaintItemId = item.EqMaintItemId,
                            IsDone = false,
                            Remark = ""
                        });
                    }

                    _DbContext.SaveChanges();
                    SaveAttachments(AttachmentSourceEqMaintOrder, order.EqMaintOrderId, entity.Attachment);
                    ts.Commit();
                    return order.EqMaintOrderId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEqMaintOrder(EqMaintOrderDto entity)
        {
            try
            {
                if (entity == null || entity.EqMaintOrderId <= 0) throw new BusinessException("数据无效");
                var order = _DbContext.EqMaintOrder.Include(x => x.EqMaintOrderDetail)
                    .FirstOrDefault(x => x.EqMaintOrderId == entity.EqMaintOrderId);
                if (order == null) throw new BusinessException("未找到记录.");
                if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.Created &&
                    order.EqMaintOrderStatus != (int)EqMaintOrderStatus.InProcess)
                    throw new BusinessException("只有创建待作业或作业中的保养单才能作业.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyEqMaintOrderData(order, entity);
                    order.EqMaintOrderStatus = (int)EqMaintOrderStatus.InProcess;
                    _DbContext.SaveChanges();
                    SaveAttachments(AttachmentSourceEqMaintOrder, order.EqMaintOrderId, entity.Attachment);
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteEqMaintOrderById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqMaintOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到记录.");
                    if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.Created &&
                        order.EqMaintOrderStatus != (int)EqMaintOrderStatus.InProcess)
                        throw new BusinessException("只有创建待作业或作业中的保养单才能删除.");

                    DeleteAttachments(AttachmentSourceEqMaintOrder, id);
                    _DbContext.EqMaintOrderDetail.RemoveRange(_DbContext.EqMaintOrderDetail.Where(x => x.EqMaintOrderId == id));
                    _DbContext.EqMaintOrder.Remove(order);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqMaintOrderDto GetEqMaintOrderById(int id)
        {
            var order = _DbContext.EqMaintOrder.AsNoTracking()
                .Include(x => x.Eq)
                .Include(x => x.Eq.Dept)
                .Include(x => x.EqMaintSpec)
                .Include(x => x.StartedByNavigation)
                .Include(x => x.ReviewedByNavigation)
                .Include(x => x.CreatedByNavigation)
                .Include(x => x.EqMaintOrderDetail).ThenInclude(x => x.EqMaintItem)
                .FirstOrDefault(x => x.EqMaintOrderId == id);
            return order == null ? null : BuildEqMaintOrderDto(order);
        }

        public QueryResult<EqMaintOrderDto> GetEqMaintOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqMaintOrder.AsNoTracking()
                        join e in _DbContext.Eq.AsNoTracking().Include(m => m.EqClass).Include(m => m.Dept) on a.EqId equals e.EqId
                        join s in _DbContext.EqMaintSpec.AsNoTracking() on a.EqMaintSpecId equals s.EqMaintSpecId
                        join u in _DbContext.User.AsNoTracking() on a.CreatedBy equals u.UserId into cu
                        from u in cu.DefaultIfEmpty()
                        join op in _DbContext.User.AsNoTracking() on a.StartedBy equals op.UserId into opu
                        from op in opu.DefaultIfEmpty()
                        join rv in _DbContext.User.AsNoTracking() on a.ReviewedBy equals rv.UserId into rvu
                        from rv in rvu.DefaultIfEmpty()
                        select new EqMaintOrderDto
                        {
                            EqMaintOrderId = a.EqMaintOrderId,
                            OrderNO = a.OrderNO,
                            EqClassId = e.EqClassId,
                            EqClassCode = e.EqClass.EqClassCode,
                            EqClassName = e.EqClass.EqClassName,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqMaintSpecId = a.EqMaintSpecId,
                            EqMaintSpecCode = s.EqMaintSpecCode,
                            EqMaintSpecName = s.EqMaintSpecName,
                            PlanDate = a.PlanDate,
                            EqMaintOrderStatus = a.EqMaintOrderStatus,
                            StartedBy = a.StartedBy,
                            StartedByName = op.UserName,
                            StartedAt = a.StartedAt,
                            ReviewedAt = a.ReviewedAt,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedByName = rv.UserName,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = u.UserName,
                            CreatedAt = a.CreatedAt,
                            Memo = a.Memo,
                            EqDeptId = e.DeptId,
                            EqDeptCode = e.Dept == null ? "" : e.Dept.DeptCode,
                            EqDeptName = e.Dept == null ? "" : e.Dept.DeptName
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void SubmitEqMaintOrder(EqMaintOrderDto entity)
        {
            try
            {
                if (entity == null || entity.EqMaintOrderId <= 0) throw new BusinessException("数据无效");
                var order = _DbContext.EqMaintOrder.Include(x => x.EqMaintOrderDetail)
                    .FirstOrDefault(x => x.EqMaintOrderId == entity.EqMaintOrderId);
                if (order == null) throw new BusinessException("未找到记录.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    ApplyEqMaintOrderData(order, entity);
                    if (order.StartedBy == null || order.StartedBy <= 0)
                        throw new BusinessException("保养员不能为空");
                    order.EqMaintOrderStatus = (int)EqMaintOrderStatus.PendingReview;
                    _DbContext.SaveChanges();
                    SaveAttachments(AttachmentSourceEqMaintOrder, order.EqMaintOrderId, entity.Attachment);
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnSubmitEqMaintOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqMaintOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到记录.");
                    if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.PendingReview)
                        throw new BusinessException("只有提交待审核的保养单才能撤销提交.");

                    order.EqMaintOrderStatus = (int)EqMaintOrderStatus.InProcess;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ReviewEqMaintOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqMaintOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到记录.");
                    if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.PendingReview)
                        throw new BusinessException("只有提交待审核的保养单才能审核.");

                    order.EqMaintOrderStatus = (int)EqMaintOrderStatus.Reviewed;
                    order.ReviewedAt = DateTime.Now;
                    order.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnReviewEqMaintOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqMaintOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到记录.");
                    if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.Reviewed)
                        throw new BusinessException("只有已审核状态的保养单才能撤审.");

                    order.EqMaintOrderStatus = (int)EqMaintOrderStatus.PendingReview;
                    order.ReviewedAt = null;
                    order.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private void ApplyEqMaintOrderData(EqMaintOrder order, EqMaintOrderDto entity)
        {
            order.PlanDate = entity.PlanDate != default ? entity.PlanDate : order.PlanDate;
            if (entity.StartedBy > 0 && order.StartedBy == null)
            {
                EnsureOpUserExists(entity.StartedBy.Value);
                order.StartedBy = entity.StartedBy;
            }
            if (entity.StartedAt.HasValue && order.StartedAt == null)
                order.StartedAt = entity.StartedAt;
            order.Memo = entity.Memo ?? order.Memo;

            if (entity.EqMaintOrderDetail == null) return;
            foreach (var item in entity.EqMaintOrderDetail)
            {
                if (item == null) continue;
                var detail = item.EqMaintOrderDetailId > 0
                    ? order.EqMaintOrderDetail.FirstOrDefault(x => x.EqMaintOrderDetailId == item.EqMaintOrderDetailId)
                    : null;
                if (detail == null) continue;
                detail.IsDone = item.IsDone;
                detail.Remark = item.Remark ?? "";
            }
        }

        #endregion

        #region EqRepairReq

        public int CreateEqRepairReq(EqRepairReqDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("维修申请数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.EqRepairReqNO)) throw new BusinessException("申请单号不能为空");
                if (entity.EqId <= 0) throw new BusinessException("设备不能为空");
                if (entity.EqFailureId <= 0) throw new BusinessException("故障代码不能为空");
                EnsureOpUserExists(entity.CreatedBy);

                if (_DbContext.EqRepairReq.Any(x => x.EqRepairReqNO == entity.EqRepairReqNO))
                    throw new BusinessException("订单号已存在.");

                if (!_DbContext.Eq.Any(x => x.EqId == entity.EqId))
                    throw new BusinessException("未找到设备.");

                if (!_DbContext.EqFailure.Any(x => x.EqFailureId == entity.EqFailureId))
                    throw new BusinessException("未找到故障代码.");

                var model = new EqRepairReq
                {
                    EqRepairReqNO = entity.EqRepairReqNO,
                    EqId = entity.EqId,
                    EqFailureId = entity.EqFailureId,
                    EqFailureDesc = entity.EqFailureDesc ?? "",
                    EqRepairReqStatus = (int)EqRepairReqStatus.Created,
                    CreatedAt = DateTime.Now,
                    CreatedBy = entity.CreatedBy,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.EqRepairReq.Add(model);
                _DbContext.SaveChanges();
                SaveAttachments(AttachmentSourceEqRepairReq, model.EqRepairReqId, entity.Attachment);
                return model.EqRepairReqId;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEqRepairReq(EqRepairReqDto entity)
        {
            try
            {
                if (entity == null || entity.EqRepairReqId <= 0) throw new BusinessException("数据无效");
                var model = _DbContext.EqRepairReq.Find(entity.EqRepairReqId);
                if (model == null) throw new BusinessException("未找到记录.");
                if (model.EqRepairReqStatus != (int)EqRepairReqStatus.Created)
                    throw new BusinessException("不是新建状态.");

                if (entity.EqFailureId <= 0) throw new BusinessException("故障代码不能为空");
                if (!_DbContext.EqFailure.Any(x => x.EqFailureId == entity.EqFailureId))
                    throw new BusinessException("未找到故障代码.");

                model.EqFailureId = entity.EqFailureId;
                model.EqFailureDesc = entity.EqFailureDesc ?? "";
                model.Memo = entity.Memo ?? "";
                _DbContext.SaveChanges();
                SaveAttachments(AttachmentSourceEqRepairReq, model.EqRepairReqId, entity.Attachment);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteEqRepairReqById(int id)
        {
            try
            {
                var model = _DbContext.EqRepairReq.Find(id);
                if (model == null) throw new BusinessException("未找到记录.");
                if (model.EqRepairReqStatus != (int)EqRepairReqStatus.Created)
                    throw new BusinessException("不是新建状态.");
                if (_DbContext.EqRepairOrder.Any(x => x.EqRepairReqId == id))
                    throw new BusinessException("维修申请已生成维修单.");

                DeleteAttachments(AttachmentSourceEqRepairReq, id);
                _DbContext.EqRepairReq.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqRepairReqDto GetEqRepairReqById(int id)
        {
            var query = from a in _DbContext.EqRepairReq.AsNoTracking()
                        join e in _DbContext.Eq.AsNoTracking().Include(m => m.Dept) on a.EqId equals e.EqId
                        join f in _DbContext.EqFailure.AsNoTracking() on a.EqFailureId equals f.EqFailureId
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuu
                        from cu in cuu.DefaultIfEmpty()
                        join au in _DbContext.User.AsNoTracking() on a.ApprovedBy equals au.UserId into auu
                        from au in auu.DefaultIfEmpty()
                        where a.EqRepairReqId == id
                        select new EqRepairReqDto
                        {
                            EqRepairReqId = a.EqRepairReqId,
                            EqRepairReqNO = a.EqRepairReqNO,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqDeptId = e.DeptId,
                            EqDeptCode = e.Dept == null ? "" : e.Dept.DeptCode,
                            EqDeptName = e.Dept == null ? "" : e.Dept.DeptName,
                            EqFailureId = a.EqFailureId,
                            EqFailureCode = f.EqFailureCode,
                            EqFailureName = f.EqFailureName,
                            EqFailureDesc = a.EqFailureDesc,
                            EqRepairReqStatus = a.EqRepairReqStatus,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = cu.UserName,
                            CreatedAt = a.CreatedAt,
                            ApprovedBy = a.ApprovedBy,
                            ApprovedByName = au.UserName,
                            ApprovedAt = a.ApprovedAt,
                            Memo = a.Memo
                        };
            var dto = query.FirstOrDefault();
            if (dto != null)
                dto.Attachment = GetAttachments(AttachmentSourceEqRepairReq, dto.EqRepairReqId);
            return dto;
        }

        public QueryResult<EqRepairReqDto> GetEqRepairReqList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqRepairReq.AsNoTracking()
                        join e in _DbContext.Eq.AsNoTracking().Include(m => m.Dept) on a.EqId equals e.EqId
                        join f in _DbContext.EqFailure.AsNoTracking() on a.EqFailureId equals f.EqFailureId
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuu
                        from cu in cuu.DefaultIfEmpty()
                        join au in _DbContext.User.AsNoTracking() on a.ApprovedBy equals au.UserId into auu
                        from au in auu.DefaultIfEmpty()
                        let orderStatus = _DbContext.EqRepairOrder
                            .Where(x => x.EqRepairReqId == a.EqRepairReqId)
                            .Select(x => (int?)x.EqRepairOrderStatus)
                            .FirstOrDefault()
                        select new EqRepairReqDto
                        {
                            EqRepairReqId = a.EqRepairReqId,
                            EqRepairReqNO = a.EqRepairReqNO,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqDeptId = e.DeptId,
                            EqDeptCode = e.Dept == null ? "" : e.Dept.DeptCode,
                            EqDeptName = e.Dept == null ? "" : e.Dept.DeptName,
                            EqFailureId = a.EqFailureId,
                            EqFailureCode = f.EqFailureCode,
                            EqFailureName = f.EqFailureName,
                            EqFailureDesc = a.EqFailureDesc,
                            EqRepairReqStatus = (a.EqRepairReqStatus == (int)EqRepairReqStatus.Approved
                                                || a.EqRepairReqStatus == (int)EqRepairReqStatus.Closed)
                                                && orderStatus != null
                                ? (orderStatus == (int)EqRepairOrderStatus.PendingAudit
                                   || orderStatus == (int)EqRepairOrderStatus.Approved
                                   || orderStatus == (int)EqRepairOrderStatus.InRepair
                                    ? (int)EqRepairReqStatus.Working
                                    : orderStatus == (int)EqRepairOrderStatus.PendingConfirm
                                        ? (int)EqRepairReqStatus.Confirm
                                        : orderStatus == (int)EqRepairOrderStatus.Completed
                                            ? (int)EqRepairReqStatus.Closed
                                            : a.EqRepairReqStatus)
                                : a.EqRepairReqStatus,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = cu.UserName,
                            CreatedAt = a.CreatedAt,
                            ApprovedBy = a.ApprovedBy,
                            ApprovedByName = au.UserName,
                            ApprovedAt = a.ApprovedAt,
                            Memo = a.Memo,
                            EqRepairOrder = (from x in _DbContext.EqRepairOrder
                                             where x.EqRepairReqId == a.EqRepairReqId
                                             select new EqRepairOrderDto()
                                             {
                                                 EqRepairOrderId = x.EqRepairOrderId,
                                                 EqRepairReqId = x.EqRepairReqId,
                                                 EqId = e.EqId,
                                                 EqCode = e.EqCode,
                                                 EqName = e.EqName,
                                                 EqDeptId = e.DeptId,
                                                 EqDeptCode = e.Dept == null ? "" : e.Dept.DeptCode,
                                                 EqDeptName = e.Dept == null ? "" : e.Dept.DeptName,
                                                 AssignTo = x.AssignTo,
                                                 RootCause = x.RootCause,
                                                 Solution = x.Solution,
                                                 CompletedAt = x.CompletedAt,
                                                 ClosedAt = x.ClosedAt,
                                                 ApprovedBy = x.ApprovedBy,
                                                 ApprovedAt = x.ApprovedAt,
                                                 ClosedBy = x.ClosedBy,
                                                 RepairResult = x.RepairResult,
                                                 CreatedAt = x.CreatedAt,
                                                 CreatedBy = x.CreatedBy,
                                                 EqRepairOrderStatus = x.EqRepairOrderStatus,
                                                 EqRepairOrderNO = x.EqRepairOrderNO,
                                                 StartedAt = x.StartedAt,
                                                 Memo = x.Memo
                                             }).ToList()
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void ApproveEqRepairReq(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var req = _DbContext.EqRepairReq.Find(id);
                    if (req == null) throw new BusinessException("未找到记录.");
                    if (req.EqRepairReqStatus != (int)EqRepairReqStatus.Created)
                        throw new BusinessException("不是新建状态.");

                    req.EqRepairReqStatus = (int)EqRepairReqStatus.Approved;
                    req.ApprovedAt = DateTime.Now;
                    req.ApprovedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnApproveEqRepairReq(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var req = _DbContext.EqRepairReq.Find(id);
                    if (req == null) throw new BusinessException("未找到记录.");
                    if (req.EqRepairReqStatus != (int)EqRepairReqStatus.Approved)
                        throw new BusinessException("不是已审核状态，不能撤审");
                    if (_DbContext.EqRepairOrder.Any(x => x.EqRepairReqId == id))
                        throw new BusinessException("维修申请已生成维修单.");

                    req.EqRepairReqStatus = (int)EqRepairReqStatus.Created;
                    req.ApprovedAt = null;
                    req.ApprovedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region EqRepairOrder

        public int CreateEqRepairOrder(int eqRepairReqId, EqRepairOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("维修单数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.EqRepairOrderNO)) throw new BusinessException("维修单号不能为空");
                if (string.IsNullOrWhiteSpace(entity.Solution)) throw new BusinessException("解决方案不能为空");
                EnsureOpUserExists(entity.CreatedBy);

                var req = _DbContext.EqRepairReq.Find(eqRepairReqId);
                if (req == null) throw new BusinessException("未找到记录.");
                if (req.EqRepairReqStatus != (int)EqRepairReqStatus.Approved)
                    throw new BusinessException("只有已审核的维修申请才能生成维修单");
                if (_DbContext.EqRepairOrder.Any(x => x.EqRepairReqId == eqRepairReqId))
                    throw new BusinessException("维修申请已生成维修单");
                if (_DbContext.EqRepairOrder.Any(x => x.EqRepairOrderNO == entity.EqRepairOrderNO))
                    throw new BusinessException("维修单号已存在");
                var openOrder = (
                    from order in _DbContext.EqRepairOrder
                    join repairReq in _DbContext.EqRepairReq on order.EqRepairReqId equals repairReq.EqRepairReqId
                    where repairReq.EqId == req.EqId && order.EqRepairOrderStatus != (int)EqRepairOrderStatus.Completed
                    select new { order.EqRepairOrderNO }).FirstOrDefault();
                if (openOrder != null)
                    throw new BusinessException($"该设备存在未结束的维修单【{openOrder.EqRepairOrderNO}】，不能建立新的维修单");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = DateTime.Now;
                    var order = new EqRepairOrder
                    {
                        EqRepairOrderNO = entity.EqRepairOrderNO,
                        EqRepairReqId = eqRepairReqId,
                        RootCause = "",
                        Solution = entity.Solution,
                        EqRepairOrderStatus = (int)EqRepairOrderStatus.PendingAudit,
                        CreatedAt = now,
                        CreatedBy = entity.CreatedBy,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqRepairOrder.Add(order);
                    _DbContext.SaveChanges();
                    SaveAttachments(AttachmentSourceEqRepairOrder, order.EqRepairOrderId, entity.Attachment);
                    ts.Commit();
                    return order.EqRepairOrderId;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateEqRepairOrder(EqRepairOrderDto entity)
        {
            try
            {
                if (entity == null || entity.EqRepairOrderId <= 0) throw new BusinessException("数据无效");
                if (string.IsNullOrWhiteSpace(entity.Solution)) throw new BusinessException("解决方案不能为空");
                var order = _DbContext.EqRepairOrder.Find(entity.EqRepairOrderId);
                if (order == null) throw new BusinessException("未找到任何记录.");
                if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.PendingAudit)
                    throw new BusinessException("不是待审核状态，不能修改");

                order.Solution = entity.Solution;
                order.Memo = entity.Memo ?? "";
                _DbContext.SaveChanges();
                SaveAttachments(AttachmentSourceEqRepairOrder, order.EqRepairOrderId, entity.Attachment);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void DeleteEqRepairOrderById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.PendingAudit)
                        throw new BusinessException("不是待审核状态，不能删除");

                    var req = _DbContext.EqRepairReq.Find(order.EqRepairReqId);
                    DeleteAttachments(AttachmentSourceEqRepairOrder, id);
                    _DbContext.EqRepairOrder.Remove(order);
                    if (req != null && req.EqRepairReqStatus == (int)EqRepairReqStatus.Closed)
                        req.EqRepairReqStatus = (int)EqRepairReqStatus.Approved;

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public EqRepairOrderDto GetEqRepairOrderById(int id)
        {
            var query = from a in _DbContext.EqRepairOrder.AsNoTracking()
                        join r in _DbContext.EqRepairReq.AsNoTracking() on a.EqRepairReqId equals r.EqRepairReqId
                        join e in _DbContext.Eq.AsNoTracking().Include(m => m.Dept) on r.EqId equals e.EqId
                        join u in _DbContext.User.AsNoTracking() on a.CreatedBy equals u.UserId into cu
                        from u in cu.DefaultIfEmpty()
                        join at in _DbContext.User.AsNoTracking() on a.AssignTo equals at.UserId into atu
                        from at in atu.DefaultIfEmpty()
                        join ap in _DbContext.User.AsNoTracking() on a.ApprovedBy equals ap.UserId into apu
                        from ap in apu.DefaultIfEmpty()
                        join cb in _DbContext.User.AsNoTracking() on a.ClosedBy equals cb.UserId into cbu
                        from cb in cbu.DefaultIfEmpty()
                        where a.EqRepairOrderId == id
                        select new EqRepairOrderDto
                        {
                            EqRepairOrderId = a.EqRepairOrderId,
                            EqRepairOrderNO = a.EqRepairOrderNO,
                            EqRepairReqId = a.EqRepairReqId,
                            EqRepairReqNO = r.EqRepairReqNO,
                            EqId = r.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqDeptId = e.DeptId,
                            EqDeptCode = e.Dept == null ? "" : e.Dept.DeptCode,
                            EqDeptName = e.Dept == null ? "" : e.Dept.DeptName,
                            AssignTo = a.AssignTo,
                            AssignToName = at.UserName,
                            RootCause = a.RootCause,
                            Solution = a.Solution,
                            EqRepairOrderStatus = a.EqRepairOrderStatus,
                            StartedAt = a.StartedAt,
                            CompletedAt = a.CompletedAt,
                            ClosedAt = a.ClosedAt,
                            ApprovedBy = a.ApprovedBy,
                            ApprovedByName = ap.UserName,
                            ApprovedAt = a.ApprovedAt,
                            ClosedBy = a.ClosedBy,
                            ClosedByName = cb.UserName,
                            RepairResult = a.RepairResult,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = u.UserName,
                            CreatedAt = a.CreatedAt,
                            Memo = a.Memo
                        };
            var dto = query.FirstOrDefault();
            if (dto != null)
                dto.Attachment = GetAttachments(AttachmentSourceEqRepairOrder, dto.EqRepairOrderId);
            return dto;
        }

        public QueryResult<EqRepairOrderDto> GetEqRepairOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqRepairOrder.AsNoTracking()
                        join r in _DbContext.EqRepairReq.AsNoTracking() on a.EqRepairReqId equals r.EqRepairReqId
                        join e in _DbContext.Eq.AsNoTracking().Include(m => m.Dept) on r.EqId equals e.EqId
                        join u in _DbContext.User.AsNoTracking() on a.CreatedBy equals u.UserId into cu
                        from u in cu.DefaultIfEmpty()
                        join at in _DbContext.User.AsNoTracking() on a.AssignTo equals at.UserId into atu
                        from at in atu.DefaultIfEmpty()
                        join ap in _DbContext.User.AsNoTracking() on a.ApprovedBy equals ap.UserId into apu
                        from ap in apu.DefaultIfEmpty()
                        join cb in _DbContext.User.AsNoTracking() on a.ClosedBy equals cb.UserId into cbu
                        from cb in cbu.DefaultIfEmpty()
                        select new EqRepairOrderDto
                        {
                            EqRepairOrderId = a.EqRepairOrderId,
                            EqRepairOrderNO = a.EqRepairOrderNO,
                            EqRepairReqId = a.EqRepairReqId,
                            EqRepairReqNO = r.EqRepairReqNO,
                            EqId = r.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqDeptId = e.DeptId,
                            EqDeptCode = e.Dept == null ? "" : e.Dept.DeptCode,
                            EqDeptName = e.Dept == null ? "" : e.Dept.DeptName,
                            AssignTo = a.AssignTo,
                            AssignToName = at.UserName,
                            RootCause = a.RootCause,
                            Solution = a.Solution,
                            EqRepairOrderStatus = a.EqRepairOrderStatus,
                            StartedAt = a.StartedAt,
                            CompletedAt = a.CompletedAt,
                            ClosedAt = a.ClosedAt,
                            ApprovedBy = a.ApprovedBy,
                            ApprovedByName = ap.UserName,
                            ApprovedAt = a.ApprovedAt,
                            ClosedBy = a.ClosedBy,
                            ClosedByName = cb.UserName,
                            RepairResult = a.RepairResult,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = u.UserName,
                            CreatedAt = a.CreatedAt,
                            Memo = a.Memo
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void ApproveEqRepairOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.PendingAudit)
                        throw new BusinessException("不是待审核状态，不能审核");

                    order.EqRepairOrderStatus = (int)EqRepairOrderStatus.Approved;
                    order.ApprovedBy = userId;
                    order.ApprovedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UnApproveEqRepairOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.Approved)
                        throw new BusinessException("不是已审核状态，不能撤审");

                    order.EqRepairOrderStatus = (int)EqRepairOrderStatus.PendingAudit;
                    order.ApprovedBy = null;
                    order.ApprovedAt = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void StartEqRepairOrder(int id, int userId, int assignTo = 0)
        {
            try
            {
                EnsureOpUserExists(userId);
                var repairUserId = assignTo > 0 ? assignTo : userId;
                if (!_DbContext.User.Any(x => x.UserId == repairUserId))
                    throw new BusinessException("未找到维修员.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.Approved)
                        throw new BusinessException("不是已审核状态，不能开始维修");

                    order.EqRepairOrderStatus = (int)EqRepairOrderStatus.InRepair;
                    order.AssignTo = repairUserId;
                    order.StartedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void CompleteEqRepairOrder(int id, int userId, string rootCause)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.InRepair)
                        throw new BusinessException("不是维修中状态，不能结束维修");

                    order.RootCause = rootCause ?? "";
                    order.EqRepairOrderStatus = (int)EqRepairOrderStatus.PendingConfirm;
                    order.CompletedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void ConfirmEqRepairOrder(int id, int userId, bool? repairResult)
        {
            try
            {
                EnsureOpUserExists(userId);
                if (!repairResult.HasValue) throw new BusinessException("请填写维修结果");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.PendingConfirm)
                        throw new BusinessException("不是待确认状态，不能确认维修");

                    order.RepairResult = repairResult.Value;
                    order.ClosedBy = userId;
                    order.ClosedAt = DateTime.Now;
                    order.EqRepairOrderStatus = (int)EqRepairOrderStatus.Completed;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion

        #region 周期任务

        public int PushEqCycleOrders()
        {
            var now = DateTime.Now;
            var admin = _DbContext.User.AsNoTracking()
                .FirstOrDefault(u => u.UserCode == SystemUserCode && u.IsDelete == false);
            if (admin == null)
            {
                _Logger.LogError("未找到系统内部账号 {UserCode}，未生成设备点检单和保养单", SystemUserCode);
                return 0;
            }

            var planDate = DateOnly.FromDateTime(now);
            var workingDeptIds = _DbContext.WorkingCalendar.AsNoTracking()
                .Where(c => c.TargetDate == planDate && c.IsWorkDay)
                .Select(c => c.DeptId)
                .Distinct()
                .ToList();
            if (workingDeptIds.Count == 0)
                return 0;

            var repairingEqIds = (
                from order in _DbContext.EqRepairOrder.AsNoTracking()
                join req in _DbContext.EqRepairReq.AsNoTracking() on order.EqRepairReqId equals req.EqRepairReqId
                where order.EqRepairOrderStatus != (int)EqRepairOrderStatus.Completed
                select req.EqId)
                .Distinct()
                .ToList();

            return PushDueInspOrders(now, admin.UserId, workingDeptIds, repairingEqIds)
                + PushDueMaintOrders(now, admin.UserId, workingDeptIds, repairingEqIds);
        }

        private int PushDueInspOrders(DateTime now, int createdBy, List<int> workingDeptIds, List<int> repairingEqIds)
        {
            var released = (int)EqSpecStatus.Release;
            var none = (int)EqMaintCycleType.None;
            var specs = _DbContext.EqInspSpec.AsNoTracking()
                .Where(s => s.EqInspSpecStatus == released && s.InspCycleType != none)
                .Select(s => new { s.EqInspSpecId, s.EqClassId, s.InspCycleType, s.CycleValue })
                .ToList()
                .Where(s => EqMaintCycleSchedule.IsDue(s.InspCycleType, s.CycleValue, now))
                .ToList();
            if (specs.Count == 0)
                return 0;

            var minuteStart = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
            var minuteEnd = minuteStart.AddMinutes(1);
            var planDate = DateOnly.FromDateTime(now);
            var created = 0;

            foreach (var spec in specs)
            {
                if (!_DbContext.EqInspItem.Any(i => i.EqInspSpecId == spec.EqInspSpecId))
                    continue;

                var eqIds = _DbContext.Eq.AsNoTracking()
                    .Where(e => e.EqClassId == spec.EqClassId && e.IsEnable && e.DeptId != null && workingDeptIds.Contains(e.DeptId.Value) && !repairingEqIds.Contains(e.EqId))
                    .Select(e => e.EqId)
                    .ToList();
                foreach (var eqId in eqIds)
                {
                    try
                    {
                        var exists = _DbContext.EqInspOrder.Any(o =>
                            o.EqId == eqId
                            && o.EqInspSpecId == spec.EqInspSpecId
                            && o.PlanDate == planDate
                            && o.CreatedAt >= minuteStart
                            && o.CreatedAt < minuteEnd);
                        if (exists)
                            continue;

                        CreateEqInspOrder(new EqInspOrderDto
                        {
                            OrderNO = _SystemMgmtService.GetOrderNo((int)OrderType.EqInspOrder),
                            EqId = eqId,
                            EqInspSpecId = spec.EqInspSpecId,
                            PlanDate = planDate,
                            CreatedBy = createdBy,
                            Memo = SystemGeneratedMemo
                        });
                        created++;
                    }
                    catch (Exception ex)
                    {
                        _Logger.LogError(ex, "定时生成点检单失败 EqId={EqId} EqInspSpecId={EqInspSpecId}", eqId, spec.EqInspSpecId);
                    }
                }
            }

            return created;
        }

        private int PushDueMaintOrders(DateTime now, int createdBy, List<int> workingDeptIds, List<int> repairingEqIds)
        {
            var released = (int)EqSpecStatus.Release;
            var none = (int)EqMaintCycleType.None;
            var specs = _DbContext.EqMaintSpec.AsNoTracking()
                .Where(s => s.EqMaintSpecStatus == released && s.MaintCycleType != none)
                .Select(s => new { s.EqMaintSpecId, s.EqClassId, s.MaintCycleType, s.CycleValue })
                .ToList()
                .Where(s => EqMaintCycleSchedule.IsDue(s.MaintCycleType, s.CycleValue, now))
                .ToList();
            if (specs.Count == 0)
                return 0;

            var minuteStart = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);
            var minuteEnd = minuteStart.AddMinutes(1);
            var planDate = DateOnly.FromDateTime(now);
            var created = 0;

            foreach (var spec in specs)
            {
                if (!_DbContext.EqMaintItem.Any(i => i.EqMaintSpecId == spec.EqMaintSpecId))
                    continue;

                var eqIds = _DbContext.Eq.AsNoTracking()
                    .Where(e => e.EqClassId == spec.EqClassId && e.IsEnable && e.DeptId != null && workingDeptIds.Contains(e.DeptId.Value) && !repairingEqIds.Contains(e.EqId))
                    .Select(e => e.EqId)
                    .ToList();
                foreach (var eqId in eqIds)
                {
                    try
                    {
                        var exists = _DbContext.EqMaintOrder.Any(o =>
                            o.EqId == eqId
                            && o.EqMaintSpecId == spec.EqMaintSpecId
                            && o.PlanDate == planDate
                            && o.CreatedAt >= minuteStart
                            && o.CreatedAt < minuteEnd);
                        if (exists)
                            continue;

                        CreateEqMaintOrder(new EqMaintOrderDto
                        {
                            OrderNO = _SystemMgmtService.GetOrderNo((int)OrderType.EqMaintOrder),
                            EqId = eqId,
                            EqMaintSpecId = spec.EqMaintSpecId,
                            PlanDate = planDate,
                            CreatedBy = createdBy,
                            Memo = SystemGeneratedMemo
                        });
                        created++;
                    }
                    catch (Exception ex)
                    {
                        _Logger.LogError(ex, "定时生成保养单失败 EqId={EqId} EqMaintSpecId={EqMaintSpecId}", eqId, spec.EqMaintSpecId);
                    }
                }
            }

            return created;
        }

        #endregion

        #region Attachment

        private List<AttachmentDto> GetAttachments(string sourceType, int sourceId)
        {
            if (sourceId <= 0) return new List<AttachmentDto>();
            return (from aa in _DbContext.Attachment.AsNoTracking()
                    where aa.SourceType == sourceType && aa.SourceId == sourceId
                    orderby aa.AttachmentId
                    select new AttachmentDto
                    {
                        AttachmentId = aa.AttachmentId,
                        SourceType = aa.SourceType,
                        SourceId = aa.SourceId,
                        ServerPath = aa.ServerPath,
                        FileType = aa.FileType,
                        FileName = aa.FileName,
                        FileMD5 = aa.FileMD5,
                        ServerFileName = aa.ServerFileName,
                        UploadDateTime = aa.UploadDateTime,
                        Memo = aa.Memo
                    }).ToList();
        }

        private void SaveAttachments(string sourceType, int sourceId, IList<AttachmentDto> attachments)
        {
            if (sourceId <= 0 || string.IsNullOrWhiteSpace(sourceType)) return;

            _DbContext.Attachment.RemoveRange(
                _DbContext.Attachment.Where(m => m.SourceType == sourceType && m.SourceId == sourceId));
            _DbContext.SaveChanges();

            if (attachments == null || attachments.Count == 0) return;

            foreach (var item in attachments)
            {
                if (item == null || string.IsNullOrEmpty(item.ServerPath)) continue;
                var fileName = !string.IsNullOrWhiteSpace(item.FileName)
                    ? item.FileName
                    : Path.GetFileNameWithoutExtension(item.ServerPath);
                var fileType = !string.IsNullOrWhiteSpace(item.FileType)
                    ? item.FileType
                    : Path.GetExtension(item.ServerPath);
                var serverFileName = !string.IsNullOrWhiteSpace(item.ServerFileName)
                    ? item.ServerFileName
                    : Path.GetFileNameWithoutExtension(item.ServerPath);

                _DbContext.Attachment.Add(new Attachment
                {
                    AttachmentId = 0,
                    SourceType = sourceType,
                    SourceId = sourceId,
                    ServerPath = item.ServerPath,
                    FileType = fileType ?? "",
                    FileName = fileName ?? "",
                    FileMD5 = item.FileMD5 ?? "",
                    ServerFileName = serverFileName ?? "",
                    UploadDateTime = item.UploadDateTime != default ? item.UploadDateTime : DateTime.Now,
                    Memo = item.Memo ?? "",
                });
            }
            _DbContext.SaveChanges();
        }

        private void DeleteAttachments(string sourceType, int sourceId)
        {
            if (sourceId <= 0 || string.IsNullOrWhiteSpace(sourceType)) return;
            _DbContext.Attachment.RemoveRange(
                _DbContext.Attachment.Where(m => m.SourceType == sourceType && m.SourceId == sourceId));
            _DbContext.SaveChanges();
        }

        #endregion

    }
}
