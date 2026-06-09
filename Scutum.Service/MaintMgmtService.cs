using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    public class MaintMgmtService : IMaintMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly IHttpContextAccessor _HttpContext;

        public MaintMgmtService(ScutumContext context, IOptions<AppSettingArgs> settings, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _Appsetting = settings;
            _HttpContext = httpContext;
        }

        private void EnsureOpUserExists(int userId)
        {
            if (userId <= 0) throw new BusinessException("操作人不能为空，请检查。");
            if (!_DbContext.User.Any(x => x.UserId == userId))
                throw new BusinessException("操作人不存在，请检查。");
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

        public List<Core.EnumEntry<Core.EqRepairPriority, int>> GetEqRepairPriorityList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.EqRepairPriority, int>();

        public List<Core.EnumEntry<Core.InspItemType, int>> GetInspItemTypeList() =>
            Core.EnumHelper.ConvertEnumToEntryList<Core.InspItemType, int>();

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
                    throw new BusinessException("设备分类编码重复，请检查");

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
            catch (Exception ex)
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
                    throw new BusinessException("设备分类不存在，请检查");

                if (_DbContext.EqClass.Any(a => a.EqClassCode == entity.EqClassCode && a.EqClassId != entity.EqClassId))
                    throw new BusinessException("设备分类编码重复，请检查");

                model.EqClassCode = entity.EqClassCode;
                model.EqClassName = entity.EqClassName;
                model.ParentId = entity.ParentId;
                model.Memo = entity.Memo;

                _DbContext.SaveChanges();
            }
            catch (Exception ex)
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
                    throw new BusinessException("设备分类不存在，请检查");

                if (_DbContext.Eq.Any(m => m.EqClassId == id))
                    throw new BusinessException("设备分类下存在设备信息，不允许删除");

                _DbContext.EqClass.Remove(entity);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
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
                    throw new BusinessException("设备分类不存在，请检查");

                return model;
            }
            catch (Exception ex)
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
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Eq

        public List<Core.EnumEntry<Core.EquipmentStatus, int>> GetEqStatusList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.EquipmentStatus, int>();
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
                if (string.IsNullOrWhiteSpace(entity.FailureCode)) throw new BusinessException("故障代码编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.FailureName)) throw new BusinessException("故障代码名称不能为空");
                if (_DbContext.EqFailure.Any(x => x.FailureCode == entity.FailureCode))
                    throw new BusinessException("编码已存在.");

                if (entity.EqClassId.HasValue && entity.EqClassId > 0 &&
                    !_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("设备分类不存在，请检查");

                var model = new EqFailure
                {
                    FailureCode = entity.FailureCode,
                    FailureName = entity.FailureName,
                    EqClassId = entity.EqClassId > 0 ? entity.EqClassId : null,
                    Severity = entity.Severity > 0 ? entity.Severity : (int)DefectSeverity.Major,
                    IsEnable = entity.IsEnable,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.EqFailure.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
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
                if (_DbContext.EqFailure.Any(x => x.FailureCode == entity.FailureCode && x.EqFailureId != entity.EqFailureId))
                    throw new BusinessException("编码已存在.");
                if (entity.EqClassId.HasValue && entity.EqClassId > 0 &&
                    !_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("设备分类不存在，请检查");

                model.FailureCode = entity.FailureCode;
                model.FailureName = entity.FailureName;
                model.EqClassId = entity.EqClassId > 0 ? entity.EqClassId : null;
                model.Severity = entity.Severity > 0 ? entity.Severity : model.Severity;
                model.IsEnable = entity.IsEnable;
                model.Memo = entity.Memo ?? "";
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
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
                    throw new BusinessException("故障代码已被维修申请引用，不能删除");
                _DbContext.EqFailure.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqFailureDto GetEqFailureById(int id)
        {
            var query = from a in _DbContext.EqFailure.AsNoTracking()
                        join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId into cls
                        from c in cls.DefaultIfEmpty()
                        where a.EqFailureId == id
                        select new EqFailureDto
                        {
                            EqFailureId = a.EqFailureId,
                            FailureCode = a.FailureCode,
                            FailureName = a.FailureName,
                            EqClassId = a.EqClassId,
                            EqClassCode = c.EqClassCode,
                            EqClassName = c.EqClassName,
                            Severity = a.Severity,
                            IsEnable = a.IsEnable,
                            Memo = a.Memo
                        };
            return query.FirstOrDefault();
        }

        public QueryResult<EqFailureDto> GetEqFailureList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqFailure.AsNoTracking()
                        join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId into cls
                        from c in cls.DefaultIfEmpty()
                        select new EqFailureDto
                        {
                            EqFailureId = a.EqFailureId,
                            FailureCode = a.FailureCode,
                            FailureName = a.FailureName,
                            EqClassId = a.EqClassId,
                            EqClassCode = c.EqClassCode,
                            EqClassName = c.EqClassName,
                            Severity = a.Severity,
                            IsEnable = a.IsEnable,
                            Memo = a.Memo
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        #endregion

        #region EqInspSpec

        private static EqInspSpecItem MapEqInspSpecItem(EqInspSpecItemDto item, int specId)
        {
            return new EqInspSpecItem
            {
                EqInspSpecId = specId,
                InspItemType = item.InspItemType,
                InspItemSn = item.InspItemSn,
                InspItemName = item.InspItemName ?? "",
                ValueType = item.ValueType > 0 ? item.ValueType : (int)InspValueType.String,
                ValuePrecision = item.ValuePrecision,
                NominalValue = item.NominalValue ?? "",
                LslValue = item.LslValue ?? "",
                UslValue = item.UslValue ?? "",
                InspMethodDesc = item.InspMethodDesc ?? "",
                IsRequired = item.IsRequired,
                Memo = item.Memo ?? ""
            };
        }

        private static void ApplyEqInspSpecItem(EqInspSpecItem target, EqInspSpecItemDto item)
        {
            target.InspItemType = item.InspItemType;
            target.InspItemSn = item.InspItemSn;
            target.InspItemName = item.InspItemName ?? "";
            target.ValueType = item.ValueType > 0 ? item.ValueType : target.ValueType;
            target.ValuePrecision = item.ValuePrecision;
            target.NominalValue = item.NominalValue ?? "";
            target.LslValue = item.LslValue ?? "";
            target.UslValue = item.UslValue ?? "";
            target.InspMethodDesc = item.InspMethodDesc ?? "";
            target.IsRequired = item.IsRequired;
            target.Memo = item.Memo ?? "";
        }

        public int CreateEqInspSpec(EqInspSpecDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("点检规程数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.SpecCode)) throw new BusinessException("规程编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.SpecName)) throw new BusinessException("规程名称不能为空");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("设备分类不存在，请检查");
                EnsureOpUserExists(entity.OpUserId);

                var version = entity.SpecVersion ?? "";
                if (_DbContext.EqInspSpec.Any(x => x.SpecCode == entity.SpecCode && x.SpecVersion == version))
                    throw new BusinessException("编码已存在.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = entity.OpDateTime != default ? entity.OpDateTime : DateTime.Now;
                    var spec = new EqInspSpec
                    {
                        EqClassId = entity.EqClassId,
                        SpecCode = entity.SpecCode,
                        SpecName = entity.SpecName,
                        SpecVersion = version,
                        InspCycleType = entity.InspCycleType > 0 ? entity.InspCycleType : (int)EqMaintCycleType.Daily,
                        CycleValue = entity.CycleValue > 0 ? entity.CycleValue : 1,
                        EqInspSpecStatus = (int)EqSpecStatus.Design,
                        DesignedAt = now,
                        DesignedBy = entity.OpUserId,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqInspSpec.Add(spec);
                    _DbContext.SaveChanges();

                    if (entity.EqInspSpecItem != null)
                    {
                        foreach (var item in entity.EqInspSpecItem)
                        {
                            if (item == null) continue;
                            _DbContext.EqInspSpecItem.Add(MapEqInspSpecItem(item, spec.EqInspSpecId));
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return spec.EqInspSpecId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateEqInspSpec(EqInspSpecDto entity)
        {
            try
            {
                if (entity == null || entity.EqInspSpecId <= 0) throw new BusinessException("数据无效");
                var spec = _DbContext.EqInspSpec.Include(x => x.EqInspSpecItem)
                    .FirstOrDefault(x => x.EqInspSpecId == entity.EqInspSpecId);
                if (spec == null) throw new BusinessException("未找到记录.");
                if (spec.EqInspSpecStatus != (int)EqSpecStatus.Design)
                    throw new BusinessException("只有设计状态的点检规程才能修改");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("设备分类不存在，请检查");

                var version = entity.SpecVersion ?? spec.SpecVersion;
                if (_DbContext.EqInspSpec.Any(x => x.SpecCode == entity.SpecCode && x.SpecVersion == version && x.EqInspSpecId != entity.EqInspSpecId))
                    throw new BusinessException("编码已存在.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    spec.EqClassId = entity.EqClassId;
                    spec.SpecCode = entity.SpecCode;
                    spec.SpecName = entity.SpecName;
                    spec.SpecVersion = version;
                    spec.InspCycleType = entity.InspCycleType > 0 ? entity.InspCycleType : spec.InspCycleType;
                    spec.CycleValue = entity.CycleValue > 0 ? entity.CycleValue : spec.CycleValue;
                    spec.Memo = entity.Memo ?? "";

                    foreach (var old in spec.EqInspSpecItem.ToList())
                    {
                        if (entity.EqInspSpecItem == null || !entity.EqInspSpecItem.Any(x => x.EqInspSpecItemId == old.EqInspSpecItemId && old.EqInspSpecItemId > 0))
                            _DbContext.EqInspSpecItem.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    if (entity.EqInspSpecItem != null)
                    {
                        foreach (var item in entity.EqInspSpecItem)
                        {
                            if (item == null) continue;
                            var existing = item.EqInspSpecItemId > 0
                                ? spec.EqInspSpecItem.FirstOrDefault(x => x.EqInspSpecItemId == item.EqInspSpecItemId)
                                : null;
                            if (existing == null)
                                _DbContext.EqInspSpecItem.Add(MapEqInspSpecItem(item, spec.EqInspSpecId));
                            else
                                ApplyEqInspSpecItem(existing, item);
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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
                        throw new BusinessException("点检规程已被点检单引用，不能删除");

                    _DbContext.EqInspSpecItem.RemoveRange(_DbContext.EqInspSpecItem.Where(x => x.EqInspSpecId == id));
                    _DbContext.EqInspSpec.Remove(spec);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqInspSpecDto GetEqInspSpecById(int id)
        {
            var spec = _DbContext.EqInspSpec.AsNoTracking()
                .Include(x => x.EqClass)
                .Include(x => x.EqInspSpecItem)
                .FirstOrDefault(x => x.EqInspSpecId == id);
            if (spec == null) return null;

            return new EqInspSpecDto
            {
                EqInspSpecId = spec.EqInspSpecId,
                EqClassId = spec.EqClassId,
                EqClassCode = spec.EqClass?.EqClassCode,
                EqClassName = spec.EqClass?.EqClassName,
                SpecCode = spec.SpecCode,
                SpecName = spec.SpecName,
                SpecVersion = spec.SpecVersion,
                InspCycleType = spec.InspCycleType,
                CycleValue = spec.CycleValue,
                EqInspSpecStatus = spec.EqInspSpecStatus,
                Memo = spec.Memo,
                OpUserId = spec.DesignedBy,
                OpDateTime = spec.DesignedAt,
                EqInspSpecItem = spec.EqInspSpecItem.OrderBy(x => x.InspItemSn).Select(x => new EqInspSpecItemDto
                {
                    EqInspSpecItemId = x.EqInspSpecItemId,
                    EqInspSpecId = x.EqInspSpecId,
                    InspItemType = x.InspItemType,
                    InspItemSn = x.InspItemSn,
                    InspItemName = x.InspItemName,
                    ValueType = x.ValueType,
                    ValuePrecision = x.ValuePrecision,
                    NominalValue = x.NominalValue,
                    LslValue = x.LslValue,
                    UslValue = x.UslValue,
                    InspMethodDesc = x.InspMethodDesc,
                    IsRequired = x.IsRequired,
                    Memo = x.Memo
                }).ToList()
            };
        }

        public QueryResult<EqInspSpecDto> GetEqInspSpecList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqInspSpec.AsNoTracking()
                        join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId
                        select new EqInspSpecDto
                        {
                            EqInspSpecId = a.EqInspSpecId,
                            EqClassId = a.EqClassId,
                            EqClassCode = c.EqClassCode,
                            EqClassName = c.EqClassName,
                            SpecCode = a.SpecCode,
                            SpecName = a.SpecName,
                            SpecVersion = a.SpecVersion,
                            InspCycleType = a.InspCycleType,
                            CycleValue = a.CycleValue,
                            EqInspSpecStatus = a.EqInspSpecStatus,
                            Memo = a.Memo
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
                    var spec = _DbContext.EqInspSpec.Include(x => x.EqInspSpecItem).FirstOrDefault(x => x.EqInspSpecId == id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqInspSpecStatus != (int)EqSpecStatus.Design)
                        throw new BusinessException("只有设计状态的点检规程才能审核");
                    if (!spec.EqInspSpecItem.Any())
                        throw new BusinessException("点检规程未维护检验项目，不能审核");

                    spec.EqInspSpecStatus = (int)EqSpecStatus.Review;
                    spec.ReviewedAt = DateTime.Now;
                    spec.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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
            catch (Exception ex)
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
                    var spec = _DbContext.EqInspSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqInspSpecStatus != (int)EqSpecStatus.Review)
                        throw new BusinessException("只有审核状态的点检规程才能发布");

                    spec.EqInspSpecStatus = (int)EqSpecStatus.Release;
                    spec.ReleasedAt = DateTime.Now;
                    spec.ReleasedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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

                    spec.EqInspSpecStatus = (int)EqSpecStatus.Review;
                    spec.ReleasedAt = null;
                    spec.ReleasedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region EqMaintSpec

        private static EqMaintSpecItem MapEqMaintSpecItem(EqMaintSpecItemDto item, int specId)
        {
            return new EqMaintSpecItem
            {
                EqMaintSpecId = specId,
                MaintItemSn = item.MaintItemSn,
                MaintItemName = item.MaintItemName ?? "",
                MaintStandard = item.MaintStandard ?? "",
                EstHours = item.EstHours,
                ToolMaterialDesc = item.ToolMaterialDesc ?? "",
                Memo = item.Memo ?? ""
            };
        }

        private static void ApplyEqMaintSpecItem(EqMaintSpecItem target, EqMaintSpecItemDto item)
        {
            target.MaintItemSn = item.MaintItemSn;
            target.MaintItemName = item.MaintItemName ?? "";
            target.MaintStandard = item.MaintStandard ?? "";
            target.EstHours = item.EstHours;
            target.ToolMaterialDesc = item.ToolMaterialDesc ?? "";
            target.Memo = item.Memo ?? "";
        }

        public int CreateEqMaintSpec(EqMaintSpecDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("保养规程数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.SpecCode)) throw new BusinessException("规程编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.SpecName)) throw new BusinessException("规程名称不能为空");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("未找到设备组.");
                EnsureOpUserExists(entity.OpUserId);

                var version = entity.SpecVersion ?? "";
                if (_DbContext.EqMaintSpec.Any(x => x.SpecCode == entity.SpecCode && x.SpecVersion == version))
                    throw new BusinessException("编码已存在.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = entity.OpDateTime != default ? entity.OpDateTime : DateTime.Now;
                    var spec = new EqMaintSpec
                    {
                        EqClassId = entity.EqClassId,
                        SpecCode = entity.SpecCode,
                        SpecName = entity.SpecName,
                        SpecVersion = version,
                        MaintCycleType = entity.MaintCycleType > 0 ? entity.MaintCycleType : (int)EqMaintCycleType.Daily,
                        CycleValue = entity.CycleValue > 0 ? entity.CycleValue : 1,
                        EqMaintSpecStatus = (int)EqSpecStatus.Design,
                        DesignedAt = now,
                        DesignedBy = entity.OpUserId,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqMaintSpec.Add(spec);
                    _DbContext.SaveChanges();

                    if (entity.EqMaintSpecItem != null)
                    {
                        foreach (var item in entity.EqMaintSpecItem)
                        {
                            if (item == null) continue;
                            _DbContext.EqMaintSpecItem.Add(MapEqMaintSpecItem(item, spec.EqMaintSpecId));
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return spec.EqMaintSpecId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateEqMaintSpec(EqMaintSpecDto entity)
        {
            try
            {
                if (entity == null || entity.EqMaintSpecId <= 0) throw new BusinessException("数据无效");
                var spec = _DbContext.EqMaintSpec.Include(x => x.EqMaintSpecItem)
                    .FirstOrDefault(x => x.EqMaintSpecId == entity.EqMaintSpecId);
                if (spec == null) throw new BusinessException("未找到记录.");
                if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Design)
                    throw new BusinessException("只有设计状态的保养规程才能修改");
                if (entity.EqClassId <= 0) throw new BusinessException("设备分类不能为空");
                if (!_DbContext.EqClass.Any(x => x.EqClassId == entity.EqClassId))
                    throw new BusinessException("未找到设备组.");

                var version = entity.SpecVersion ?? spec.SpecVersion;
                if (_DbContext.EqMaintSpec.Any(x => x.SpecCode == entity.SpecCode && x.SpecVersion == version && x.EqMaintSpecId != entity.EqMaintSpecId))
                    throw new BusinessException("编码已存在.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    spec.EqClassId = entity.EqClassId;
                    spec.SpecCode = entity.SpecCode;
                    spec.SpecName = entity.SpecName;
                    spec.SpecVersion = version;
                    spec.MaintCycleType = entity.MaintCycleType > 0 ? entity.MaintCycleType : spec.MaintCycleType;
                    spec.CycleValue = entity.CycleValue > 0 ? entity.CycleValue : spec.CycleValue;
                    spec.Memo = entity.Memo ?? "";

                    foreach (var old in spec.EqMaintSpecItem.ToList())
                    {
                        if (entity.EqMaintSpecItem == null || !entity.EqMaintSpecItem.Any(x => x.EqMaintSpecItemId == old.EqMaintSpecItemId && old.EqMaintSpecItemId > 0))
                            _DbContext.EqMaintSpecItem.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    if (entity.EqMaintSpecItem != null)
                    {
                        foreach (var item in entity.EqMaintSpecItem)
                        {
                            if (item == null) continue;
                            var existing = item.EqMaintSpecItemId > 0
                                ? spec.EqMaintSpecItem.FirstOrDefault(x => x.EqMaintSpecItemId == item.EqMaintSpecItemId)
                                : null;
                            if (existing == null)
                                _DbContext.EqMaintSpecItem.Add(MapEqMaintSpecItem(item, spec.EqMaintSpecId));
                            else
                                ApplyEqMaintSpecItem(existing, item);
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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
                        throw new BusinessException("保养规程已被保养单引用，不能删除");

                    _DbContext.EqMaintSpecItem.RemoveRange(_DbContext.EqMaintSpecItem.Where(x => x.EqMaintSpecId == id));
                    _DbContext.EqMaintSpec.Remove(spec);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqMaintSpecDto GetEqMaintSpecById(int id)
        {
            var spec = _DbContext.EqMaintSpec.AsNoTracking()
                .Include(x => x.EqClass)
                .Include(x => x.EqMaintSpecItem)
                .FirstOrDefault(x => x.EqMaintSpecId == id);
            if (spec == null) return null;

            return new EqMaintSpecDto
            {
                EqMaintSpecId = spec.EqMaintSpecId,
                EqClassId = spec.EqClassId,
                EqClassCode = spec.EqClass?.EqClassCode,
                EqClassName = spec.EqClass?.EqClassName,
                SpecCode = spec.SpecCode,
                SpecName = spec.SpecName,
                SpecVersion = spec.SpecVersion,
                MaintCycleType = spec.MaintCycleType,
                CycleValue = spec.CycleValue,
                EqMaintSpecStatus = spec.EqMaintSpecStatus,
                Memo = spec.Memo,
                OpUserId = spec.DesignedBy,
                OpDateTime = spec.DesignedAt,
                EqMaintSpecItem = spec.EqMaintSpecItem.OrderBy(x => x.MaintItemSn).Select(x => new EqMaintSpecItemDto
                {
                    EqMaintSpecItemId = x.EqMaintSpecItemId,
                    EqMaintSpecId = x.EqMaintSpecId,
                    MaintItemSn = x.MaintItemSn,
                    MaintItemName = x.MaintItemName,
                    MaintStandard = x.MaintStandard,
                    EstHours = x.EstHours,
                    ToolMaterialDesc = x.ToolMaterialDesc,
                    Memo = x.Memo
                }).ToList()
            };
        }

        public QueryResult<EqMaintSpecDto> GetEqMaintSpecList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqMaintSpec.AsNoTracking()
                        join c in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals c.EqClassId
                        select new EqMaintSpecDto
                        {
                            EqMaintSpecId = a.EqMaintSpecId,
                            EqClassId = a.EqClassId,
                            EqClassCode = c.EqClassCode,
                            EqClassName = c.EqClassName,
                            SpecCode = a.SpecCode,
                            SpecName = a.SpecName,
                            SpecVersion = a.SpecVersion,
                            MaintCycleType = a.MaintCycleType,
                            CycleValue = a.CycleValue,
                            EqMaintSpecStatus = a.EqMaintSpecStatus,
                            Memo = a.Memo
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
                    var spec = _DbContext.EqMaintSpec.Include(x => x.EqMaintSpecItem).FirstOrDefault(x => x.EqMaintSpecId == id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Design)
                        throw new BusinessException("只有设计状态的保养规程才能审核");
                    if (!spec.EqMaintSpecItem.Any())
                        throw new BusinessException("保养规程未维护保养项目，不能审核");

                    spec.EqMaintSpecStatus = (int)EqSpecStatus.Review;
                    spec.ReviewedAt = DateTime.Now;
                    spec.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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
            catch (Exception ex)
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
                    var spec = _DbContext.EqMaintSpec.Find(id);
                    if (spec == null) throw new BusinessException("未找到记录.");
                    if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Review)
                        throw new BusinessException("只有审核状态的保养规程才能发布");

                    spec.EqMaintSpecStatus = (int)EqSpecStatus.Release;
                    spec.ReleasedAt = DateTime.Now;
                    spec.ReleasedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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

                    spec.EqMaintSpecStatus = (int)EqSpecStatus.Review;
                    spec.ReleasedAt = null;
                    spec.ReleasedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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
            catch (Exception ex)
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
                OrderNo = order.OrderNo,
                EqId = order.EqId,
                EqCode = order.Eq?.EqCode,
                EqName = order.Eq?.EqName,
                EqInspSpecId = order.EqInspSpecId,
                SpecCode = order.EqInspSpec?.SpecCode,
                SpecName = order.EqInspSpec?.SpecName,
                PlanDate = order.PlanDate,
                EqInspOrderStatus = order.EqInspOrderStatus,
                ExecutorId = order.ExecutorId,
                ExecutorName = order.Executor?.UserName,
                StartedAt = order.StartedAt,
                CompletedAt = order.CompletedAt,
                ClosedAt = order.ClosedAt,
                CreatedBy = order.CreatedBy,
                CreatedByName = order.CreatedByNavigation?.UserName,
                CreatedAt = order.CreatedAt,
                Memo = order.Memo,
                EqInspOrderDetail = order.EqInspOrderDetail.OrderBy(x => x.InspItemSn).Select(d => new EqInspOrderDetailDto
                {
                    EqInspOrderDetailId = d.EqInspOrderDetailId,
                    EqInspOrderId = d.EqInspOrderId,
                    EqInspSpecItemId = d.EqInspSpecItemId,
                    InspItemSn = d.InspItemSn,
                    InspItemName = d.InspItemName,
                    ItemValue = d.ItemValue,
                    InspResult = d.InspResult,
                    Remark = d.Remark
                }).ToList()
            };
        }

        public int CreateEqInspOrder(EqInspOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("点检单数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.OrderNo)) throw new BusinessException("点检单号不能为空");
                if (entity.EqId <= 0) throw new BusinessException("设备不能为空");
                if (entity.EqInspSpecId <= 0) throw new BusinessException("点检规程不能为空");
                EnsureOpUserExists(entity.OpUserId > 0 ? entity.OpUserId : entity.CreatedBy);
                var userId = entity.OpUserId > 0 ? entity.OpUserId : entity.CreatedBy;

                if (_DbContext.EqInspOrder.Any(x => x.OrderNo == entity.OrderNo))
                    throw new BusinessException("点检单号已存在");

                var eq = _DbContext.Eq.Find(entity.EqId);
                if (eq == null) throw new BusinessException("未找到设备.");

                var spec = _DbContext.EqInspSpec.Include(x => x.EqInspSpecItem)
                    .FirstOrDefault(x => x.EqInspSpecId == entity.EqInspSpecId);
                if (spec == null) throw new BusinessException("未找到点检规程");
                if (spec.EqInspSpecStatus != (int)EqSpecStatus.Release)
                    throw new BusinessException("只有已发布的点检规程才能创建点检单");
                if (spec.EqClassId != eq.EqClassId)
                    throw new BusinessException("点检规程与设备分类不匹配");
                if (!spec.EqInspSpecItem.Any())
                    throw new BusinessException("点检规程未维护检验项目");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = DateTime.Now;
                    var order = new EqInspOrder
                    {
                        OrderNo = entity.OrderNo,
                        EqId = entity.EqId,
                        EqInspSpecId = entity.EqInspSpecId,
                        PlanDate = entity.PlanDate != default ? entity.PlanDate : DateOnly.FromDateTime(now),
                        EqInspOrderStatus = (int)EqInspOrderStatus.Created,
                        ExecutorId = entity.ExecutorId > 0 ? entity.ExecutorId : null,
                        CreatedAt = now,
                        CreatedBy = userId,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqInspOrder.Add(order);
                    _DbContext.SaveChanges();

                    foreach (var item in spec.EqInspSpecItem.OrderBy(x => x.InspItemSn))
                    {
                        _DbContext.EqInspOrderDetail.Add(new EqInspOrderDetail
                        {
                            EqInspOrderId = order.EqInspOrderId,
                            EqInspSpecItemId = item.EqInspSpecItemId,
                            InspItemSn = item.InspItemSn,
                            InspItemName = item.InspItemName,
                            ItemValue = "",
                            InspResult = (int)InspResult.NotInspected,
                            Remark = ""
                        });
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return order.EqInspOrderId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateEqInspOrder(EqInspOrderDto entity)
        {
            try
            {
                if (entity == null || entity.EqInspOrderId <= 0) throw new BusinessException("数据无效");
                var order = _DbContext.EqInspOrder.Include(x => x.EqInspOrderDetail)
                    .FirstOrDefault(x => x.EqInspOrderId == entity.EqInspOrderId);
                if (order == null) throw new BusinessException("未找到任何记录.");
                if (order.EqInspOrderStatus != (int)EqInspOrderStatus.Created &&
                    order.EqInspOrderStatus != (int)EqInspOrderStatus.InProcess)
                    throw new BusinessException("当前状态不允许修改点检单");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    order.PlanDate = entity.PlanDate != default ? entity.PlanDate : order.PlanDate;
                    order.ExecutorId = entity.ExecutorId > 0 ? entity.ExecutorId : order.ExecutorId;
                    order.Memo = entity.Memo ?? order.Memo;

                    if (entity.EqInspOrderDetail != null)
                    {
                        foreach (var item in entity.EqInspOrderDetail)
                        {
                            if (item == null) continue;
                            var detail = item.EqInspOrderDetailId > 0
                                ? order.EqInspOrderDetail.FirstOrDefault(x => x.EqInspOrderDetailId == item.EqInspOrderDetailId)
                                : null;
                            if (detail == null) continue;
                            detail.ItemValue = item.ItemValue ?? "";
                            detail.InspResult = item.InspResult;
                            detail.Remark = item.Remark ?? "";
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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
                    if (order.EqInspOrderStatus != (int)EqInspOrderStatus.Created)
                        throw new BusinessException("不在建立状态，不能删除.");

                    _DbContext.EqInspOrderDetail.RemoveRange(_DbContext.EqInspOrderDetail.Where(x => x.EqInspOrderId == id));
                    _DbContext.EqInspOrder.Remove(order);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqInspOrderDto GetEqInspOrderById(int id)
        {
            var order = _DbContext.EqInspOrder.AsNoTracking()
                .Include(x => x.Eq)
                .Include(x => x.EqInspSpec)
                .Include(x => x.Executor)
                .Include(x => x.CreatedByNavigation)
                .Include(x => x.EqInspOrderDetail)
                .FirstOrDefault(x => x.EqInspOrderId == id);
            return order == null ? null : BuildEqInspOrderDto(order);
        }

        public QueryResult<EqInspOrderDto> GetEqInspOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqInspOrder.AsNoTracking()
                        join e in _DbContext.Eq.AsNoTracking() on a.EqId equals e.EqId
                        join s in _DbContext.EqInspSpec.AsNoTracking() on a.EqInspSpecId equals s.EqInspSpecId
                        join u in _DbContext.User.AsNoTracking() on a.CreatedBy equals u.UserId into cu
                        from u in cu.DefaultIfEmpty()
                        join ex in _DbContext.User.AsNoTracking() on a.ExecutorId equals ex.UserId into eu
                        from ex in eu.DefaultIfEmpty()
                        select new EqInspOrderDto
                        {
                            EqInspOrderId = a.EqInspOrderId,
                            OrderNo = a.OrderNo,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqInspSpecId = a.EqInspSpecId,
                            SpecCode = s.SpecCode,
                            SpecName = s.SpecName,
                            PlanDate = a.PlanDate,
                            EqInspOrderStatus = a.EqInspOrderStatus,
                            ExecutorId = a.ExecutorId,
                            ExecutorName = ex.UserName,
                            StartedAt = a.StartedAt,
                            CompletedAt = a.CompletedAt,
                            ClosedAt = a.ClosedAt,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = u.UserName,
                            CreatedAt = a.CreatedAt,
                            Memo = a.Memo
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void StartEqInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqInspOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqInspOrderStatus != (int)EqInspOrderStatus.Created)
                        throw new BusinessException("不是新建状态，不能开始点检");

                    order.EqInspOrderStatus = (int)EqInspOrderStatus.InProcess;
                    order.ExecutorId = userId;
                    order.StartedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CompleteEqInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqInspOrder.Include(x => x.EqInspOrderDetail)
                        .FirstOrDefault(x => x.EqInspOrderId == id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqInspOrderStatus != (int)EqInspOrderStatus.InProcess)
                        throw new BusinessException("不是执行中状态，不能完成点检");

                    order.EqInspOrderStatus = (int)EqInspOrderStatus.Completed;
                    order.CompletedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CloseEqInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqInspOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqInspOrderStatus == (int)EqInspOrderStatus.Closed)
                        throw new BusinessException("点检单已关闭");
                    if (order.EqInspOrderStatus != (int)EqInspOrderStatus.Completed)
                        throw new BusinessException("只有已完成状态的点检单才能关闭");

                    order.EqInspOrderStatus = (int)EqInspOrderStatus.Closed;
                    order.ClosedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region EqMaintOrder

        private EqMaintOrderDto BuildEqMaintOrderDto(EqMaintOrder order)
        {
            return new EqMaintOrderDto
            {
                EqMaintOrderId = order.EqMaintOrderId,
                OrderNo = order.OrderNo,
                EqId = order.EqId,
                EqCode = order.Eq?.EqCode,
                EqName = order.Eq?.EqName,
                EqMaintSpecId = order.EqMaintSpecId,
                SpecCode = order.EqMaintSpec?.SpecCode,
                SpecName = order.EqMaintSpec?.SpecName,
                PlanDate = order.PlanDate,
                EqMaintOrderStatus = order.EqMaintOrderStatus,
                ExecutorId = order.ExecutorId,
                ExecutorName = order.Executor?.UserName,
                StartedAt = order.StartedAt,
                CompletedAt = order.CompletedAt,
                ClosedAt = order.ClosedAt,
                CreatedBy = order.CreatedBy,
                CreatedByName = order.CreatedByNavigation?.UserName,
                CreatedAt = order.CreatedAt,
                Memo = order.Memo,
                EqMaintOrderDetail = order.EqMaintOrderDetail.OrderBy(x => x.MaintItemSn).Select(d => new EqMaintOrderDetailDto
                {
                    EqMaintOrderDetailId = d.EqMaintOrderDetailId,
                    EqMaintOrderId = d.EqMaintOrderId,
                    EqMaintSpecItemId = d.EqMaintSpecItemId,
                    MaintItemSn = d.MaintItemSn,
                    MaintItemName = d.MaintItemName,
                    DoneFlag = d.DoneFlag,
                    Remark = d.Remark
                }).ToList()
            };
        }

        public int CreateEqMaintOrder(EqMaintOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("保养单数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.OrderNo)) throw new BusinessException("保养单号不能为空");
                if (entity.EqId <= 0) throw new BusinessException("设备不能为空");
                if (entity.EqMaintSpecId <= 0) throw new BusinessException("保养规程不能为空");
                EnsureOpUserExists(entity.OpUserId > 0 ? entity.OpUserId : entity.CreatedBy);
                var userId = entity.OpUserId > 0 ? entity.OpUserId : entity.CreatedBy;

                if (_DbContext.EqMaintOrder.Any(x => x.OrderNo == entity.OrderNo))
                    throw new BusinessException("编码已存在.");

                var eq = _DbContext.Eq.Find(entity.EqId);
                if (eq == null) throw new BusinessException("未找到设备.");

                var spec = _DbContext.EqMaintSpec.Include(x => x.EqMaintSpecItem)
                    .FirstOrDefault(x => x.EqMaintSpecId == entity.EqMaintSpecId);
                if (spec == null) throw new BusinessException("未找到保养规程");
                if (spec.EqMaintSpecStatus != (int)EqSpecStatus.Release)
                    throw new BusinessException("只有已发布的保养规程才能创建保养单");
                if (spec.EqClassId != eq.EqClassId)
                    throw new BusinessException("保养规程与设备分类不匹配");
                if (!spec.EqMaintSpecItem.Any())
                    throw new BusinessException("保养规程未维护保养项目");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = DateTime.Now;
                    var order = new EqMaintOrder
                    {
                        OrderNo = entity.OrderNo,
                        EqId = entity.EqId,
                        EqMaintSpecId = entity.EqMaintSpecId,
                        PlanDate = entity.PlanDate != default ? entity.PlanDate : DateOnly.FromDateTime(now),
                        EqMaintOrderStatus = (int)EqMaintOrderStatus.Created,
                        ExecutorId = entity.ExecutorId > 0 ? entity.ExecutorId : null,
                        CreatedAt = now,
                        CreatedBy = userId,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqMaintOrder.Add(order);
                    _DbContext.SaveChanges();

                    foreach (var item in spec.EqMaintSpecItem.OrderBy(x => x.MaintItemSn))
                    {
                        _DbContext.EqMaintOrderDetail.Add(new EqMaintOrderDetail
                        {
                            EqMaintOrderId = order.EqMaintOrderId,
                            EqMaintSpecItemId = item.EqMaintSpecItemId,
                            MaintItemSn = item.MaintItemSn,
                            MaintItemName = item.MaintItemName,
                            DoneFlag = false,
                            Remark = ""
                        });
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return order.EqMaintOrderId;
                }
            }
            catch (Exception ex)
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
                    throw new BusinessException("当前状态不允许修改保养单");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    order.PlanDate = entity.PlanDate != default ? entity.PlanDate : order.PlanDate;
                    order.ExecutorId = entity.ExecutorId > 0 ? entity.ExecutorId : order.ExecutorId;
                    order.Memo = entity.Memo ?? order.Memo;

                    if (entity.EqMaintOrderDetail != null)
                    {
                        foreach (var item in entity.EqMaintOrderDetail)
                        {
                            if (item == null) continue;
                            var detail = item.EqMaintOrderDetailId > 0
                                ? order.EqMaintOrderDetail.FirstOrDefault(x => x.EqMaintOrderDetailId == item.EqMaintOrderDetailId)
                                : null;
                            if (detail == null) continue;
                            detail.DoneFlag = item.DoneFlag;
                            detail.Remark = item.Remark ?? "";
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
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
                    if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.Created)
                        throw new BusinessException("不在建立状态，不能删除.");

                    _DbContext.EqMaintOrderDetail.RemoveRange(_DbContext.EqMaintOrderDetail.Where(x => x.EqMaintOrderId == id));
                    _DbContext.EqMaintOrder.Remove(order);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqMaintOrderDto GetEqMaintOrderById(int id)
        {
            var order = _DbContext.EqMaintOrder.AsNoTracking()
                .Include(x => x.Eq)
                .Include(x => x.EqMaintSpec)
                .Include(x => x.Executor)
                .Include(x => x.CreatedByNavigation)
                .Include(x => x.EqMaintOrderDetail)
                .FirstOrDefault(x => x.EqMaintOrderId == id);
            return order == null ? null : BuildEqMaintOrderDto(order);
        }

        public QueryResult<EqMaintOrderDto> GetEqMaintOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqMaintOrder.AsNoTracking()
                        join e in _DbContext.Eq.AsNoTracking() on a.EqId equals e.EqId
                        join s in _DbContext.EqMaintSpec.AsNoTracking() on a.EqMaintSpecId equals s.EqMaintSpecId
                        join u in _DbContext.User.AsNoTracking() on a.CreatedBy equals u.UserId into cu
                        from u in cu.DefaultIfEmpty()
                        join ex in _DbContext.User.AsNoTracking() on a.ExecutorId equals ex.UserId into eu
                        from ex in eu.DefaultIfEmpty()
                        select new EqMaintOrderDto
                        {
                            EqMaintOrderId = a.EqMaintOrderId,
                            OrderNo = a.OrderNo,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqMaintSpecId = a.EqMaintSpecId,
                            SpecCode = s.SpecCode,
                            SpecName = s.SpecName,
                            PlanDate = a.PlanDate,
                            EqMaintOrderStatus = a.EqMaintOrderStatus,
                            ExecutorId = a.ExecutorId,
                            ExecutorName = ex.UserName,
                            StartedAt = a.StartedAt,
                            CompletedAt = a.CompletedAt,
                            ClosedAt = a.ClosedAt,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = u.UserName,
                            CreatedAt = a.CreatedAt,
                            Memo = a.Memo
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void StartEqMaintOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqMaintOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到记录.");
                    if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.Created)
                        throw new BusinessException("不是新建状态，不能开始保养");

                    order.EqMaintOrderStatus = (int)EqMaintOrderStatus.InProcess;
                    order.ExecutorId = userId;
                    order.StartedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CompleteEqMaintOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqMaintOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到记录.");
                    if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.InProcess)
                        throw new BusinessException("不是执行中状态，不能完成保养");

                    order.EqMaintOrderStatus = (int)EqMaintOrderStatus.Completed;
                    order.CompletedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CloseEqMaintOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqMaintOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到记录.");
                    if (order.EqMaintOrderStatus == (int)EqMaintOrderStatus.Closed)
                        throw new BusinessException("保养单已关闭");
                    if (order.EqMaintOrderStatus != (int)EqMaintOrderStatus.Completed)
                        throw new BusinessException("只有已完成状态的保养单才能关闭");

                    order.EqMaintOrderStatus = (int)EqMaintOrderStatus.Closed;
                    order.ClosedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region EqRepairReq

        public int CreateEqRepairReq(EqRepairReqDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("维修申请数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.ReqNo)) throw new BusinessException("申请单号不能为空");
                if (entity.EqId <= 0) throw new BusinessException("设备不能为空");
                EnsureOpUserExists(entity.OpUserId > 0 ? entity.OpUserId : entity.CreatedBy);
                var userId = entity.OpUserId > 0 ? entity.OpUserId : entity.CreatedBy;

                if (_DbContext.EqRepairReq.Any(x => x.ReqNo == entity.ReqNo))
                    throw new BusinessException("订单号已存在.");

                if (!_DbContext.Eq.Any(x => x.EqId == entity.EqId))
                    throw new BusinessException("未找到设备.");

                if (entity.EqFailureId.HasValue && entity.EqFailureId > 0 &&
                    !_DbContext.EqFailure.Any(x => x.EqFailureId == entity.EqFailureId))
                    throw new BusinessException("未找到故障代码");

                var model = new EqRepairReq
                {
                    ReqNo = entity.ReqNo,
                    EqId = entity.EqId,
                    EqFailureId = entity.EqFailureId > 0 ? entity.EqFailureId : null,
                    FaultDesc = entity.FaultDesc ?? "",
                    Priority = entity.Priority > 0 ? entity.Priority : (int)EqRepairPriority.Medium,
                    EqRepairReqStatus = (int)EqRepairReqStatus.Created,
                    CreatedAt = DateTime.Now,
                    CreatedBy = userId,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.EqRepairReq.Add(model);
                _DbContext.SaveChanges();
                return model.EqRepairReqId;
            }
            catch (Exception ex)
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

                if (entity.EqFailureId.HasValue && entity.EqFailureId > 0 &&
                    !_DbContext.EqFailure.Any(x => x.EqFailureId == entity.EqFailureId))
                    throw new BusinessException("未找到故障代码");

                model.EqFailureId = entity.EqFailureId > 0 ? entity.EqFailureId : null;
                model.FaultDesc = entity.FaultDesc ?? "";
                model.Priority = entity.Priority > 0 ? entity.Priority : model.Priority;
                model.Memo = entity.Memo ?? "";
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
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
                    throw new BusinessException("维修申请已生成维修单，不能删除");

                _DbContext.EqRepairReq.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqRepairReqDto GetEqRepairReqById(int id)
        {
            var query = from a in _DbContext.EqRepairReq.AsNoTracking()
                        join e in _DbContext.Eq.AsNoTracking() on a.EqId equals e.EqId
                        join f in _DbContext.EqFailure.AsNoTracking() on a.EqFailureId equals f.EqFailureId into ff
                        from f in ff.DefaultIfEmpty()
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuu
                        from cu in cuu.DefaultIfEmpty()
                        join au in _DbContext.User.AsNoTracking() on a.ApprovedBy equals au.UserId into auu
                        from au in auu.DefaultIfEmpty()
                        where a.EqRepairReqId == id
                        select new EqRepairReqDto
                        {
                            EqRepairReqId = a.EqRepairReqId,
                            ReqNo = a.ReqNo,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqFailureId = a.EqFailureId,
                            FailureCode = f.FailureCode,
                            FailureName = f.FailureName,
                            FaultDesc = a.FaultDesc,
                            Priority = a.Priority,
                            EqRepairReqStatus = a.EqRepairReqStatus,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = cu.UserName,
                            CreatedAt = a.CreatedAt,
                            ApprovedBy = a.ApprovedBy,
                            ApprovedByName = au.UserName,
                            ApprovedAt = a.ApprovedAt,
                            Memo = a.Memo
                        };
            return query.FirstOrDefault();
        }

        public QueryResult<EqRepairReqDto> GetEqRepairReqList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqRepairReq.AsNoTracking()
                        join e in _DbContext.Eq.AsNoTracking() on a.EqId equals e.EqId
                        join f in _DbContext.EqFailure.AsNoTracking() on a.EqFailureId equals f.EqFailureId into ff
                        from f in ff.DefaultIfEmpty()
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuu
                        from cu in cuu.DefaultIfEmpty()
                        join au in _DbContext.User.AsNoTracking() on a.ApprovedBy equals au.UserId into auu
                        from au in auu.DefaultIfEmpty()
                        select new EqRepairReqDto
                        {
                            EqRepairReqId = a.EqRepairReqId,
                            ReqNo = a.ReqNo,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            EqFailureId = a.EqFailureId,
                            FailureCode = f.FailureCode,
                            FailureName = f.FailureName,
                            FaultDesc = a.FaultDesc,
                            Priority = a.Priority,
                            EqRepairReqStatus = a.EqRepairReqStatus,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = cu.UserName,
                            CreatedAt = a.CreatedAt,
                            ApprovedBy = a.ApprovedBy,
                            ApprovedByName = au.UserName,
                            ApprovedAt = a.ApprovedAt,
                            Memo = a.Memo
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
            catch (Exception ex)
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
                        throw new BusinessException("维修申请已生成维修单，不能撤审");

                    req.EqRepairReqStatus = (int)EqRepairReqStatus.Created;
                    req.ApprovedAt = null;
                    req.ApprovedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public int CreateEqRepairOrderFromReq(int eqRepairReqId, EqRepairOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("维修单数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.OrderNo)) throw new BusinessException("维修单号不能为空");
                EnsureOpUserExists(entity.OpUserId > 0 ? entity.OpUserId : entity.CreatedBy);
                var userId = entity.OpUserId > 0 ? entity.OpUserId : entity.CreatedBy;

                var req = _DbContext.EqRepairReq.Find(eqRepairReqId);
                if (req == null) throw new BusinessException("未找到记录.");
                if (req.EqRepairReqStatus != (int)EqRepairReqStatus.Approved)
                    throw new BusinessException("只有已审核的维修申请才能生成维修单");
                if (_DbContext.EqRepairOrder.Any(x => x.EqRepairReqId == eqRepairReqId))
                    throw new BusinessException("维修申请已生成维修单");
                if (_DbContext.EqRepairOrder.Any(x => x.OrderNo == entity.OrderNo))
                    throw new BusinessException("维修单号已存在");

                if (entity.AssignTo.HasValue && entity.AssignTo > 0 &&
                    !_DbContext.User.Any(x => x.UserId == entity.AssignTo))
                    throw new BusinessException("未找到审核人.");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = DateTime.Now;
                    var order = new EqRepairOrder
                    {
                        OrderNo = entity.OrderNo,
                        EqRepairReqId = eqRepairReqId,
                        EqId = req.EqId,
                        AssignTo = entity.AssignTo > 0 ? entity.AssignTo : null,
                        RootCause = entity.RootCause ?? "",
                        Solution = entity.Solution ?? "",
                        EqRepairOrderStatus = (int)EqRepairOrderStatus.Created,
                        CreatedAt = now,
                        CreatedBy = userId,
                        Memo = entity.Memo ?? ""
                    };
                    _DbContext.EqRepairOrder.Add(order);

                    req.EqRepairReqStatus = (int)EqRepairReqStatus.Closed;
                    _DbContext.SaveChanges();
                    ts.Commit();
                    return order.EqRepairOrderId;
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region EqRepairOrder

        public void UpdateEqRepairOrder(EqRepairOrderDto entity)
        {
            try
            {
                if (entity == null || entity.EqRepairOrderId <= 0) throw new BusinessException("数据无效");
                var order = _DbContext.EqRepairOrder.Find(entity.EqRepairOrderId);
                if (order == null) throw new BusinessException("未找到任何记录.");
                if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.Created &&
                    order.EqRepairOrderStatus != (int)EqRepairOrderStatus.InRepair)
                    throw new BusinessException("当前状态不允许修改维修单");

                if (entity.AssignTo.HasValue && entity.AssignTo > 0 &&
                    !_DbContext.User.Any(x => x.UserId == entity.AssignTo))
                    throw new BusinessException("未找到审核人.");

                order.AssignTo = entity.AssignTo > 0 ? entity.AssignTo : order.AssignTo;
                order.RootCause = entity.RootCause ?? order.RootCause;
                order.Solution = entity.Solution ?? order.Solution;
                order.Memo = entity.Memo ?? order.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqRepairOrderDto GetEqRepairOrderById(int id)
        {
            var query = from a in _DbContext.EqRepairOrder.AsNoTracking()
                        join r in _DbContext.EqRepairReq.AsNoTracking() on a.EqRepairReqId equals r.EqRepairReqId
                        join e in _DbContext.Eq.AsNoTracking() on a.EqId equals e.EqId
                        join u in _DbContext.User.AsNoTracking() on a.CreatedBy equals u.UserId into cu
                        from u in cu.DefaultIfEmpty()
                        join at in _DbContext.User.AsNoTracking() on a.AssignTo equals at.UserId into atu
                        from at in atu.DefaultIfEmpty()
                        where a.EqRepairOrderId == id
                        select new EqRepairOrderDto
                        {
                            EqRepairOrderId = a.EqRepairOrderId,
                            OrderNo = a.OrderNo,
                            EqRepairReqId = a.EqRepairReqId,
                            ReqNo = r.ReqNo,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            AssignTo = a.AssignTo,
                            AssignToName = at.UserName,
                            RootCause = a.RootCause,
                            Solution = a.Solution,
                            EqRepairOrderStatus = a.EqRepairOrderStatus,
                            StartedAt = a.StartedAt,
                            CompletedAt = a.CompletedAt,
                            ClosedAt = a.ClosedAt,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = u.UserName,
                            CreatedAt = a.CreatedAt,
                            Memo = a.Memo
                        };
            return query.FirstOrDefault();
        }

        public QueryResult<EqRepairOrderDto> GetEqRepairOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.EqRepairOrder.AsNoTracking()
                        join r in _DbContext.EqRepairReq.AsNoTracking() on a.EqRepairReqId equals r.EqRepairReqId
                        join e in _DbContext.Eq.AsNoTracking() on a.EqId equals e.EqId
                        join u in _DbContext.User.AsNoTracking() on a.CreatedBy equals u.UserId into cu
                        from u in cu.DefaultIfEmpty()
                        join at in _DbContext.User.AsNoTracking() on a.AssignTo equals at.UserId into atu
                        from at in atu.DefaultIfEmpty()
                        select new EqRepairOrderDto
                        {
                            EqRepairOrderId = a.EqRepairOrderId,
                            OrderNo = a.OrderNo,
                            EqRepairReqId = a.EqRepairReqId,
                            ReqNo = r.ReqNo,
                            EqId = a.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            AssignTo = a.AssignTo,
                            AssignToName = at.UserName,
                            RootCause = a.RootCause,
                            Solution = a.Solution,
                            EqRepairOrderStatus = a.EqRepairOrderStatus,
                            StartedAt = a.StartedAt,
                            CompletedAt = a.CompletedAt,
                            ClosedAt = a.ClosedAt,
                            CreatedBy = a.CreatedBy,
                            CreatedByName = u.UserName,
                            CreatedAt = a.CreatedAt,
                            Memo = a.Memo
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void StartEqRepairOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.Created)
                        throw new BusinessException("不是新建状态，不能开始维修");

                    order.EqRepairOrderStatus = (int)EqRepairOrderStatus.InRepair;
                    order.AssignTo = order.AssignTo ?? userId;
                    order.StartedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CompleteEqRepairOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.InRepair)
                        throw new BusinessException("不是维修中状态，不能完成维修");

                    order.EqRepairOrderStatus = (int)EqRepairOrderStatus.Completed;
                    order.CompletedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CloseEqRepairOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.EqRepairOrder.Find(id);
                    if (order == null) throw new BusinessException("未找到任何记录.");
                    if (order.EqRepairOrderStatus == (int)EqRepairOrderStatus.Closed)
                        throw new BusinessException("维修单已关闭");
                    if (order.EqRepairOrderStatus != (int)EqRepairOrderStatus.Completed)
                        throw new BusinessException("只有已完成状态的维修单才能关闭");

                    order.EqRepairOrderStatus = (int)EqRepairOrderStatus.Closed;
                    order.ClosedAt = DateTime.Now;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

    }
}