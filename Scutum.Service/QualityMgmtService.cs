using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Erp;
using Scutum.Erp.Models;
using Scutum.Exceptions;
using Scutum.IService;

namespace Scutum.Service
{
    /// <summary>
    /// 质检管理服务
    /// </summary>
    public class QualityMgmtService : IQualityMgmtService
    {
        private readonly ScutumContext _DbContext;
        private readonly ISystemMgmtService _SystemMgmtService;
        private readonly IDigiwinGatewayClient _Erp;
        private readonly DigiwinTiptopOptions _ErpOptions;
        private readonly ILogger<QualityMgmtService> _Logger;

        public QualityMgmtService(ScutumContext context, ISystemMgmtService systemMgmtService, IDigiwinGatewayClient erp,
            DigiwinTiptopOptions erpOptions, ILogger<QualityMgmtService> logger)
        {
            _DbContext = context;
            _SystemMgmtService = systemMgmtService;
            _Erp = erp;
            _ErpOptions = erpOptions;
            _Logger = logger;
        }

        private void EnsureOpUserExists(int userId)
        {
            if (userId <= 0) throw new BusinessException("操作人不能为空，请检查。");
            if (!_DbContext.User.Any(x => x.UserId == userId))
                throw new BusinessException("操作人不存在，请检查。");
        }

        #region 枚举

        public List<InspItemTypeDto> GetInspItemTypeList()
        {
            return _DbContext.InspItemType.Select(m => new InspItemTypeDto
            {
                InspItemTypeId = m.InspItemTypeId,
                InspItemTypeName = m.InspItemTypeName
            }).ToList();
        }

        public List<EnumEntry<InspValueType, int>> GetInspValueTypeList() =>
            EnumHelper.ConvertEnumToEntryList<InspValueType, int>();

        public List<EnumEntry<DefectSeverity, int>> GetDefectSeverityList() =>
            EnumHelper.ConvertEnumToEntryList<DefectSeverity, int>();

        public List<EnumEntry<SipType, int>> GetSipTypeList() =>
            EnumHelper.ConvertEnumToEntryList<SipType, int>();

        public List<EnumEntry<InspType, int>> GetInspTypeList() =>
            EnumHelper.ConvertEnumToEntryList<InspType, int>();

        public List<EnumEntry<SamplingType, int>> GetSamplingTypeList() =>
            EnumHelper.ConvertEnumToEntryList<SamplingType, int>();

        public List<EnumEntry<InspLevel, int>> GetInspLevelList() =>
            EnumHelper.ConvertEnumToEntryList<InspLevel, int>();

        public List<EnumEntry<SipStatus, int>> GetSipStatusList() =>
            EnumHelper.ConvertEnumToEntryList<SipStatus, int>();

        public List<EnumEntry<InspOrderStatus, int>> GetInspOrderStatusList() =>
            EnumHelper.ConvertEnumToEntryList<InspOrderStatus, int>();

        public List<EnumEntry<ControlPlanType, int>> GetControlPlanTypeList() =>
            EnumHelper.ConvertEnumToEntryList<ControlPlanType, int>();

        public List<EnumEntry<ControlPlanStatus, int>> GetControlPlanStatusList() =>
            EnumHelper.ConvertEnumToEntryList<ControlPlanStatus, int>();

        public List<EnumEntry<SamplingPlanStatus, int>> GetSamplingPlanStatusList() =>
            EnumHelper.ConvertEnumToEntryList<SamplingPlanStatus, int>();

        public List<EnumEntry<ControlPlanStage, int>> GetControlPlanStageList() =>
            EnumHelper.ConvertEnumToEntryList<ControlPlanStage, int>();

        public List<EnumEntry<CharacteristicType, int>> GetCharacteristicTypeList() =>
            EnumHelper.ConvertEnumToEntryList<CharacteristicType, int>();

        public List<EnumEntry<InspOrderResult, int>> GetInspOrderResultList() =>
    EnumHelper.ConvertEnumToEntryList<InspOrderResult, int>();

        public List<EnumEntry<InspItemResult, int>> GetInspItemResultList() =>
EnumHelper.ConvertEnumToEntryList<InspItemResult, int>();

        public List<DictionaryDto> GetDefectClass()
        {
            try
            {
                var query = from a in _DbContext.Dictionary.Include(m => m.DictionaryIndex)
                            where a.DictionaryIndex.DictionaryIndexCode == "DefectClass"
                            select new DictionaryDto()
                            {
                                DictionaryId = a.DictionaryId,
                                DictionaryIndexId = a.DictionaryIndexId,
                                DictionaryCode = a.DictionaryCode,
                                DictionaryName = a.DictionaryName
                            };
                return query.ToList();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        #region 缺陷 Defect

        public void CreateDefect(DefectDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("缺陷数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.DefectClass)) throw new BusinessException("缺陷分类不能为空");
                if (string.IsNullOrWhiteSpace(entity.DefectCode)) throw new BusinessException("缺陷编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.DefectName)) throw new BusinessException("缺陷名称不能为空");
                if (_DbContext.Defect.Any(x => x.DefectCode == entity.DefectCode))
                    throw new BusinessException("缺陷编码不能重复");

                if (!_DbContext.Dictionary.Include(m => m.DictionaryIndex).Any(x => x.DictionaryIndex.DictionaryIndexCode == "DefectClass" && x.DictionaryCode == entity.DefectClass))
                    throw new BusinessException("缺陷分类不存在");

                var model = new Defect
                {
                    DefectCode = entity.DefectCode,
                    DefectClass = entity.DefectClass,
                    DefectName = entity.DefectName,
                    Memo = entity.Memo
                };
                _DbContext.Defect.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CreateDefectList(List<DefectDto> entities)
        {
            try
            {
                if (entities == null || entities.Count == 0)
                    throw new BusinessException("缺陷数据不能为空");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var entity in entities)
                    {
                        if (entity == null) throw new BusinessException("缺陷数据不能为空");
                        if (string.IsNullOrWhiteSpace(entity.DefectClass)) throw new BusinessException("缺陷分类不能为空");
                        if (string.IsNullOrWhiteSpace(entity.DefectCode)) throw new BusinessException("缺陷编码不能为空");
                        if (string.IsNullOrWhiteSpace(entity.DefectName)) throw new BusinessException("缺陷名称不能为空");
                        if (_DbContext.Defect.Any(x => x.DefectCode == entity.DefectCode))
                            throw new BusinessException("缺陷编码不能重复");

                        // Excel 填分类名称，按名称校验后落库为字典编码
                        var dict = _DbContext.Dictionary.Include(m => m.DictionaryIndex)
                            .FirstOrDefault(x => x.DictionaryIndex.DictionaryIndexCode == "DefectClass"
                                && x.DictionaryName == entity.DefectClass);
                        if (dict == null)
                            throw new BusinessException("缺陷分类不存在");

                        var model = new Defect
                        {
                            DefectCode = entity.DefectCode,
                            DefectClass = dict.DictionaryCode,
                            DefectName = entity.DefectName,
                            Memo = entity.Memo
                        };
                        _DbContext.Defect.Add(model);
                        _DbContext.SaveChanges();
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateDefect(DefectDto entity)
        {
            try
            {
                if (entity == null || entity.DefectId <= 0) throw new BusinessException("数据无效");
                var model = _DbContext.Defect.Find(entity.DefectId);
                if (model == null) throw new BusinessException("缺陷不存在");
                if (string.IsNullOrWhiteSpace(entity.DefectClass)) throw new BusinessException("缺陷分类不能为空");
                if (string.IsNullOrWhiteSpace(entity.DefectCode)) throw new BusinessException("缺陷编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.DefectName)) throw new BusinessException("缺陷名称不能为空");
                if (_DbContext.Defect.Any(x => x.DefectCode == entity.DefectCode && x.DefectId != entity.DefectId))
                    throw new BusinessException("缺陷编码不能重复");

                if (!_DbContext.Dictionary.Include(m => m.DictionaryIndex).Any(x => x.DictionaryIndex.DictionaryIndexCode == "DefectClass" && x.DictionaryCode == entity.DefectClass))
                    throw new BusinessException("缺陷分类不存在");

                model.DefectClass = entity.DefectClass;
                model.DefectCode = entity.DefectCode;
                model.DefectName = entity.DefectName;
                model.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteDefectById(int id)
        {
            try
            {
                var model = _DbContext.Defect.Find(id);
                if (model == null) throw new BusinessException("缺陷不存在");
                if (_DbContext.ControlPlanDefect.Any(x => x.DefectId == id))
                    throw new BusinessException("缺陷已被控制计划引用，不能删除");
                _DbContext.Defect.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DefectDto GetDefectById(int id)
        {
            var model = _DbContext.Defect.AsNoTracking().FirstOrDefault(x => x.DefectId == id);
            if (model == null) return null;

            var DefectClass = _DbContext.Dictionary.Include(m => m.DictionaryIndex).FirstOrDefault(m => m.DictionaryIndex.DictionaryIndexCode == "DefectClass" && m.DictionaryCode == model.DefectClass);
            return new DefectDto
            {
                DefectId = model.DefectId,
                DefectClass = DefectClass == null ? model.DefectClass : DefectClass.DictionaryName,
                DefectCode = model.DefectCode,
                DefectName = model.DefectName,
                Memo = model.Memo
            };
        }

        public QueryResult<DefectDto> GetDefectList(QueryCondition queryCondition)
        {
            var query = _DbContext.Defect.AsNoTracking()
                .Select(x => new DefectDto
                {
                    DefectId = x.DefectId,
                    DefectClass = _DbContext.Dictionary.Include(m => m.DictionaryIndex).Any(m => m.DictionaryIndex.DictionaryIndexCode == "DefectClass" && m.DictionaryCode == x.DefectClass)
                    ? _DbContext.Dictionary.Include(m => m.DictionaryIndex).First(m => m.DictionaryIndex.DictionaryIndexCode == "DefectClass" && m.DictionaryCode == x.DefectClass).DictionaryName
                    : x.DefectClass,
                    DefectCode = x.DefectCode,
                    DefectName = x.DefectName,
                    Memo = x.Memo
                });

            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        #endregion

        #region 项目类型

        public void CreateInspItemType(InspItemTypeDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.InspItemTypeName)) throw new BusinessException("项目类型名称不能为空");

                if (_DbContext.InspItemType.Any(m => m.InspItemTypeName == entity.InspItemTypeName.Trim()))
                {
                    throw new BusinessException("项目类型名称已存在");
                }

                var model = new InspItemType
                {
                    InspItemTypeName = entity.InspItemTypeName.Trim()
                };
                _DbContext.InspItemType.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateInspItemType(InspItemTypeDto entity)
        {
            try
            {
                if (entity == null || entity.InspItemTypeId <= 0) throw new BusinessException("数据无效");
                var model = _DbContext.InspItemType.Find(entity.InspItemTypeId);
                if (model == null) throw new BusinessException("项目类型不存在");
                if (string.IsNullOrWhiteSpace(entity.InspItemTypeName)) throw new BusinessException("项目类型名称不能为空");
                if (_DbContext.InspItemType.Any(x => x.InspItemTypeName == entity.InspItemTypeName.Trim() && x.InspItemTypeId != entity.InspItemTypeId))
                    throw new BusinessException("项目类型名称不能重复");
                model.InspItemTypeName = entity.InspItemTypeName.Trim();
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteInspItemTypeById(int id)
        {
            try
            {
                var model = _DbContext.InspItemType.Find(id);
                if (model == null) throw new BusinessException("项目类型不存在");
                if (_DbContext.SipInspItem.Any(x => x.InspItemType == id))
                    throw new BusinessException("项目类型已被SIP使用，不能删除");
                _DbContext.InspItemType.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public InspItemTypeDto GetInspItemTypeById(int id)
        {
            var model = _DbContext.InspItemType.AsNoTracking().FirstOrDefault(x => x.InspItemTypeId == id);
            if (model == null) return null;
            return new InspItemTypeDto
            {
                InspItemTypeId = model.InspItemTypeId,
                InspItemTypeName = model.InspItemTypeName,
            };
        }

        public QueryResult<InspItemTypeDto> GetInspItemTypeList(QueryCondition queryCondition)
        {
            var query = _DbContext.InspItemType.AsNoTracking()
                .Select(x => new InspItemTypeDto
                {
                    InspItemTypeId = x.InspItemTypeId,
                    InspItemTypeName = x.InspItemTypeName,
                });

            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        #endregion

        #region 抽样方案 SamplingPlan

        public int CreateSamplingPlan(SamplingPlanDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("抽样方案数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.SamplingPlanNo)) throw new BusinessException("抽样方案编号不能为空");
                if (_DbContext.SamplingPlan.Any(x => x.SamplingPlanNo == entity.SamplingPlanNo))
                    throw new BusinessException("抽样方案编号不能重复");
                EnsureOpUserExists(entity.DesignedBy);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new SamplingPlan
                    {
                        SamplingPlanNo = entity.SamplingPlanNo,
                        SamplingPlanStatus = (int)SamplingPlanStatus.Design,
                        Memo = entity.Memo ?? "",
                        DesignedAt = DateTime.Now,
                        DesignedBy = entity.DesignedBy
                    };
                    _DbContext.SamplingPlan.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.SamplingPlanDetail != null)
                    {
                        foreach (var item in entity.SamplingPlanDetail)
                        {
                            _DbContext.SamplingPlanDetail.Add(new SamplingPlanDetail
                            {
                                SamplingPlanId = model.SamplingPlanId,
                                InspLevel = item.InspLevel > 0 ? item.InspLevel : (int)InspLevel.General2,
                                LotSizeMin = item.LotSizeMin,
                                LotSizeMax = item.LotSizeMax,
                                SampleSize = item.SampleSize,
                                AqlValue = item.AqlValue,
                                AcceptPoint = item.AcceptPoint,
                                RejectPoint = item.RejectPoint
                            });
                        }
                        _DbContext.SaveChanges();
                    }

                    ts.Commit();
                    return model.SamplingPlanId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateSamplingPlan(SamplingPlanDto entity)
        {
            try
            {
                if (entity == null || entity.SamplingPlanId <= 0) throw new BusinessException("数据无效");
                var model = _DbContext.SamplingPlan
                    .Include(x => x.SamplingPlanDetail)
                    .FirstOrDefault(x => x.SamplingPlanId == entity.SamplingPlanId);
                if (model == null) throw new BusinessException("抽样方案不存在");
                if (model.SamplingPlanStatus != (int)SamplingPlanStatus.Design)
                    throw new BusinessException("只有设计状态的抽样方案才能修改");
                if (string.IsNullOrWhiteSpace(entity.SamplingPlanNo)) throw new BusinessException("抽样方案编号不能为空");
                if (_DbContext.SamplingPlan.Any(x => x.SamplingPlanNo == entity.SamplingPlanNo && x.SamplingPlanId != entity.SamplingPlanId))
                    throw new BusinessException("抽样方案编号不能重复");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.SamplingPlanNo = entity.SamplingPlanNo;
                    model.Memo = entity.Memo;

                    foreach (var old in model.SamplingPlanDetail.ToList())
                    {
                        if (entity.SamplingPlanDetail == null || !entity.SamplingPlanDetail.Any(x => x.SamplingPlanDetailId == old.SamplingPlanDetailId))
                            _DbContext.SamplingPlanDetail.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    if (entity.SamplingPlanDetail != null)
                    {
                        foreach (var item in entity.SamplingPlanDetail)
                        {
                            var detail = model.SamplingPlanDetail.FirstOrDefault(x => x.SamplingPlanDetailId == item.SamplingPlanDetailId && item.SamplingPlanDetailId > 0);
                            if (detail == null)
                            {
                                _DbContext.SamplingPlanDetail.Add(new SamplingPlanDetail
                                {
                                    SamplingPlanId = model.SamplingPlanId,
                                    InspLevel = item.InspLevel > 0 ? item.InspLevel : (int)InspLevel.General2,
                                    LotSizeMin = item.LotSizeMin,
                                    LotSizeMax = item.LotSizeMax,
                                    SampleSize = item.SampleSize,
                                    AqlValue = item.AqlValue,
                                    AcceptPoint = item.AcceptPoint,
                                    RejectPoint = item.RejectPoint
                                });
                            }
                            else
                            {
                                detail.InspLevel = item.InspLevel > 0 ? item.InspLevel : (int)InspLevel.General2;
                                detail.LotSizeMin = item.LotSizeMin;
                                detail.LotSizeMax = item.LotSizeMax;
                                detail.SampleSize = item.SampleSize;
                                detail.AqlValue = item.AqlValue;
                                detail.AcceptPoint = item.AcceptPoint;
                                detail.RejectPoint = item.RejectPoint;
                            }
                        }
                        _DbContext.SaveChanges();
                    }

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteSamplingPlanById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.SamplingPlan.Find(id);
                    if (model == null) throw new BusinessException("抽样方案不存在");
                    if (model.SamplingPlanStatus != (int)SamplingPlanStatus.Design)
                        throw new BusinessException("只有设计状态的抽样方案才能删除");
                    if (_DbContext.Sip.Any(x => x.SamplingPlanNo == model.SamplingPlanNo))
                        throw new BusinessException("抽样方案已被质检规程引用，不能删除");

                    _DbContext.SamplingPlanDetail.RemoveRange(_DbContext.SamplingPlanDetail.Where(x => x.SamplingPlanId == id));
                    _DbContext.SamplingPlan.Remove(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ReviewSamplingPlan(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.SamplingPlan
                        .Include(x => x.SamplingPlanDetail)
                        .FirstOrDefault(x => x.SamplingPlanId == id);
                    if (plan == null) throw new BusinessException("抽样方案不存在");
                    if (plan.SamplingPlanStatus != (int)SamplingPlanStatus.Design)
                        throw new BusinessException("只有设计状态的抽样方案才能审核");
                    if (!plan.SamplingPlanDetail.Any())
                        throw new BusinessException("抽样方案未维护明细，不能审核");

                    plan.SamplingPlanStatus = (int)SamplingPlanStatus.Review;
                    plan.ReviewedAt = DateTime.Now;
                    plan.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnReviewSamplingPlan(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.SamplingPlan.Find(id);
                    if (plan == null) throw new BusinessException("抽样方案不存在");
                    if (plan.SamplingPlanStatus != (int)SamplingPlanStatus.Review)
                        throw new BusinessException("只有审核状态的抽样方案才允许撤审");
                    if (_DbContext.Sip.Any(x => x.SamplingPlanNo == plan.SamplingPlanNo))
                        throw new BusinessException("抽样方案已被质检规程引用，不能撤审");

                    plan.SamplingPlanStatus = (int)SamplingPlanStatus.Design;
                    plan.ReviewedAt = null;
                    plan.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ObsoleteSamplingPlan(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.SamplingPlan.Find(id);
                    if (plan == null) throw new BusinessException("抽样方案不存在");
                    if (plan.SamplingPlanStatus != (int)SamplingPlanStatus.Review)
                        throw new BusinessException("只有审核状态的抽样方案才能废止");

                    plan.SamplingPlanStatus = (int)SamplingPlanStatus.Obsolete;
                    plan.ObsoletedAt = DateTime.Now;
                    plan.ObsoletedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SamplingPlanDto GetSamplingPlanById(int id)
        {
            var dto = (from x in _DbContext.SamplingPlan.AsNoTracking()
                       join du in _DbContext.User.AsNoTracking() on x.DesignedBy equals du.UserId into duTemp
                       from du in duTemp.DefaultIfEmpty()
                       join ru in _DbContext.User.AsNoTracking() on x.ReviewedBy equals ru.UserId into ruTemp
                       from ru in ruTemp.DefaultIfEmpty()
                       join ou in _DbContext.User.AsNoTracking() on x.ObsoletedBy equals ou.UserId into ouTemp
                       from ou in ouTemp.DefaultIfEmpty()
                       where x.SamplingPlanId == id
                       select new SamplingPlanDto
                       {
                           SamplingPlanId = x.SamplingPlanId,
                           SamplingPlanNo = x.SamplingPlanNo,
                           SamplingPlanStatus = x.SamplingPlanStatus,
                           Memo = x.Memo,
                           DesignedBy = x.DesignedBy,
                           DesignedAt = x.DesignedAt,
                           DesignedByName = du != null ? du.UserName : null,
                           ReviewedBy = x.ReviewedBy,
                           ReviewedAt = x.ReviewedAt,
                           ReviewedByName = ru != null ? ru.UserName : null,
                           ObsoletedBy = x.ObsoletedBy,
                           ObsoletedAt = x.ObsoletedAt,
                           ObsoletedByName = ou != null ? ou.UserName : null,
                       }).FirstOrDefault();
            if (dto == null) return null;

            dto.SamplingPlanDetail = _DbContext.SamplingPlanDetail.AsNoTracking()
                .Where(d => d.SamplingPlanId == id)
                .Select(x => new SamplingPlanDetailDto
                {
                    SamplingPlanDetailId = x.SamplingPlanDetailId,
                    SamplingPlanId = x.SamplingPlanId,
                    InspLevel = x.InspLevel,
                    LotSizeMin = x.LotSizeMin,
                    LotSizeMax = x.LotSizeMax,
                    SampleSize = x.SampleSize,
                    AqlValue = x.AqlValue,
                    AcceptPoint = x.AcceptPoint,
                    RejectPoint = x.RejectPoint
                }).ToList();
            return dto;
        }

        public QueryResult<SamplingPlanDto> GetSamplingPlanList(QueryCondition queryCondition)
        {
            var query = from x in _DbContext.SamplingPlan.AsNoTracking()
                        join du in _DbContext.User.AsNoTracking() on x.DesignedBy equals du.UserId into duTemp
                        from du in duTemp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on x.ReviewedBy equals ru.UserId into ruTemp
                        from ru in ruTemp.DefaultIfEmpty()
                        join ou in _DbContext.User.AsNoTracking() on x.ObsoletedBy equals ou.UserId into ouTemp
                        from ou in ouTemp.DefaultIfEmpty()
                        select new SamplingPlanDto
                        {
                            SamplingPlanId = x.SamplingPlanId,
                            SamplingPlanNo = x.SamplingPlanNo,
                            SamplingPlanStatus = x.SamplingPlanStatus,
                            Memo = x.Memo,
                            DesignedBy = x.DesignedBy,
                            DesignedAt = x.DesignedAt,
                            DesignedByName = du != null ? du.UserName : null,
                            ReviewedBy = x.ReviewedBy,
                            ReviewedAt = x.ReviewedAt,
                            ReviewedByName = ru != null ? ru.UserName : null,
                            ObsoletedBy = x.ObsoletedBy,
                            ObsoletedAt = x.ObsoletedAt,
                            ObsoletedByName = ou != null ? ou.UserName : null
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        #endregion

        #region 质检规程 Sip

        private static SipInspItem MapSipInspItem(SipInspItemDto item, int sipId)
        {
            return new SipInspItem
            {
                SipInspItemId = item.SipInspItemId,
                SipId = sipId,
                InspItemType = item.InspItemType,
                InspItemSn = item.InspItemSn,
                InspItemName = item.InspItemName,
                ValueType = item.ValueType,
                ValuePrecision = item.ValuePrecision,
                ValueDefault = item.ValueDefault,
                Specification = item.Specification,
                MeasurementDevice = item.MeasurementDevice,
                InspMethodDesc = item.InspMethodDesc,
                NominalValue = item.NominalValue,
                LslValue = item.LslValue,
                UslValue = item.UslValue,
                AqlValue = item.AqlValue,
                AcceptPoint = item.AcceptPoint,
                RejectPoint = item.RejectPoint,
                IsSpcItem = item.IsSpcItem,
                UnitSymbol = item.UnitSymbol,
                Memo = item.Memo,
                IsKey = item.IsKey
            };
        }

        private static void ApplySipInspItem(SipInspItem target, SipInspItemDto item)
        {
            target.InspItemType = item.InspItemType;
            target.InspItemSn = item.InspItemSn;
            target.InspItemName = item.InspItemName;
            target.ValueType = item.ValueType;
            target.ValuePrecision = item.ValuePrecision;
            target.ValueDefault = item.ValueDefault;
            target.Specification = item.Specification;
            target.MeasurementDevice = item.MeasurementDevice;
            target.InspMethodDesc = item.InspMethodDesc;
            target.NominalValue = item.NominalValue;
            target.LslValue = item.LslValue;
            target.UslValue = item.UslValue;
            target.AqlValue = item.AqlValue;
            target.AcceptPoint = item.AcceptPoint;
            target.RejectPoint = item.RejectPoint;
            target.IsSpcItem = item.IsSpcItem;
            target.UnitSymbol = item.UnitSymbol;
            target.Memo = item.Memo;
            target.IsKey = item.IsKey;
        }

        private static SipInspItemDto ToSipInspItemDto(SipInspItem item)
        {
            return new SipInspItemDto
            {
                SipInspItemId = item.SipInspItemId,
                SipId = item.SipId,
                InspItemType = item.InspItemType,
                InspItemSn = item.InspItemSn,
                InspItemName = item.InspItemName,
                ValueType = item.ValueType,
                ValuePrecision = item.ValuePrecision,
                ValueDefault = item.ValueDefault,
                Specification = item.Specification,
                MeasurementDevice = item.MeasurementDevice,
                NominalValue = item.NominalValue,
                LslValue = item.LslValue,
                UslValue = item.UslValue,
                AqlValue = item.AqlValue,
                AcceptPoint = item.AcceptPoint,
                RejectPoint = item.RejectPoint,
                InspMethodDesc = item.InspMethodDesc,
                IsSpcItem = item.IsSpcItem,
                UnitSymbol = item.UnitSymbol,
                Memo = item.Memo,
                IsKey = item.IsKey
            };
        }

        private static SipDto ToSipDto(Sip sip, Inventory inventory)
        {
            var dto = new SipDto
            {
                SipId = sip.SipId,
                SipType = sip.SipType,
                InspType = sip.InspType,
                SamplingPlanNo = sip.SamplingPlanNo,
                SamplingType = sip.SamplingType,
                SampleSize = sip.SampleSize,
                InspLevel = sip.InspLevel,
                AqlValue = sip.AqlValue,
                SamplingInterval = sip.SamplingInterval,
                InventoryId = sip.InventoryId,
                InventoryCode = inventory?.InventoryCode,
                InventoryName = inventory?.InventoryName,
                SipName = sip.SipName,
                SipStatus = sip.SipStatus,
                SipVersion = sip.SipVersion,
                Memo = sip.Memo,
                DesignedBy = sip.DesignedBy,
                DesignedAt = sip.DesignedAt,
                ReviewedBy = sip.ReviewedBy,
                ReviewedAt = sip.ReviewedAt,
                ReleasedBy = sip.ReleasedBy,
                ReleasedAt = sip.ReleasedAt,
                ObsoletedBy = sip.ObsoletedBy,
                ObsoletedAt = sip.ObsoletedAt
            };
            return dto;
        }

        public int CreateSip(SipDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("质检规程数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.SipName)) throw new BusinessException("质检规程名称不能为空");
                EnsureOpUserExists(entity.DesignedBy);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = new Sip
                    {
                        SipType = entity.SipType,
                        InspType = entity.InspType,
                        SamplingPlanNo = entity.SamplingPlanNo ?? "",
                        SamplingType = entity.SamplingType,
                        SampleSize = entity.SampleSize,
                        InspLevel = entity.InspLevel > 0 ? entity.InspLevel : (int)InspLevel.General2,
                        AqlValue = entity.AqlValue,
                        SamplingInterval = entity.SamplingInterval,
                        InventoryId = entity.InventoryId,
                        SipName = entity.SipName,
                        SipStatus = (int)SipStatus.Design,
                        SipVersion = entity.SipVersion ?? "",
                        DrawingVersion = entity.DrawingVersion ?? "",
                        Memo = entity.Memo ?? "",
                        DesignedAt = DateTime.Now,
                        DesignedBy = entity.DesignedBy
                    };
                    _DbContext.Sip.Add(sip);
                    _DbContext.SaveChanges();

                    if (entity.SipInspItem != null)
                    {
                        foreach (var item in entity.SipInspItem)
                        {
                            if (item == null) continue;
                            var model = MapSipInspItem(item, sip.SipId);
                            model.SipInspItemId = 0;
                            _DbContext.SipInspItem.Add(model);
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return sip.SipId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateSip(SipDto entity)
        {
            try
            {
                if (entity == null || entity.SipId <= 0) throw new BusinessException("数据无效");
                var sip = _DbContext.Sip
                    .Include(x => x.SipInspItem)
                    .FirstOrDefault(x => x.SipId == entity.SipId);
                if (sip == null) throw new BusinessException("质检规程不存在");
                if (sip.SipStatus != (int)SipStatus.Design) throw new BusinessException("只有设计状态的质检规程才能修改");
                if (string.IsNullOrWhiteSpace(entity.SipName)) throw new BusinessException("质检规程名称不能为空");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    sip.SipType = entity.SipType;
                    sip.InspType = entity.InspType;
                    sip.SamplingPlanNo = entity.SamplingPlanNo;
                    sip.SamplingType = entity.SamplingType;
                    sip.SampleSize = entity.SampleSize;
                    sip.InspLevel = entity.InspLevel > 0 ? entity.InspLevel : sip.InspLevel;
                    sip.AqlValue = entity.AqlValue;
                    sip.SamplingInterval = entity.SamplingInterval;
                    sip.InventoryId = entity.InventoryId;
                    sip.SipName = entity.SipName;
                    sip.SipVersion = entity.SipVersion ?? sip.SipVersion;
                    sip.Memo = entity.Memo;
                    sip.DrawingVersion = entity.DrawingVersion ?? sip.DrawingVersion;

                    foreach (var old in sip.SipInspItem.ToList())
                    {
                        if (entity.SipInspItem == null || !entity.SipInspItem.Any(x => x.SipInspItemId == old.SipInspItemId && old.SipInspItemId > 0))
                            _DbContext.SipInspItem.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    if (entity.SipInspItem != null)
                    {
                        foreach (var item in entity.SipInspItem)
                        {
                            if (item == null) continue;
                            var existing = item.SipInspItemId > 0
                                ? sip.SipInspItem.FirstOrDefault(x => x.SipInspItemId == item.SipInspItemId)
                                : null;
                            if (existing == null)
                            {
                                var model = MapSipInspItem(item, sip.SipId);
                                model.SipInspItemId = 0;
                                _DbContext.SipInspItem.Add(model);
                            }
                            else
                            {
                                ApplySipInspItem(existing, item);
                            }
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateSipDetail(SipDto entity)
        {
            try
            {
                if (entity == null || entity.SipId <= 0) throw new BusinessException("数据无效");
                var sip = _DbContext.Sip
                    .Include(x => x.SipInspItem)
                    .FirstOrDefault(x => x.SipId == entity.SipId);
                if (sip == null) throw new BusinessException("质检规程不存在");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var old in sip.SipInspItem.ToList())
                    {
                        if (entity.SipInspItem == null || !entity.SipInspItem.Any(x => x.SipInspItemId == old.SipInspItemId && old.SipInspItemId > 0))
                            _DbContext.SipInspItem.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    if (entity.SipInspItem != null)
                    {
                        foreach (var item in entity.SipInspItem)
                        {
                            if (item == null) continue;
                            var existing = item.SipInspItemId > 0
                                ? sip.SipInspItem.FirstOrDefault(x => x.SipInspItemId == item.SipInspItemId)
                                : null;
                            if (existing == null)
                            {
                                var model = MapSipInspItem(item, sip.SipId);
                                model.SipInspItemId = 0;
                                _DbContext.SipInspItem.Add(model);
                            }
                            else
                            {
                                ApplySipInspItem(existing, item);
                            }
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteSipById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = _DbContext.Sip.Find(id);
                    if (sip == null)
                        throw new BusinessException("质检规程不存在");
                    if (sip.SipStatus != (int)SipStatus.Design)
                        throw new BusinessException("只有设计状态的质检规程才能删除");
                    if (_DbContext.InspOrder.Any(x => x.SipId == id))
                        throw new BusinessException("质检规程已被质检单引用，不能删除");

                    _DbContext.SipInspItem.RemoveRange(_DbContext.SipInspItem.Where(x => x.SipId == id));
                    _DbContext.Sip.Remove(sip);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CopySip(int id, int userId, List<int> inventoryIds)
        {
            try
            {
                var entity = (from a in _DbContext.Sip.AsNoTracking()
                              join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                              from b in inv.DefaultIfEmpty()
                              join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                              from du in duTemp.DefaultIfEmpty()
                              join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                              from ru in ruTemp.DefaultIfEmpty()
                              join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                              from rlu in rluTemp.DefaultIfEmpty()
                              join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                              from ou in ouTemp.DefaultIfEmpty()
                              where a.SipId == id
                              select new SipDto
                              {
                                  SipId = a.SipId,
                                  SipType = a.SipType,
                                  InspType = a.InspType,
                                  SamplingPlanNo = a.SamplingPlanNo,
                                  SamplingType = a.SamplingType,
                                  SampleSize = a.SampleSize,
                                  InspLevel = a.InspLevel,
                                  AqlValue = a.AqlValue,
                                  SamplingInterval = a.SamplingInterval,
                                  InventoryId = a.InventoryId,
                                  InventoryCode = b.InventoryCode,
                                  InventoryName = b.InventoryName,
                                  SipName = a.SipName,
                                  SipStatus = a.SipStatus,
                                  SipVersion = a.SipVersion,
                                  DrawingVersion = a.DrawingVersion,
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

                if (entity == null) throw new BusinessException("复制源不存在");
                EnsureOpUserExists(userId);

                entity.SipInspItem = _DbContext.SipInspItem.AsNoTracking()
                                        .Where(x => x.SipId == id)
                                        .OrderBy(x => x.InspItemSn)
                                        .Select(ToSipInspItemDto)
                                        .ToList();

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    foreach (var inventoryId in inventoryIds)
                    {
                        var sip = new Sip
                        {
                            SipType = entity.SipType,
                            InspType = entity.InspType,
                            SamplingPlanNo = entity.SamplingPlanNo ?? "",
                            SamplingType = entity.SamplingType,
                            SampleSize = entity.SampleSize,
                            InspLevel = entity.InspLevel > 0 ? entity.InspLevel : (int)InspLevel.General2,
                            AqlValue = entity.AqlValue,
                            SamplingInterval = entity.SamplingInterval,
                            InventoryId = inventoryId,
                            SipName = entity.SipName,
                            SipStatus = (int)SipStatus.Design,
                            SipVersion = entity.SipVersion ?? "",
                            Memo = entity.Memo ?? "",
                            DesignedAt = DateTime.Now,
                            DesignedBy = userId,
                            DrawingVersion = entity.DrawingVersion
                        };
                        _DbContext.Sip.Add(sip);
                        _DbContext.SaveChanges();

                        if (entity.SipInspItem != null)
                        {
                            foreach (var item in entity.SipInspItem)
                            {
                                if (item == null) continue;
                                var model = MapSipInspItem(item, sip.SipId);
                                model.SipInspItemId = 0;
                                _DbContext.SipInspItem.Add(model);
                            }
                        }
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SipDto GetSipById(int id)
        {
            var dto = (from a in _DbContext.Sip.AsNoTracking()
                       join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                       from b in inv.DefaultIfEmpty()
                       join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                       from du in duTemp.DefaultIfEmpty()
                       join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                       from ru in ruTemp.DefaultIfEmpty()
                       join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                       from rlu in rluTemp.DefaultIfEmpty()
                       join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                       from ou in ouTemp.DefaultIfEmpty()
                       where a.SipId == id
                       select new SipDto
                       {
                           SipId = a.SipId,
                           SipType = a.SipType,
                           InspType = a.InspType,
                           SamplingPlanNo = a.SamplingPlanNo,
                           SamplingType = a.SamplingType,
                           SampleSize = a.SampleSize,
                           InspLevel = a.InspLevel,
                           AqlValue = a.AqlValue,
                           SamplingInterval = a.SamplingInterval,
                           InventoryId = a.InventoryId,
                           InventoryCode = b.InventoryCode,
                           InventoryName = b.InventoryName,
                           SipName = a.SipName,
                           SipStatus = a.SipStatus,
                           SipVersion = a.SipVersion,
                           DrawingVersion = a.DrawingVersion,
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

            dto.SipInspItem = _DbContext.SipInspItem.AsNoTracking()
                .Where(x => x.SipId == id)
                .OrderBy(x => x.InspItemSn)
                .Select(ToSipInspItemDto)
                .ToList();
            return dto;
        }

        public QueryResult<SipDto> GetSipList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.Sip.AsNoTracking()
                        join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                        from b in inv.DefaultIfEmpty()
                        join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                        from du in duTemp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                        from ru in ruTemp.DefaultIfEmpty()
                        join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                        from rlu in rluTemp.DefaultIfEmpty()
                        join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                        from ou in ouTemp.DefaultIfEmpty()
                        select new SipDto
                        {
                            SipId = a.SipId,
                            SipType = a.SipType,
                            InspType = a.InspType,
                            SamplingPlanNo = a.SamplingPlanNo,
                            SamplingType = a.SamplingType,
                            SampleSize = a.SampleSize,
                            InspLevel = a.InspLevel,
                            AqlValue = a.AqlValue,
                            SamplingInterval = a.SamplingInterval,
                            InventoryId = a.InventoryId,
                            InventoryCode = b.InventoryCode,
                            InventoryName = b.InventoryName,
                            SipName = a.SipName,
                            SipStatus = a.SipStatus,
                            SipVersion = a.SipVersion,
                            DrawingVersion = a.DrawingVersion,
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

        public void ReviewSip(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = _DbContext.Sip.Find(id);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                    if (sip.SipStatus != (int)SipStatus.Design)
                        throw new BusinessException("只有设计状态的质检规程才能审核");

                    sip.SipStatus = (int)SipStatus.Review;
                    sip.ReviewedAt = DateTime.Now;
                    sip.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnReviewSip(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = _DbContext.Sip.Find(id);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                    if (sip.SipStatus != (int)SipStatus.Review)
                        throw new BusinessException("只有审核状态的质检规程才允许撤审");

                    sip.SipStatus = (int)SipStatus.Design;
                    sip.ReviewedAt = null;
                    sip.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ReleaseSip(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = _DbContext.Sip.Find(id);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                    //if (sip.SipStatus != (int)SipStatus.Review)
                    //    throw new BusinessException("只有审核状态的质检规程才能发布");
                    sip.ReviewedAt = DateTime.Now;
                    sip.ReviewedBy = userId;
                    sip.SipStatus = (int)SipStatus.Release;
                    sip.ReleasedAt = DateTime.Now;
                    sip.ReleasedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnReleaseSip(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = _DbContext.Sip.Find(id);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                    if (_DbContext.InspOrder.Any(m => m.SipId == sip.SipId))
                    {
                        throw new BusinessException("该SIP已经创建过质检单，不允许取消发布");
                    }
                    //if (sip.SipStatus != (int)SipStatus.Release)
                    //    throw new BusinessException("只有发布状态的质检规程才允许取消发布");
                    sip.SipStatus = (int)SipStatus.Design;
                    sip.ReleasedAt = null;
                    sip.ReleasedBy = null;
                    sip.ReviewedAt = null;
                    sip.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ObsoleteSip(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = _DbContext.Sip.Find(id);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                    //if (sip.SipStatus != (int)SipStatus.Review && sip.SipStatus != (int)SipStatus.Release)
                    //    throw new BusinessException("只有审核或发布状态的质检规程才能废止");

                    sip.SipStatus = (int)SipStatus.Obsolete;
                    sip.ObsoletedAt = DateTime.Now;
                    sip.ObsoletedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<PendingSipProductDto> GetPendingSipProductList(PendingSipProductQueryDto query)
        {
            if (query == null)
                throw new BusinessException("查询条件不能为空");
            if (query.AreaId <= 0 || !_DbContext.Area.AsNoTracking().Any(a => a.AreaId == query.AreaId))
                throw new BusinessException("区域不存在，请检查。");
            if (query.ReturnType != 0 && query.ReturnType != 1)
                throw new BusinessException("返回类型无效，请检查。");
            if (query.SipType <= 0)
                throw new BusinessException("规程类型无效，请检查。");
            if (query.InspType <= 0)
                throw new BusinessException("检验类型无效，请检查。");

            var closedStatus = (int)WorkOrderStatus.Closed;
            var activeStatus = (int)RcdStatus.Active;
            var obsoleteStatus = (int)SipStatus.Obsolete;
            var designStatus = (int)SipStatus.Design;
            var reviewStatus = (int)SipStatus.Review;

            var workOrders = (from wo in _DbContext.WorkOrder.AsNoTracking()
                              join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId
                              where wo.WorkOrderStatus != closedStatus
                              select new
                              {
                                  wo.WorkOrderId,
                                  wo.ProductId,
                                  wo.WorkOrderStatus,
                                  MfgAreaId = mo.AreaId
                              }).ToList();

            if (workOrders.Count == 0)
                return new List<PendingSipProductDto>();

            var workOrderIds = workOrders.Select(x => x.WorkOrderId).ToList();
            var wcAreaByWorkOrder = (from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                                     join wc in _DbContext.WorkCenter.AsNoTracking() on asgmt.WorkCenterId equals wc.WorkCenterId
                                     where asgmt.RcdStatus == activeStatus && workOrderIds.Contains(asgmt.WorkOrderId)
                                     select new
                                     {
                                         asgmt.WorkOrderId,
                                         wc.AreaId,
                                         asgmt.RcdTimestamp
                                     })
                .ToList()
                .GroupBy(x => x.WorkOrderId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.RcdTimestamp).First().AreaId);

            var areaWorkOrders = workOrders
                .Where(wo =>
                {
                    var areaId = wcAreaByWorkOrder.TryGetValue(wo.WorkOrderId, out var wcAreaId)
                        ? wcAreaId
                        : wo.MfgAreaId;
                    return areaId == query.AreaId;
                })
                .ToList();

            var productIds = areaWorkOrders
                .Select(wo => wo.ProductId)
                .Distinct()
                .ToList();

            if (productIds.Count == 0)
                return new List<PendingSipProductDto>();

            // 同一产品取区域内未关闭工单的最优状态：200 > 210 > 220 > 300 > 100
            var sortKeyByProduct = areaWorkOrders
                .GroupBy(wo => wo.ProductId)
                .ToDictionary(
                    g => g.Key,
                    g => g.Min(wo => GetPendingSipWorkOrderSortKey(wo.WorkOrderStatus)));

            var products = _DbContext.Inventory.AsNoTracking()
                .Where(i => productIds.Contains(i.InventoryId))
                .Select(i => new { i.InventoryId, i.InventoryCode, i.InventoryName })
                .ToList()
                .ToDictionary(i => i.InventoryId);

            var sips = _DbContext.Sip.AsNoTracking()
                .Where(s => productIds.Contains(s.InventoryId)
                            && s.SipType == query.SipType
                            && s.InspType == query.InspType
                            && s.SipStatus != obsoleteStatus)
                .Select(s => new { s.SipId, s.InventoryId, s.SipVersion, s.SipStatus })
                .ToList();

            var latestSipByProduct = sips
                .GroupBy(s => s.InventoryId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(s => ParseSipVersionKey(s.SipVersion))
                         .ThenByDescending(s => s.SipId)
                         .First());

            var result = new List<PendingSipProductDto>();
            foreach (var productId in productIds)
            {
                if (!products.TryGetValue(productId, out var product))
                    continue;

                latestSipByProduct.TryGetValue(productId, out var latest);

                if (query.ReturnType == 0)
                {
                    if (latest != null)
                        continue;

                    result.Add(new PendingSipProductDto
                    {
                        ProductId = productId,
                        ProductCode = product.InventoryCode,
                        ProductName = product.InventoryName,
                        SipId = 0,
                        SipVersion = "",
                        SipStatus = 0
                    });
                }
                else
                {
                    if (latest == null)
                        continue;
                    if (latest.SipStatus != designStatus && latest.SipStatus != reviewStatus)
                        continue;

                    result.Add(new PendingSipProductDto
                    {
                        ProductId = productId,
                        ProductCode = product.InventoryCode,
                        ProductName = product.InventoryName,
                        SipId = latest.SipId,
                        SipVersion = latest.SipVersion ?? "",
                        SipStatus = latest.SipStatus
                    });
                }
            }

            return result
                .OrderBy(r => sortKeyByProduct.TryGetValue(r.ProductId, out var key) ? key : int.MaxValue)
                .ThenBy(r => r.ProductCode)
                .ToList();
        }

        /// <summary>
        /// 待维护 SIP 列表工单状态排序键（越小越靠前）：下达 200 &gt; 进行 210 &gt; 挂起 220 &gt; 完工 300 &gt; 创建 100
        /// </summary>
        private static int GetPendingSipWorkOrderSortKey(int workOrderStatus)
        {
            if (workOrderStatus == (int)WorkOrderStatus.Scheduled) return 0;
            if (workOrderStatus == (int)WorkOrderStatus.InProcess) return 1;
            if (workOrderStatus == (int)WorkOrderStatus.Suspended) return 2;
            if (workOrderStatus == (int)WorkOrderStatus.Completed) return 3;
            if (workOrderStatus == (int)WorkOrderStatus.Created) return 4;
            return 5;
        }

        private static long ParseSipVersionKey(string version)
        {
            if (string.IsNullOrWhiteSpace(version))
                return 0;

            var parts = version.Trim().Split('.');
            if (parts.Length >= 2
                && int.TryParse(parts[0], out var major)
                && int.TryParse(parts[1], out var minor))
                return ((long)major * 10000) + minor;

            if (parts.Length == 1 && int.TryParse(parts[0], out major))
                return (long)major * 10000;

            return 0;
        }

        #endregion

        #region 控制计划 ControlPlan

        private static ControlPlanItem MapControlPlanItem(ControlPlanItemDto item, int controlPlanId)
        {
            return new ControlPlanItem
            {
                ControlPlanItemId = item.ControlPlanItemId,
                ControlPlanId = controlPlanId,
                ControlPlanStage = item.ControlPlanStage,
                RoutingId = item.RoutingId,
                OperationId = item.OperationId,
                CharacteristicType = item.CharacteristicType,
                CharacteristicName = item.CharacteristicName,
                Specification = item.Specification,
                MeasurementDevice = item.MeasurementDevice,
                ControlMethod = item.ControlMethod,
                SamplingType = item.SamplingType,
                SampleSize = item.SampleSize,
                InspLevel = item.InspLevel > 0 ? item.InspLevel : (int)InspLevel.General2,
                AqlValue = item.AqlValue,
                SamplingInterval = item.SamplingInterval,
                ReactionPlan = item.ReactionPlan,
                Memo = item.Memo
            };
        }

        private static void ApplyControlPlanItem(ControlPlanItem target, ControlPlanItemDto item)
        {
            target.ControlPlanStage = item.ControlPlanStage;
            target.RoutingId = item.RoutingId;
            target.OperationId = item.OperationId;
            target.CharacteristicType = item.CharacteristicType;
            target.CharacteristicName = item.CharacteristicName;
            target.Specification = item.Specification;
            target.MeasurementDevice = item.MeasurementDevice;
            target.ControlMethod = item.ControlMethod;
            target.SamplingType = item.SamplingType;
            target.SampleSize = item.SampleSize;
            target.InspLevel = item.InspLevel > 0 ? item.InspLevel : target.InspLevel;
            target.AqlValue = item.AqlValue;
            target.SamplingInterval = item.SamplingInterval;
            target.ReactionPlan = item.ReactionPlan;
            target.Memo = item.Memo;
        }

        private static ControlPlanItemDto ToControlPlanItemDto(ControlPlanItem item, Routing routing, RoutingOperation operation)
        {
            return new ControlPlanItemDto
            {
                ControlPlanItemId = item.ControlPlanItemId,
                ControlPlanId = item.ControlPlanId,
                ControlPlanStage = item.ControlPlanStage,
                RoutingId = item.RoutingId,
                RoutingName = routing?.RoutingName,
                OperationId = item.OperationId,
                OperationName = operation?.OperationName,
                CharacteristicType = item.CharacteristicType,
                CharacteristicName = item.CharacteristicName,
                Specification = item.Specification,
                MeasurementDevice = item.MeasurementDevice,
                ControlMethod = item.ControlMethod,
                SamplingType = item.SamplingType,
                SampleSize = item.SampleSize,
                InspLevel = item.InspLevel,
                AqlValue = item.AqlValue,
                SamplingInterval = item.SamplingInterval,
                ReactionPlan = item.ReactionPlan,
                Memo = item.Memo
            };
        }

        private void EnsureControlPlanItemRouting(ControlPlanItemDto item, int productId)
        {
            if (item == null) return;
            if (item.ControlPlanStage == (int)ControlPlanStage.IPQC)
            {
                if (!item.RoutingId.HasValue || item.RoutingId <= 0)
                    throw new BusinessException("过程检控制计划项必须指定工艺路线");
                if (!item.OperationId.HasValue || item.OperationId <= 0)
                    throw new BusinessException("过程检控制计划项必须指定工序");

                var routing = _DbContext.Routing.AsNoTracking()
                    .FirstOrDefault(x => x.RoutingId == item.RoutingId);
                if (routing == null)
                    throw new BusinessException("工艺路线不存在");
                if (routing.ProductId != productId)
                    throw new BusinessException("工艺路线与产品不匹配");

                var operation = _DbContext.RoutingOperation.AsNoTracking()
                    .FirstOrDefault(x => x.OperationId == item.OperationId && x.RoutingId == item.RoutingId);
                if (operation == null)
                    throw new BusinessException("工序不存在或不属于指定工艺路线");
            }
            else
            {
                item.RoutingId = null;
                item.OperationId = null;
            }
        }

        public int CreateControlPlan(ControlPlanDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("控制计划数据不能为空");
                if (entity.ProductId <= 0) throw new BusinessException("产品不能为空");
                if (string.IsNullOrWhiteSpace(entity.ControlPlanName)) throw new BusinessException("控制计划名称不能为空");
                EnsureOpUserExists(entity.DesignedBy);
                if (!_DbContext.Inventory.Any(x => x.InventoryId == entity.ProductId))
                    throw new BusinessException("产品不存在");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = new ControlPlan
                    {
                        ProductId = entity.ProductId,
                        ControlPlanType = entity.ControlPlanType,
                        ControlPlanName = entity.ControlPlanName,
                        ControlPlanStatus = (int)ControlPlanStatus.Design,
                        ControlPlanVersion = entity.ControlPlanVersion ?? "",
                        Memo = entity.Memo ?? "",
                        DesignedAt = DateTime.Now,
                        DesignedBy = entity.DesignedBy
                    };
                    _DbContext.ControlPlan.Add(plan);
                    _DbContext.SaveChanges();

                    if (entity.ControlPlanItem != null)
                    {
                        foreach (var item in entity.ControlPlanItem)
                        {
                            if (item == null) continue;
                            EnsureControlPlanItemRouting(item, entity.ProductId);
                            var model = MapControlPlanItem(item, plan.ControlPlanId);
                            model.ControlPlanItemId = 0;
                            _DbContext.ControlPlanItem.Add(model);
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                    return plan.ControlPlanId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateControlPlan(ControlPlanDto entity)
        {
            try
            {
                if (entity == null || entity.ControlPlanId <= 0) throw new BusinessException("数据无效");
                if (string.IsNullOrWhiteSpace(entity.ControlPlanName)) throw new BusinessException("控制计划名称不能为空");

                var plan = _DbContext.ControlPlan
                    .Include(x => x.ControlPlanItem)
                    .FirstOrDefault(x => x.ControlPlanId == entity.ControlPlanId);
                if (plan == null) throw new BusinessException("控制计划不存在");
                if (plan.ControlPlanStatus != (int)ControlPlanStatus.Design)
                    throw new BusinessException("只有设计状态的控制计划才能修改");

                var productId = entity.ProductId > 0 ? entity.ProductId : plan.ProductId;
                if (productId <= 0 || !_DbContext.Inventory.Any(x => x.InventoryId == productId))
                    throw new BusinessException("产品不存在");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    plan.ProductId = productId;
                    plan.ControlPlanType = entity.ControlPlanType;
                    plan.ControlPlanName = entity.ControlPlanName;
                    plan.ControlPlanVersion = entity.ControlPlanVersion ?? plan.ControlPlanVersion;
                    plan.Memo = entity.Memo;

                    foreach (var old in plan.ControlPlanItem.ToList())
                    {
                        if (entity.ControlPlanItem == null ||
                            !entity.ControlPlanItem.Any(x => x.ControlPlanItemId == old.ControlPlanItemId && old.ControlPlanItemId > 0))
                        {
                            _DbContext.ControlPlanDefect.RemoveRange(
                                _DbContext.ControlPlanDefect.Where(x => x.ControlPlanItemId == old.ControlPlanItemId));
                            _DbContext.ControlPlanItem.Remove(old);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.ControlPlanItem != null)
                    {
                        foreach (var item in entity.ControlPlanItem)
                        {
                            if (item == null) continue;
                            EnsureControlPlanItemRouting(item, productId);
                            var existing = item.ControlPlanItemId > 0
                                ? plan.ControlPlanItem.FirstOrDefault(x => x.ControlPlanItemId == item.ControlPlanItemId)
                                : null;
                            if (existing == null)
                            {
                                var model = MapControlPlanItem(item, plan.ControlPlanId);
                                model.ControlPlanItemId = 0;
                                _DbContext.ControlPlanItem.Add(model);
                            }
                            else
                            {
                                ApplyControlPlanItem(existing, item);
                            }
                        }
                    }

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteControlPlanById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.ControlPlan.Find(id);
                    if (plan == null) throw new BusinessException("控制计划不存在");
                    if (plan.ControlPlanStatus != (int)ControlPlanStatus.Design)
                        throw new BusinessException("只有设计状态的控制计划才能删除");

                    var itemIds = _DbContext.ControlPlanItem.Where(x => x.ControlPlanId == id).Select(x => x.ControlPlanItemId).ToList();
                    if (itemIds.Count > 0)
                        _DbContext.ControlPlanDefect.RemoveRange(_DbContext.ControlPlanDefect.Where(x => itemIds.Contains(x.ControlPlanItemId)));
                    _DbContext.ControlPlanItem.RemoveRange(_DbContext.ControlPlanItem.Where(x => x.ControlPlanId == id));
                    _DbContext.ControlPlan.Remove(plan);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ControlPlanDto GetControlPlanById(int id)
        {
            var dto = (from a in _DbContext.ControlPlan.AsNoTracking()
                       join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId into prod
                       from b in prod.DefaultIfEmpty()
                       join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                       from du in duTemp.DefaultIfEmpty()
                       join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                       from ru in ruTemp.DefaultIfEmpty()
                       join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                       from rlu in rluTemp.DefaultIfEmpty()
                       join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                       from ou in ouTemp.DefaultIfEmpty()
                       where a.ControlPlanId == id
                       select new ControlPlanDto
                       {
                           ControlPlanId = a.ControlPlanId,
                           ProductId = a.ProductId,
                           ProductCode = b.InventoryCode,
                           ProductName = b.InventoryName,
                           ControlPlanType = a.ControlPlanType,
                           ControlPlanName = a.ControlPlanName,
                           ControlPlanStatus = a.ControlPlanStatus,
                           ControlPlanVersion = a.ControlPlanVersion,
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

            var items = _DbContext.ControlPlanItem.AsNoTracking()
                .Where(x => x.ControlPlanId == id)
                .OrderBy(x => x.ControlPlanStage)
                .ThenBy(x => x.ControlPlanItemId)
                .ToList();
            var routingIds = items.Where(x => x.RoutingId.HasValue).Select(x => x.RoutingId.Value).Distinct().ToList();
            var operationIds = items.Where(x => x.OperationId.HasValue).Select(x => x.OperationId.Value).Distinct().ToList();
            var routings = routingIds.Count > 0
                ? _DbContext.Routing.AsNoTracking().Where(x => routingIds.Contains(x.RoutingId)).ToDictionary(x => x.RoutingId)
                : new Dictionary<int, Routing>();
            var operations = operationIds.Count > 0
                ? _DbContext.RoutingOperation.AsNoTracking().Where(x => operationIds.Contains(x.OperationId)).ToDictionary(x => x.OperationId)
                : new Dictionary<int, RoutingOperation>();

            dto.ControlPlanItem = items
                .Select(x =>
                {
                    routings.TryGetValue(x.RoutingId ?? 0, out var routing);
                    operations.TryGetValue(x.OperationId ?? 0, out var operation);
                    return ToControlPlanItemDto(x, routing, operation);
                })
                .ToList();
            return dto;
        }

        public QueryResult<ControlPlanDto> GetControlPlanList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.ControlPlan.AsNoTracking()
                        join b in _DbContext.Inventory.AsNoTracking() on a.ProductId equals b.InventoryId into prod
                        from b in prod.DefaultIfEmpty()
                        join du in _DbContext.User.AsNoTracking() on a.DesignedBy equals du.UserId into duTemp
                        from du in duTemp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                        from ru in ruTemp.DefaultIfEmpty()
                        join rlu in _DbContext.User.AsNoTracking() on a.ReleasedBy equals rlu.UserId into rluTemp
                        from rlu in rluTemp.DefaultIfEmpty()
                        join ou in _DbContext.User.AsNoTracking() on a.ObsoletedBy equals ou.UserId into ouTemp
                        from ou in ouTemp.DefaultIfEmpty()
                        select new ControlPlanDto
                        {
                            ControlPlanId = a.ControlPlanId,
                            ProductId = a.ProductId,
                            ProductCode = b.InventoryCode,
                            ProductName = b.InventoryName,
                            ControlPlanType = a.ControlPlanType,
                            ControlPlanName = a.ControlPlanName,
                            ControlPlanStatus = a.ControlPlanStatus,
                            ControlPlanVersion = a.ControlPlanVersion,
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

        public void ReviewControlPlan(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.ControlPlan.Find(id);
                    if (plan == null) throw new BusinessException("控制计划不存在");
                    if (plan.ControlPlanStatus != (int)ControlPlanStatus.Design)
                        throw new BusinessException("只有设计状态的控制计划才能审核");

                    plan.ControlPlanStatus = (int)ControlPlanStatus.Review;
                    plan.ReviewedAt = DateTime.Now;
                    plan.ReviewedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnReviewControlPlan(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.ControlPlan.Find(id);
                    if (plan == null) throw new BusinessException("控制计划不存在");
                    if (plan.ControlPlanStatus != (int)ControlPlanStatus.Review)
                        throw new BusinessException("只有审核状态的控制计划才允许撤审");

                    plan.ControlPlanStatus = (int)ControlPlanStatus.Design;
                    plan.ReviewedAt = null;
                    plan.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ReleaseControlPlan(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.ControlPlan.Find(id);
                    if (plan == null) throw new BusinessException("控制计划不存在");
                    if (plan.ControlPlanStatus != (int)ControlPlanStatus.Review)
                        throw new BusinessException("只有审核状态的控制计划才能发布");

                    plan.ControlPlanStatus = (int)ControlPlanStatus.Release;
                    plan.ReleasedAt = DateTime.Now;
                    plan.ReleasedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnReleaseControlPlan(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.ControlPlan.Find(id);
                    if (plan == null) throw new BusinessException("控制计划不存在");
                    if (plan.ControlPlanStatus != (int)ControlPlanStatus.Release)
                        throw new BusinessException("只有发布状态的控制计划才允许取消发布");

                    plan.ControlPlanStatus = (int)ControlPlanStatus.Review;
                    plan.ReleasedAt = null;
                    plan.ReleasedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ObsoleteControlPlan(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var plan = _DbContext.ControlPlan.Find(id);
                    if (plan == null) throw new BusinessException("控制计划不存在");
                    if (plan.ControlPlanStatus != (int)ControlPlanStatus.Review &&
                        plan.ControlPlanStatus != (int)ControlPlanStatus.Release)
                        throw new BusinessException("只有审核或发布状态的控制计划才能废止");

                    plan.ControlPlanStatus = (int)ControlPlanStatus.Obsolete;
                    plan.ObsoletedAt = DateTime.Now;
                    plan.ObsoletedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int CreateControlPlanDefect(ControlPlanDefectDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("控制计划缺陷关联数据不能为空");
                if (entity.ControlPlanItemId <= 0) throw new BusinessException("控制计划项不能为空");
                if (entity.DefectId <= 0) throw new BusinessException("缺陷不能为空");

                var item = _DbContext.ControlPlanItem
                    .Include(x => x.ControlPlan)
                    .FirstOrDefault(x => x.ControlPlanItemId == entity.ControlPlanItemId);
                if (item == null) throw new BusinessException("控制计划项不存在");
                if (item.ControlPlan.ControlPlanStatus != (int)ControlPlanStatus.Design)
                    throw new BusinessException("只有设计状态的控制计划才能维护缺陷关联");
                if (!_DbContext.Defect.Any(x => x.DefectId == entity.DefectId))
                    throw new BusinessException("缺陷不存在");
                if (_DbContext.ControlPlanDefect.Any(x =>
                        x.ControlPlanItemId == entity.ControlPlanItemId && x.DefectId == entity.DefectId))
                    throw new BusinessException("该控制计划项已关联此缺陷");

                var model = new ControlPlanDefect
                {
                    ControlPlanItemId = entity.ControlPlanItemId,
                    DefectId = entity.DefectId,
                    DefectSeverity = entity.DefectSeverity
                };
                _DbContext.ControlPlanDefect.Add(model);
                _DbContext.SaveChanges();
                return model.Id;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateControlPlanDefect(ControlPlanDefectDto entity)
        {
            try
            {
                if (entity == null || entity.Id <= 0) throw new BusinessException("数据无效");

                var model = _DbContext.ControlPlanDefect
                    .Include(x => x.ControlPlanItem)
                    .ThenInclude(x => x.ControlPlan)
                    .FirstOrDefault(x => x.Id == entity.Id);
                if (model == null) throw new BusinessException("控制计划缺陷关联不存在");
                if (model.ControlPlanItem.ControlPlan.ControlPlanStatus != (int)ControlPlanStatus.Design)
                    throw new BusinessException("只有设计状态的控制计划才能维护缺陷关联");

                if (entity.DefectId > 0 && entity.DefectId != model.DefectId)
                {
                    if (!_DbContext.Defect.Any(x => x.DefectId == entity.DefectId))
                        throw new BusinessException("缺陷不存在");
                    if (_DbContext.ControlPlanDefect.Any(x =>
                            x.ControlPlanItemId == model.ControlPlanItemId &&
                            x.DefectId == entity.DefectId &&
                            x.Id != entity.Id))
                        throw new BusinessException("该控制计划项已关联此缺陷");
                    model.DefectId = entity.DefectId;
                }

                model.DefectSeverity = entity.DefectSeverity;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteControlPlanDefectById(int id)
        {
            try
            {
                var model = _DbContext.ControlPlanDefect
                    .Include(x => x.ControlPlanItem)
                    .ThenInclude(x => x.ControlPlan)
                    .FirstOrDefault(x => x.Id == id);
                if (model == null) throw new BusinessException("控制计划缺陷关联不存在");
                if (model.ControlPlanItem.ControlPlan.ControlPlanStatus != (int)ControlPlanStatus.Design)
                    throw new BusinessException("只有设计状态的控制计划才能维护缺陷关联");

                _DbContext.ControlPlanDefect.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ControlPlanDefectDto GetControlPlanDefectById(int id)
        {
            var model = _DbContext.ControlPlanDefect.AsNoTracking()
                .Include(x => x.Defect)
                .FirstOrDefault(x => x.Id == id);
            if (model == null) return null;

            return new ControlPlanDefectDto
            {
                Id = model.Id,
                ControlPlanItemId = model.ControlPlanItemId,
                DefectId = model.DefectId,
                DefectCode = model.Defect?.DefectCode,
                DefectName = model.Defect?.DefectName,
                DefectSeverity = model.DefectSeverity
            };
        }

        public QueryResult<ControlPlanDefectDto> GetControlPlanDefectList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.ControlPlanDefect.AsNoTracking()
                        join b in _DbContext.Defect.AsNoTracking() on a.DefectId equals b.DefectId into defect
                        from b in defect.DefaultIfEmpty()
                        select new ControlPlanDefectDto
                        {
                            Id = a.Id,
                            ControlPlanItemId = a.ControlPlanItemId,
                            DefectId = a.DefectId,
                            DefectCode = b.DefectCode,
                            DefectName = b.DefectName,
                            DefectSeverity = a.DefectSeverity
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        #endregion

        #region InspWhiteSetting

        public void CreateInspWhiteSetting(InspWhiteSettingDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("数据对象不能为空");
                if (entity.ControlPlanStage == 0) throw new BusinessException("控制阶段不能为空");
                if (entity.InspType == 0) throw new BusinessException("检验类型不能为空");
                if (string.IsNullOrWhiteSpace(entity.ProductStartWith)) throw new BusinessException("产品编码起始字符串不能为空");
                if (entity.MinQty <= 0) throw new BusinessException("工单数量必须大于0");

                var model = new InspWhiteSetting
                {
                    InspWhiteSettingId = 0,
                    ControlPlanStage = entity.ControlPlanStage,
                    InspType = entity.InspType,
                    ProductStartWith = entity.ProductStartWith,
                    MinQty = entity.MinQty,
                    Memo = entity.Memo ?? ""
                };
                _DbContext.InspWhiteSetting.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UpdateInspWhiteSetting(InspWhiteSettingDto entity)
        {
            try
            {
                if (entity == null || entity.InspWhiteSettingId <= 0) throw new BusinessException("数据无效");
                var model = _DbContext.InspWhiteSetting.Find(entity.InspWhiteSettingId);
                if (model == null) throw new BusinessException("数据不存在");
                if (entity == null) throw new BusinessException("数据对象不能为空");
                if (entity.ControlPlanStage == 0) throw new BusinessException("控制阶段不能为空");
                if (entity.InspType == 0) throw new BusinessException("检验类型不能为空");
                if (string.IsNullOrWhiteSpace(entity.ProductStartWith)) throw new BusinessException("产品编码起始字符串不能为空");
                if (entity.MinQty <= 0) throw new BusinessException("工单数量必须大于0");

                model.ControlPlanStage = entity.ControlPlanStage;
                model.InspType = entity.InspType;
                model.ProductStartWith = entity.ProductStartWith;
                model.MinQty = entity.MinQty;
                model.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteInspWhiteSettingById(int id)
        {
            try
            {
                if (id <= 0) throw new BusinessException("数据无效");
                var model = _DbContext.InspWhiteSetting.Find(id);
                if (model == null) throw new BusinessException("数据不存在");
                _DbContext.InspWhiteSetting.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public InspWhiteSettingDto GetInspWhiteSettingById(int id)
        {
            var model = _DbContext.InspWhiteSetting.AsNoTracking().FirstOrDefault(x => x.InspWhiteSettingId == id);
            if (model == null) return null;

            return new InspWhiteSettingDto
            {
                InspWhiteSettingId = model.InspWhiteSettingId,
                ControlPlanStage = model.ControlPlanStage,
                InspType = model.InspType,
                ProductStartWith = model.ProductStartWith,
                MinQty = model.MinQty,
                Memo = model.Memo
            };
        }

        public QueryResult<InspWhiteSettingDto> GetInspWhiteSettingList(QueryCondition queryCondition)
        {
            var query = _DbContext.InspWhiteSetting.AsNoTracking()
                .Select(x => new InspWhiteSettingDto
                {
                    InspWhiteSettingId = x.InspWhiteSettingId,
                    ControlPlanStage = x.ControlPlanStage,
                    InspType = x.InspType,
                    ProductStartWith = x.ProductStartWith,
                    MinQty = x.MinQty,
                    Memo = x.Memo
                });

            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        #endregion

        #region 质检单 InspOrder

        private const string InspOrderSourceWorkOrder = "WorkOrder";
        private const string InspOrderSourceProdCpltOrder = "ProdCpltOrder";
        private const string InspOrderSourceManual = "Manual";

        private void ValidateInspOrderSource(string sourceType, int sourceId)
        {
            if (string.IsNullOrWhiteSpace(sourceType) || sourceType == InspOrderSourceManual)
                return;
            if (sourceId <= 0)
                throw new BusinessException("来源单据 Id 不能为空");

            switch (sourceType)
            {
                case InspOrderSourceWorkOrder:
                    if (!_DbContext.WorkOrder.Any(x => x.WorkOrderId == sourceId))
                        throw new BusinessException("来源工单不存在");
                    break;
                case InspOrderSourceProdCpltOrder:
                    if (!_DbContext.ProdCpltOrder.Any(x => x.ProdCpltOrderId == sourceId))
                        throw new BusinessException("来源完工单不存在");
                    break;
            }
        }

        private string ResolveSourceNo(string sourceType, int sourceId)
        {
            if (sourceId <= 0 || string.IsNullOrWhiteSpace(sourceType))
                return "";
            switch (sourceType)
            {
                case InspOrderSourceWorkOrder:
                    return _DbContext.WorkOrder.AsNoTracking()
                        .Where(x => x.WorkOrderId == sourceId)
                        .Select(x => x.WorkOrderNo)
                        .FirstOrDefault() ?? "";
                //case InspOrderSourceProdCpltOrder:
                //    return _DbContext.ProdCpltOrder.AsNoTracking()
                //        .Where(x => x.ProdCpltOrderId == sourceId)
                //        .Select(x => x.ProdCpltOrderNo)
                //        .FirstOrDefault() ?? "";
                default:
                    return "";
            }
        }

        private string ResolveSourceErpNo(string sourceType, int sourceId)
        {
            if (sourceId <= 0 || string.IsNullOrWhiteSpace(sourceType))
                return "";
            switch (sourceType)
            {
                case InspOrderSourceWorkOrder:
                    return _DbContext.WorkOrder.AsNoTracking().Include(m => m.MfgOrder)
                        .Where(x => x.WorkOrderId == sourceId)
                        .Select(x => x.MfgOrder.MfgOrderNo)
                        .FirstOrDefault() ?? "";
                //case InspOrderSourceProdCpltOrder:
                //    return _DbContext.ProdCpltOrder.AsNoTracking()
                //        .Where(x => x.ProdCpltOrderId == sourceId)
                //        .Select(x => x.ProdCpltOrderNo)
                //        .FirstOrDefault() ?? "";
                default:
                    return "";
            }
        }

        private void EnsureInspOrderDetailsComplete(int inspOrderId, int sipId)
        {
            var details = _DbContext.InspOrderDetail
                .Where(x => x.InspOrderId == inspOrderId)
                .ToList();
            var sipItems = _DbContext.SipInspItem.AsNoTracking()
                .Where(x => x.SipId == sipId)
                .ToDictionary(x => x.SipInspItemId);

            foreach (var detail in details)
            {
                sipItems.TryGetValue(detail.SipInspItemId, out var sipItem);
                if (!sipItem.IsKey)
                {
                    continue;
                }
                var itemName = sipItem?.InspItemName ?? detail.SipInspItemId.ToString();
                if (detail.InspResult == (int)InspItemResult.NotInspected)
                    throw new BusinessException($"【{itemName}】序号{detail.InspSn}尚未检验");
                if (sipItem != null && sipItem.ValueType != (int)InspValueType.Boolean
                    && string.IsNullOrWhiteSpace(detail.InspItemValue))
                    throw new BusinessException($"【{itemName}】序号{detail.InspSn}检验值不能为空");
            }
        }

        //private void GenerateInspOrderDetails(int inspOrderId, int sipId)
        //{
        //    var sip = _DbContext.Sip.AsNoTracking()
        //        .Include(x => x.SipInspItem)
        //        .FirstOrDefault(x => x.SipId == sipId);
        //    if (sip == null) throw new BusinessException("质检规程不存在");

        //    var sampleSize = sip.SampleSize > 0 ? sip.SampleSize : 1;
        //    var sipItems = sip.SipInspItem.OrderBy(x => x.InspItemSn).ToList();
        //    if (sipItems.Count == 0)
        //        throw new BusinessException("质检规程未配置检验项目");

        //    for (var sn = 1; sn <= sampleSize; sn++)
        //    {
        //        foreach (var item in sipItems)
        //        {
        //            _DbContext.InspOrderDetail.Add(new InspOrderDetail
        //            {
        //                InspOrderId = inspOrderId,
        //                InspSn = sn,
        //                InventorySn = "",
        //                SipInspItemId = item.SipInspItemId,
        //                InspItemValue = "",
        //                InspResult = InspItemResult.NotInspected.ToInt32()
        //            });
        //        }
        //    }
        //}

        private static InspOrderDetailDto ToInspOrderDetailDto(InspOrderDetail detail, SipInspItem sipItem)
        {
            return new InspOrderDetailDto
            {
                InspOrderDetailId = detail.InspOrderDetailId,
                InspOrderId = detail.InspOrderId,
                InspSn = detail.InspSn,
                InventorySn = detail.InventorySn,
                SipInspItemId = detail.SipInspItemId,
                InspItemType = sipItem?.InspItemType ?? 0,
                InspItemName = sipItem?.InspItemName,
                ValueType = sipItem?.ValueType ?? 0,
                InspItemValue = detail.InspItemValue,
                InspResult = detail.InspResult
            };
        }

        public FirstArticleInspOrderDto GetFirstArticleInspOrderById(int id)
        {
            var dto = (from a in _DbContext.InspOrder.AsNoTracking()
                       join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                       from b in inv.DefaultIfEmpty()
                       join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                       from c in sip.DefaultIfEmpty()
                       join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuTemp
                       from cu in cuTemp.DefaultIfEmpty()
                       join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                       from ru in ruTemp.DefaultIfEmpty()
                       join gu in _DbContext.User.AsNoTracking() on a.GeneratedBy equals gu.UserId into guTemp
                       from gu in guTemp.DefaultIfEmpty()
                       join ju in _DbContext.User.AsNoTracking() on a.JudgedBy equals ju.UserId into juTemp
                       from ju in juTemp.DefaultIfEmpty()
                       where a.InspOrderId == id
                       select new FirstArticleInspOrderDto
                       {
                           InspOrderId = a.InspOrderId,
                           InspOrderDate = a.InspOrderDate,
                           InspOrderNo = a.InspOrderNo,
                           InspOrderStatus = a.InspOrderStatus,
                           SourceType = a.SourceType,
                           SourceId = a.SourceId,
                           ControlPlanStage = a.ControlPlanStage,
                           InventoryId = a.InventoryId,
                           InventoryCode = b.InventoryCode,
                           InventoryName = b.InventoryName,
                           BatchNo = a.BatchNo,
                           SipId = a.SipId,
                           SipName = c == null ? "" : c.SipName,
                           SipVersion = c == null ? "" : c.SipVersion,
                           InspType = a.InspType,
                           InspResult = a.InspResult,
                           Qty = a.Qty,
                           QualifiedQty = a.QualifiedQty,
                           Memo = a.Memo,
                           CreatedBy = a.CreatedBy,
                           CreatedAt = a.CreatedAt,
                           CreatedByName = cu != null ? cu.UserName : null,
                           ReviewedBy = a.ReviewedBy,
                           ReviewedAt = a.ReviewedAt,
                           ReviewedByName = ru != null ? ru.UserName : null,
                           GeneratedBy = a.GeneratedBy,
                           GeneratedAt = a.GeneratedAt,
                           GeneratedByName = gu != null ? gu.UserName : null,
                           JudgedBy = a.JudgedBy,
                           JudgedAt = a.JudgedAt,
                           JudgedByName = ju != null ? ju.UserName : null,
                           MachineNo = a.MachineNo,
                           Technician = a.Technician,
                           InspOrderImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                             where aa.SourceType == "InspOrder" && aa.SourceId == a.InspOrderId
                                             select new AttachmentDto
                                             {
                                                 AttachmentId = aa.AttachmentId,
                                                 ServerPath = aa.ServerPath,
                                                 SourceType = aa.SourceType,
                                                 SourceId = aa.SourceId,
                                                 FileName = aa.FileName,
                                                 FileType = aa.FileType,
                                                 ServerFileName = aa.ServerFileName,
                                                 UploadDateTime = aa.UploadDateTime,
                                                 Memo = aa.Memo
                                             }).ToList()
                       }).FirstOrDefault();
            if (dto == null) return null;

            switch (dto.SourceType)
            {
                case "WorkOrder":
                    {
                        var workOrder = _DbContext.WorkOrder.AsNoTracking().Include(m => m.MfgOrder).Where(x => x.WorkOrderId == dto.SourceId).FirstOrDefault();
                        if (workOrder != null)
                        {
                            dto.SourceOrderNo = workOrder.WorkOrderNo;
                            dto.MfgOrderNo = workOrder.MfgOrder.MfgOrderNo;
                            dto.WorkOrderQty = workOrder.Qty;
                            var workCenterAsgmt = _DbContext.WorkOrderCenterAsgmt
                                .Include(m => m.WorkCenter)
                                .Include(m => m.WorkCenter.Area)
                                .Where(m => m.WorkOrderId == dto.SourceId && m.RcdStatus == (int)RcdStatus.Active)
                                .FirstOrDefault();
                            if (workCenterAsgmt != null)
                            {
                                dto.AreaId = workCenterAsgmt.WorkCenter.AreaId;
                                dto.AreaCode = workCenterAsgmt.WorkCenter.Area.AreaCode;
                                dto.AreaName = workCenterAsgmt.WorkCenter.Area.AreaName;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            var details = _DbContext.InspOrderDetail.AsNoTracking()
                .Where(x => x.InspOrderId == id)
                .OrderBy(x => x.InspSn)
                .ThenBy(x => x.InspOrderDetailId)
                .ToList();
            var sipItemMap = _DbContext.SipInspItem.AsNoTracking()
                .Where(x => x.SipId == dto.SipId)
                .ToDictionary(x => x.SipInspItemId);
            dto.InspOrderDetail = details
                .Select(d => ToInspOrderDetailDto(d, sipItemMap.GetValueOrDefault(d.SipInspItemId)))
                .ToList();
            return dto;
        }

        public PatrolInspOrderDto GetPatrolInspOrderById(int id)
        {
            var dto = (from a in _DbContext.InspOrder.AsNoTracking()
                       join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                       from b in inv.DefaultIfEmpty()
                       join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                       from c in sip.DefaultIfEmpty()
                       join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuTemp
                       from cu in cuTemp.DefaultIfEmpty()
                       join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                       from ru in ruTemp.DefaultIfEmpty()
                       join gu in _DbContext.User.AsNoTracking() on a.GeneratedBy equals gu.UserId into guTemp
                       from gu in guTemp.DefaultIfEmpty()
                       join ju in _DbContext.User.AsNoTracking() on a.JudgedBy equals ju.UserId into juTemp
                       from ju in juTemp.DefaultIfEmpty()
                       where a.InspOrderId == id
                       select new PatrolInspOrderDto
                       {
                           InspOrderId = a.InspOrderId,
                           InspOrderDate = a.InspOrderDate,
                           InspOrderNo = a.InspOrderNo,
                           InspOrderStatus = a.InspOrderStatus,
                           SourceType = a.SourceType,
                           SourceId = a.SourceId,
                           ControlPlanStage = a.ControlPlanStage,
                           InventoryId = a.InventoryId,
                           InventoryCode = b.InventoryCode,
                           InventoryName = b.InventoryName,
                           BatchNo = a.BatchNo,
                           SipId = a.SipId,
                           SipName = c == null ? "" : c.SipName,
                           SipVersion = c == null ? "" : c.SipVersion,
                           InspType = a.InspType,
                           InspResult = a.InspResult,
                           Qty = a.Qty,
                           QualifiedQty = a.QualifiedQty,
                           Memo = a.Memo,
                           CreatedBy = a.CreatedBy,
                           CreatedAt = a.CreatedAt,
                           CreatedByName = cu != null ? cu.UserName : null,
                           ReviewedBy = a.ReviewedBy,
                           ReviewedAt = a.ReviewedAt,
                           ReviewedByName = ru != null ? ru.UserName : null,
                           GeneratedBy = a.GeneratedBy,
                           GeneratedAt = a.GeneratedAt,
                           GeneratedByName = gu != null ? gu.UserName : null,
                           JudgedBy = a.JudgedBy,
                           JudgedAt = a.JudgedAt,
                           JudgedByName = ju != null ? ju.UserName : null,
                           MachineNo = a.MachineNo,
                           Technician = a.Technician,
                           InspOrderImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                             where aa.SourceType == "InspOrder" && aa.SourceId == a.InspOrderId
                                             select new AttachmentDto
                                             {
                                                 AttachmentId = aa.AttachmentId,
                                                 ServerPath = aa.ServerPath,
                                                 SourceType = aa.SourceType,
                                                 SourceId = aa.SourceId,
                                                 FileName = aa.FileName,
                                                 FileType = aa.FileType,
                                                 ServerFileName = aa.ServerFileName,
                                                 UploadDateTime = aa.UploadDateTime,
                                                 Memo = aa.Memo
                                             }).ToList()
                       }).FirstOrDefault();
            if (dto == null) return null;

            switch (dto.SourceType)
            {
                case "WorkOrder":
                    {
                        var workOrder = _DbContext.WorkOrder.AsNoTracking().Include(m => m.MfgOrder).Where(x => x.WorkOrderId == dto.SourceId).FirstOrDefault();
                        if (workOrder != null)
                        {
                            dto.SourceOrderNo = workOrder.WorkOrderNo;
                            dto.MfgOrderNo = workOrder.MfgOrder.MfgOrderNo;
                            dto.WorkOrderQty = workOrder.Qty;
                            var workCenterAsgmt = _DbContext.WorkOrderCenterAsgmt
                                .Include(m => m.WorkCenter)
                                .Include(m => m.WorkCenter.Area)
                                .Where(m => m.WorkOrderId == dto.SourceId && m.RcdStatus == (int)RcdStatus.Active)
                                .FirstOrDefault();
                            if (workCenterAsgmt != null)
                            {
                                dto.AreaId = workCenterAsgmt.WorkCenter.AreaId;
                                dto.AreaCode = workCenterAsgmt.WorkCenter.Area.AreaCode;
                                dto.AreaName = workCenterAsgmt.WorkCenter.Area.AreaName;
                            }
                        }
                    }
                    break;
                default:
                    break;
            }

            var details = _DbContext.InspOrderDetail.AsNoTracking()
                .Where(x => x.InspOrderId == id)
                .OrderBy(x => x.InspSn)
                .ThenBy(x => x.InspOrderDetailId)
                .ToList();
            var sipItemMap = _DbContext.SipInspItem.AsNoTracking()
                .Where(x => x.SipId == dto.SipId)
                .ToDictionary(x => x.SipInspItemId);
            dto.InspOrderDetail = details
                .Select(d => ToInspOrderDetailDto(d, sipItemMap.GetValueOrDefault(d.SipInspItemId)))
                .ToList();
            return dto;
        }

        public FinalInspOrderDto GetFinalInspOrderById(int id)
        {
            var dto = (from a in _DbContext.InspOrder.AsNoTracking()
                       join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                       from b in inv.DefaultIfEmpty()
                       join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                       from c in sip.DefaultIfEmpty()
                       join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuTemp
                       from cu in cuTemp.DefaultIfEmpty()
                       join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                       from ru in ruTemp.DefaultIfEmpty()
                       join gu in _DbContext.User.AsNoTracking() on a.GeneratedBy equals gu.UserId into guTemp
                       from gu in guTemp.DefaultIfEmpty()
                       join ju in _DbContext.User.AsNoTracking() on a.JudgedBy equals ju.UserId into juTemp
                       from ju in juTemp.DefaultIfEmpty()
                       where a.InspOrderId == id
                       select new FinalInspOrderDto
                       {
                           InspOrderId = a.InspOrderId,
                           InspOrderDate = a.InspOrderDate,
                           InspOrderNo = a.InspOrderNo,
                           InspOrderStatus = a.InspOrderStatus,
                           SourceType = a.SourceType,
                           SourceId = a.SourceId,
                           ControlPlanStage = a.ControlPlanStage,
                           InventoryId = a.InventoryId,
                           InventoryCode = b.InventoryCode,
                           InventoryName = b.InventoryName,
                           BatchNo = a.BatchNo,
                           SipId = a.SipId,
                           SipName = c == null ? "" : c.SipName,
                           SipVersion = c == null ? "" : c.SipVersion,
                           InspType = a.InspType,
                           InspResult = a.InspResult,
                           Qty = a.Qty,
                           QualifiedQty = a.QualifiedQty,
                           Memo = a.Memo,
                           CreatedBy = a.CreatedBy,
                           CreatedAt = a.CreatedAt,
                           CreatedByName = cu != null ? cu.UserName : null,
                           ReviewedBy = a.ReviewedBy,
                           ReviewedAt = a.ReviewedAt,
                           ReviewedByName = ru != null ? ru.UserName : null,
                           GeneratedBy = a.GeneratedBy,
                           GeneratedAt = a.GeneratedAt,
                           GeneratedByName = gu != null ? gu.UserName : null,
                           JudgedBy = a.JudgedBy,
                           JudgedAt = a.JudgedAt,
                           JudgedByName = ju != null ? ju.UserName : null,
                           MachineNo = a.MachineNo,
                           Technician = a.Technician,
                           InspOrderDefectDetail = (from x in _DbContext.InspOrderDefectDetail.Include(m => m.Defect)
                                                    where x.InspOrderId == a.InspOrderId
                                                    select new InspOrderDefectDetailDto()
                                                    {
                                                        InspOrderDefectDetailId = x.InspOrderDefectDetailId,
                                                        InspOrderId = x.InspOrderId,
                                                        DefectId = x.DefectId,
                                                        DefectCode = x.Defect.DefectCode,
                                                        DefectName = x.Defect.DefectName,
                                                        Quantity = x.Quantity,
                                                    }).ToList(),
                           InspOrderImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                             where aa.SourceType == "InspOrder" && aa.SourceId == a.InspOrderId
                                             select new AttachmentDto
                                             {
                                                 AttachmentId = aa.AttachmentId,
                                                 ServerPath = aa.ServerPath,
                                                 SourceType = aa.SourceType,
                                                 SourceId = aa.SourceId,
                                                 FileName = aa.FileName,
                                                 FileType = aa.FileType,
                                                 ServerFileName = aa.ServerFileName,
                                                 UploadDateTime = aa.UploadDateTime,
                                                 Memo = aa.Memo
                                             }).ToList()
                       }).FirstOrDefault();
            if (dto == null) return null;

            switch (dto.SourceType)
            {
                case "ProdCpltOrder":
                    {
                        var prodCpltOrder = _DbContext.ProdCpltOrder.AsNoTracking().Include(m => m.Area).Include(m => m.MfgOrder).Where(x => x.ProdCpltOrderId == dto.SourceId).FirstOrDefault();
                        if (prodCpltOrder != null)
                        {
                            dto.SourceOrderNo = prodCpltOrder.OrderNo;
                            dto.MfgOrderNo = prodCpltOrder.MfgOrder.MfgOrderNo;
                            dto.AreaId = prodCpltOrder.Area.AreaId;
                            dto.AreaCode = prodCpltOrder.Area.AreaCode;
                            dto.AreaName = prodCpltOrder.Area.AreaName;
                        }
                    }
                    break;
                default:
                    break;
            }

            var details = _DbContext.InspOrderDetail.AsNoTracking()
                .Where(x => x.InspOrderId == id)
                .OrderBy(x => x.InspSn)
                .ThenBy(x => x.InspOrderDetailId)
                .ToList();
            var sipItemMap = _DbContext.SipInspItem.AsNoTracking()
                .Where(x => x.SipId == dto.SipId)
                .ToDictionary(x => x.SipInspItemId);
            dto.InspOrderDetail = details
                .Select(d => ToInspOrderDetailDto(d, sipItemMap.GetValueOrDefault(d.SipInspItemId)))
                .ToList();
            return dto;
        }

        private void EnsureInspOrderEditable(InspOrder order)
        {
            if (order.InspOrderStatus == (int)InspOrderStatus.Review)
                throw new BusinessException("质检单已进入审核状态，无法修改");
        }

        //private decimal CalcQualifiedQtyFromDetails(int inspOrderId)
        //{
        //    var details = _DbContext.InspOrderDetail.AsNoTracking()
        //        .Where(x => x.InspOrderId == inspOrderId)
        //        .ToList();
        //    if (details.Count == 0) return 0;

        //    return details
        //        .GroupBy(x => x.InspSn)
        //        .Count(g => g.All(x => x.InspResult == (int)InspItemResult.Qualified));
        //}

        public int CreateInspOrder(InspOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("质检单数据不能为空");
                if (entity.InventoryId <= 0) throw new BusinessException("检验产品不能为空");

                ValidateInspOrderSource(entity.SourceType, entity.SourceId);

                Sip sip = null;
                if (entity.SipId != null)
                {
                    sip = _DbContext.Sip.AsNoTracking().FirstOrDefault(x => x.SipId == entity.SipId);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                }
                if (string.IsNullOrEmpty(entity.InspOrderNo))
                {
                    entity.InspOrderNo = _SystemMgmtService.GetOrderNo((int)OrderType.InspOrder);
                }
                var createdBy = entity.CreatedBy ?? 0;
                EnsureOpUserExists(createdBy);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = entity.CreatedAt ?? DateTime.Now;
                    var order = new InspOrder
                    {
                        InspOrderDate = entity.InspOrderDate,
                        InspOrderNo = entity.InspOrderNo,
                        InspOrderStatus = (int)InspOrderStatus.Create,
                        SourceType = string.IsNullOrWhiteSpace(entity.SourceType) ? InspOrderSourceManual : entity.SourceType,
                        SourceId = entity.SourceId,
                        ControlPlanStage = entity.ControlPlanStage > 0 ? entity.ControlPlanStage : sip.SipType,
                        InspType = entity.InspType,
                        InspResult = 0,
                        InventoryId = entity.InventoryId,
                        BatchNo = entity.BatchNo ?? "",
                        SipId = entity.SipId,
                        Qty = entity.Qty,
                        QualifiedQty = entity.QualifiedQty,
                        Memo = entity.Memo ?? "",
                        CreatedAt = entity.CreatedAt,
                        CreatedBy = entity.CreatedBy,
                        GeneratedAt = entity.GeneratedAt,
                        GeneratedBy = entity.GeneratedBy,
                        ErpInspOrderNo = "",
                        MachineNo = entity.MachineNo ?? "",
                        Technician = entity.Technician ?? ""
                    };
                    _DbContext.InspOrder.Add(order);
                    _DbContext.SaveChanges();

                    var inspOrderDetails = new List<InspOrderDetail>();
                    foreach (var detail in entity.InspOrderDetail)
                    {
                        inspOrderDetails.Add(new InspOrderDetail()
                        {
                            InspOrderId = order.InspOrderId,
                            InspItemValue = detail.InspItemValue ?? "",
                            InspResult = detail.InspResult,
                            InspSn = detail.InspSn,
                            InventorySn = detail.InventorySn,
                            SipInspItemId = detail.SipInspItemId
                        });
                    }
                    if (inspOrderDetails.Count > 0)
                    {
                        _DbContext.InspOrderDetail.AddRange(inspOrderDetails);
                        _DbContext.SaveChanges();
                    }

                    var inspOrderDefectDetails = new List<InspOrderDefectDetail>();
                    foreach (var detail in entity.InspOrderDefectDetail)
                    {
                        inspOrderDefectDetails.Add(new InspOrderDefectDetail()
                        {
                            InspOrderId = order.InspOrderId,
                            DefectId = detail.DefectId,
                            Quantity = detail.Quantity
                        });
                    }
                    if (inspOrderDefectDetails.Count > 0)
                    {
                        _DbContext.InspOrderDefectDetail.AddRange(inspOrderDefectDetails);
                        _DbContext.SaveChanges();
                    }

                    if (entity.InspOrderImage != null && entity.InspOrderImage.Count > 0)
                    {
                        foreach (var item in entity.InspOrderImage)
                        {
                            if (!string.IsNullOrEmpty(item.ServerPath))
                            {
                                _DbContext.Attachment.Add(new Attachment()
                                {
                                    AttachmentId = 0,
                                    SourceType = "InspOrder",
                                    SourceId = order.InspOrderId,
                                    ServerPath = item.ServerPath,
                                    FileType = Path.GetExtension(item.ServerPath),
                                    FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                    FileMD5 = "",
                                    ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                    UploadDateTime = DateTime.Now,
                                    Memo = item.Memo ?? "",
                                });

                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    ts.Commit();
                    return order.InspOrderId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int GenerateInspOrder(InspOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("质检单数据不能为空");
                if (entity.InventoryId <= 0) throw new BusinessException("检验产品不能为空");

                ValidateInspOrderSource(entity.SourceType, entity.SourceId);

                if (_DbContext.InspOrder.Any(m => m.SourceType == entity.SourceType && m.SourceId == entity.SourceId
                && m.ControlPlanStage == entity.ControlPlanStage && m.InspType == entity.InspType && m.InspOrderStatus == (int)InspOrderStatus.Wait))
                {
                    throw new BusinessException("当前工单仍有待检的首件申请未处理");
                }

                Sip sip = null;
                if (entity.SipId != null)
                {
                    sip = _DbContext.Sip.AsNoTracking().FirstOrDefault(x => x.SipId == entity.SipId);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                }
                if (entity.ControlPlanStage <= 0 && sip == null)
                    throw new BusinessException("控制计划阶段不能为空");
                if (string.IsNullOrEmpty(entity.InspOrderNo))
                {
                    entity.InspOrderNo = _SystemMgmtService.GetOrderNo((int)OrderType.InspOrder);
                }

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var now = entity.CreatedAt ?? DateTime.Now;
                    var order = new InspOrder
                    {
                        InspOrderDate = entity.InspOrderDate,
                        InspOrderNo = entity.InspOrderNo,
                        InspOrderStatus = (int)InspOrderStatus.Wait,
                        SourceType = string.IsNullOrWhiteSpace(entity.SourceType) ? InspOrderSourceManual : entity.SourceType,
                        SourceId = entity.SourceId,
                        ControlPlanStage = entity.ControlPlanStage > 0 ? entity.ControlPlanStage : sip.SipType,
                        InspType = entity.InspType,
                        InspResult = 0,
                        InventoryId = entity.InventoryId,
                        BatchNo = entity.BatchNo ?? "",
                        SipId = entity.SipId,
                        Qty = entity.Qty,
                        QualifiedQty = entity.QualifiedQty,
                        Memo = entity.Memo ?? "",
                        GeneratedAt = entity.GeneratedAt,
                        GeneratedBy = entity.GeneratedBy,
                        ErpInspOrderNo = "",
                        MachineNo = entity.MachineNo ?? "",
                        Technician = entity.Technician ?? ""
                    };
                    _DbContext.InspOrder.Add(order);
                    _DbContext.SaveChanges();

                    var inspOrderDetails = new List<InspOrderDetail>();
                    foreach (var detail in entity.InspOrderDetail ?? Enumerable.Empty<InspOrderDetailDto>())
                    {
                        inspOrderDetails.Add(new InspOrderDetail()
                        {
                            InspOrderId = order.InspOrderId,
                            InspItemValue = detail.InspItemValue ?? "",
                            InspResult = detail.InspResult,
                            InspSn = detail.InspSn,
                            InventorySn = detail.InventorySn,
                            SipInspItemId = detail.SipInspItemId
                        });
                    }
                    if (inspOrderDetails.Count > 0)
                    {
                        _DbContext.InspOrderDetail.AddRange(inspOrderDetails);
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                    return order.InspOrderId;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int PushPatrolInspOrders()
        {
            CleanupStalePatrolInspOrders();

            var now = DateTime.Now;
            RefreshWaitPatrolGeneratedAtForCurrentShift(now);
            if (PatrolInspSchedule.IsMealBreak(now))
                return 0;

            var pushed = 0;

            var runningWorkOrders = _DbContext.WorkOrder.AsNoTracking()
                .Where(w => w.WorkOrderStatus == (int)WorkOrderStatus.InProcess)
                .Select(w => new { w.WorkOrderId, w.ProductId, w.WorkOrderNo })
                .ToList();
            if (runningWorkOrders.Count == 0)
                return 0;

            var workOrderIds = runningWorkOrders.Select(w => w.WorkOrderId).ToList();
            var firstArticleType = (int)InspType.FirstArticleInspection;
            var patrolType = (int)InspType.PatrolInspection;
            var waitStatus = (int)InspOrderStatus.Wait;
            var judgeStatus = (int)InspOrderStatus.Judge;
            var reviewStatus = (int)InspOrderStatus.Review;
            var qualified = (int)InspOrderResult.Qualified;

            var latestFirstArticles = _DbContext.InspOrder.AsNoTracking()
                .Where(o => o.SourceType == InspOrderSourceWorkOrder
                    && workOrderIds.Contains(o.SourceId)
                    && o.InspType == firstArticleType)
                .AsEnumerable()
                .GroupBy(o => o.SourceId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.InspOrderId).First());

            var patrolStats = _DbContext.InspOrder.AsNoTracking()
                .Where(o => o.SourceType == InspOrderSourceWorkOrder
                    && workOrderIds.Contains(o.SourceId)
                    && o.InspType == patrolType)
                .Select(o => new { o.SourceId, o.InspOrderStatus, o.GeneratedAt })
                .AsEnumerable()
                .GroupBy(o => o.SourceId)
                .ToDictionary(
                    g => g.Key,
                    g => (
                        Count: g.Count(),
                        HasWait: g.Any(x => x.InspOrderStatus == waitStatus),
                        LastGeneratedAt: g.Max(x => (DateTime?)x.GeneratedAt)));

            var activeAsgmt = (int)RcdStatus.Active;
            var workCenterCodeByWorkOrder = (
                from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                join wc in _DbContext.WorkCenter.AsNoTracking() on asgmt.WorkCenterId equals wc.WorkCenterId
                where workOrderIds.Contains(asgmt.WorkOrderId) && asgmt.RcdStatus == activeAsgmt
                select new { asgmt.WorkOrderId, asgmt.RcdTimestamp, wc.WorkCenterCode }
            ).AsEnumerable()
                .GroupBy(x => x.WorkOrderId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(x => x.RcdTimestamp).First().WorkCenterCode ?? "");

            foreach (var wo in runningWorkOrders)
            {
                try
                {
                    if (!latestFirstArticles.TryGetValue(wo.WorkOrderId, out var firstArticle))
                        continue;
                    // 首件检已判定合格即可推送（含后续已审核）
                    if ((firstArticle.InspOrderStatus != judgeStatus && firstArticle.InspOrderStatus != reviewStatus)
                        || firstArticle.InspResult != qualified
                        || !firstArticle.JudgedAt.HasValue
                        || firstArticle.CreatedBy <= 0)
                        continue;

                    patrolStats.TryGetValue(wo.WorkOrderId, out var stats);
                    if (stats.HasWait)
                        continue;

                    // 首张：判定时间 + 2 小时工作时间；后续：上一张计划推送时间 + 2 小时工作时间。
                    // 吃饭时段不计入。补推时记计划节拍，避免完成时间把后续档期往后拖。
                    var anchor = stats.LastGeneratedAt ?? firstArticle.JudgedAt.Value;
                    var nextDue = PatrolInspSchedule.NextDue(anchor);
                    if (now < nextDue)
                        continue;

                    workCenterCodeByWorkOrder.TryGetValue(wo.WorkOrderId, out var machineNo);
                    var opUserId = firstArticle.CreatedBy;
                    GenerateInspOrder(new InspOrderDto
                    {
                        InspOrderDate = DateOnly.FromDateTime(now),
                        SourceType = InspOrderSourceWorkOrder,
                        SourceId = wo.WorkOrderId,
                        ControlPlanStage = (int)ControlPlanStage.IPQC,
                        InspType = patrolType,
                        InventoryId = wo.ProductId,
                        SipId = null,
                        Qty = 0,
                        QualifiedQty = 0,
                        BatchNo = "",
                        Memo = "系统定时推送",
                        GeneratedAt = nextDue,
                        GeneratedBy = Convert.ToInt32(opUserId),
                        MachineNo = machineNo ?? "",
                        Technician = "",
                        InspOrderDetail = new List<InspOrderDetailDto>()
                    });
                    pushed++;
                    patrolStats[wo.WorkOrderId] = (stats.Count + 1, true, nextDue);
                }
                catch (Exception ex)
                {
                    _Logger.LogError(ex, "PushPatrolInspOrders failed for WorkOrderId={WorkOrderId}", wo.WorkOrderId);
                }
            }

            return pushed;
        }

        /// <summary>
        /// 工单已完工或已关闭时，删除其上仍为待检的巡检单。
        /// </summary>
        private int CleanupStalePatrolInspOrders()
        {
            var finishedStatuses = new[]
            {
                (int)WorkOrderStatus.Completed,
                (int)WorkOrderStatus.Closed
            };
            var waitStatus = (int)InspOrderStatus.Wait;
            var patrolType = (int)InspType.PatrolInspection;

            var staleOrders = (
                from o in _DbContext.InspOrder
                join w in _DbContext.WorkOrder on o.SourceId equals w.WorkOrderId
                where o.SourceType == InspOrderSourceWorkOrder
                    && o.InspType == patrolType
                    && o.InspOrderStatus == waitStatus
                    && finishedStatuses.Contains(w.WorkOrderStatus)
                select o
            ).ToList();

            if (staleOrders.Count == 0)
                return 0;

            var ids = staleOrders.Select(o => o.InspOrderId).ToList();
            using (var ts = _DbContext.Database.BeginTransaction())
            {
                _DbContext.InspOrderDefectDetail.RemoveRange(
                    _DbContext.InspOrderDefectDetail.Where(x => ids.Contains(x.InspOrderId)));
                _DbContext.SaveChanges();
                _DbContext.InspOrderDetail.RemoveRange(
                    _DbContext.InspOrderDetail.Where(x => ids.Contains(x.InspOrderId)));
                _DbContext.SaveChanges();
                _DbContext.InspOrder.RemoveRange(staleOrders);
                _DbContext.SaveChanges();
                ts.Commit();
            }

            _Logger.LogInformation(
                "CleanupStalePatrolInspOrders removed {Count} pending patrol insp order(s) for completed/closed work orders",
                ids.Count);
            return ids.Count;
        }

        /// <summary>
        /// 当前时刻已进入所属班次（now &gt; 班次开始）时，若运行中工单上仍有
        /// 推送时间早于本班次开始的待检巡检单，则将其 GeneratedAt 刷新为当前时间，
        /// 避免跨班后仍按上一班推送时间参与间隔计算。
        /// </summary>
        private int RefreshWaitPatrolGeneratedAtForCurrentShift(DateTime now)
        {
            if (!TryGetCurrentShiftStart(now, out var shiftStart))
                return 0;
            if (now <= shiftStart)
                return 0;

            var waitStatus = (int)InspOrderStatus.Wait;
            var patrolType = (int)InspType.PatrolInspection;
            var inProcess = (int)WorkOrderStatus.InProcess;

            var staleWaitOrders = (
                from o in _DbContext.InspOrder
                join w in _DbContext.WorkOrder on o.SourceId equals w.WorkOrderId
                where o.SourceType == InspOrderSourceWorkOrder
                    && o.InspType == patrolType
                    && o.InspOrderStatus == waitStatus
                    && w.WorkOrderStatus == inProcess
                    && o.GeneratedAt < shiftStart
                select o
            ).ToList();

            if (staleWaitOrders.Count == 0)
                return 0;

            foreach (var order in staleWaitOrders)
            {
                order.InspOrderDate = DateOnly.FromDateTime(now);
                order.GeneratedAt = now;
            }
            _DbContext.SaveChanges();

            _Logger.LogInformation(
                "RefreshWaitPatrolGeneratedAtForCurrentShift updated {Count} wait patrol(s) to {Now} (shiftStart={ShiftStart})",
                staleWaitOrders.Count, now, shiftStart);
            return staleWaitOrders.Count;
        }

        /// <summary>
        /// 解析 now 所属班次窗口的开始时间（覆盖跨天班：检查昨天与今天）。
        /// </summary>
        private bool TryGetCurrentShiftStart(DateTime now, out DateTime shiftStart)
        {
            shiftStart = default;
            var shifts = _DbContext.WorkShift.AsNoTracking().ToList();
            if (shifts.Count == 0)
                return false;

            var today = DateOnly.FromDateTime(now);
            foreach (var day in new[] { today, today.AddDays(-1) })
            {
                foreach (var shift in shifts)
                {
                    var (ws, we) = GetShiftWindowLocal(day, shift);
                    if (now >= ws && now < we)
                    {
                        shiftStart = ws;
                        return true;
                    }
                }
            }
            return false;
        }

        private static (DateTime Start, DateTime End) GetShiftWindowLocal(DateOnly day, WorkShift workShift)
        {
            if (workShift.IsCrossDay == 1)
            {
                return (
                    day.ToDateTime(workShift.StartTime),
                    day.AddDays(1).ToDateTime(workShift.EndTime));
            }

            return (
                day.ToDateTime(workShift.StartTime),
                day.ToDateTime(workShift.EndTime));
        }

        public void UpdateInspOrder(InspOrderDto entity)
        {
            try
            {
                if (entity == null || entity.InspOrderId <= 0)
                    throw new BusinessException("数据无效");

                var order = _DbContext.InspOrder
                    .Include(x => x.InspOrderDetail)
                    .FirstOrDefault(x => x.InspOrderId == entity.InspOrderId);
                if (order == null)
                    throw new BusinessException("质检单不存在");
                EnsureInspOrderEditable(order);
                if (!(order.InspOrderStatus == (int)InspOrderStatus.Wait || order.InspOrderStatus == (int)InspOrderStatus.Create))
                    throw new BusinessException("只有等待和检验状态的质检单才能修改");

                ValidateInspOrderSource(entity.SourceType, entity.SourceId);

                var sip = _DbContext.Sip.AsNoTracking().FirstOrDefault(x => x.SipId == entity.SipId);
                if (sip == null) throw new BusinessException("质检规程不存在");

                var incoming = entity.InspOrderDetail ?? new List<InspOrderDetailDto>();

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    order.InspOrderStatus = (int)InspOrderStatus.Create;
                    order.InspOrderDate = entity.InspOrderDate;
                    order.SourceType = string.IsNullOrWhiteSpace(entity.SourceType) ? InspOrderSourceManual : entity.SourceType;
                    order.SourceId = entity.SourceId;
                    order.ControlPlanStage = entity.ControlPlanStage > 0 ? entity.ControlPlanStage : sip.SipType;
                    order.InventoryId = entity.InventoryId;
                    order.BatchNo = entity.BatchNo;
                    order.SipId = entity.SipId;
                    order.Qty = entity.Qty;
                    order.QualifiedQty = entity.QualifiedQty;
                    order.Memo = entity.Memo;
                    order.CreatedBy = entity.CreatedBy;
                    order.CreatedAt = entity.CreatedAt;
                    order.MachineNo = entity.MachineNo;
                    order.Technician = entity.Technician;

                    foreach (var old in order.InspOrderDetail.ToList())
                    {
                        if (!incoming.Any(x => x.InspOrderDetailId == old.InspOrderDetailId && old.InspOrderDetailId > 0))
                            _DbContext.InspOrderDetail.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    foreach (var item in incoming)
                    {
                        if (item == null) continue;
                        var existing = item.InspOrderDetailId > 0
                            ? order.InspOrderDetail.FirstOrDefault(x => x.InspOrderDetailId == item.InspOrderDetailId)
                            : null;
                        if (existing == null)
                        {
                            _DbContext.InspOrderDetail.Add(new InspOrderDetail
                            {
                                InspOrderId = order.InspOrderId,
                                InspSn = item.InspSn,
                                InventorySn = item.InventorySn,
                                SipInspItemId = item.SipInspItemId,
                                InspItemValue = item.InspItemValue ?? "",
                                InspResult = item.InspResult
                            });
                        }
                        else
                        {
                            existing.InspSn = item.InspSn;
                            existing.InventorySn = item.InventorySn;
                            existing.SipInspItemId = item.SipInspItemId;
                            existing.InspItemValue = item.InspItemValue ?? "";
                            existing.InspResult = item.InspResult;
                        }
                    }
                    _DbContext.SaveChanges();

                    var incoming_2 = entity.InspOrderDefectDetail ?? new List<InspOrderDefectDetailDto>();

                    foreach (var old in order.InspOrderDefectDetail.ToList())
                    {
                        if (!incoming_2.Any(x => x.InspOrderDefectDetailId == old.InspOrderDefectDetailId && old.InspOrderDefectDetailId > 0))
                            _DbContext.InspOrderDefectDetail.Remove(old);
                    }
                    _DbContext.SaveChanges();

                    foreach (var item in incoming_2)
                    {
                        if (item == null) continue;
                        var existing = item.InspOrderDefectDetailId > 0
                            ? order.InspOrderDefectDetail.FirstOrDefault(x => x.InspOrderDefectDetailId == item.InspOrderDefectDetailId)
                            : null;
                        if (existing == null)
                        {
                            _DbContext.InspOrderDefectDetail.Add(new InspOrderDefectDetail
                            {
                                InspOrderId = order.InspOrderId,
                                DefectId = item.DefectId,
                                Quantity = item.Quantity
                            });
                        }
                        else
                        {
                            existing.DefectId = item.DefectId;
                            existing.Quantity = item.Quantity;
                        }
                    }

                    _DbContext.SaveChanges();

                    _DbContext.Attachment.RemoveRange(_DbContext.Attachment.Where(m => m.SourceType == "InspOrder" && m.SourceId == order.InspOrderId));
                    _DbContext.SaveChanges();
                    if (entity.InspOrderImage != null && entity.InspOrderImage.Count > 0)
                    {
                        foreach (var item in entity.InspOrderImage)
                        {
                            if (!string.IsNullOrEmpty(item.ServerPath))
                            {
                                _DbContext.Attachment.Add(new Attachment()
                                {
                                    AttachmentId = 0,
                                    SourceType = "InspOrder",
                                    SourceId = order.InspOrderId,
                                    ServerPath = item.ServerPath,
                                    FileType = Path.GetExtension(item.ServerPath),
                                    FileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                    FileMD5 = "",
                                    ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath),
                                    UploadDateTime = DateTime.Now,
                                    Memo = item.Memo ?? "",
                                });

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

        public void DeleteInspOrderById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (!(order.InspOrderStatus == (int)InspOrderStatus.Create || order.InspOrderStatus == (int)InspOrderStatus.Wait))
                        throw new BusinessException("只有等待或创建状态的质检单才能删除");

                    if (order.SourceType == "ProdCpltOrder" && order.SourceId > 0)
                    {
                        var cpltOrder = _DbContext.ProdCpltOrder.Find(order.SourceId);
                        if (cpltOrder != null)
                        {
                            if (cpltOrder.OrderStatus != (int)ProdCpltOrderStatus.Create)
                            {
                                throw new BusinessException("完工单已入库，无法删除");
                            }
                            else
                            {
                                _DbContext.ProdCpltOrder.Remove(cpltOrder);
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    _DbContext.InspOrderDefectDetail.RemoveRange(_DbContext.InspOrderDefectDetail.Where(x => x.InspOrderId == id));
                    _DbContext.SaveChanges();
                    _DbContext.InspOrderDetail.RemoveRange(_DbContext.InspOrderDetail.Where(x => x.InspOrderId == id));
                    _DbContext.SaveChanges();
                    _DbContext.InspOrder.Remove(order);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<FirstArticleInspOrderDto> GetFirstArticleInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult)
        {
            if (orderStatus == null)
            {
                throw new BusinessException("单据状态不可为空");
            }
            if (startDate == null)
            {
                throw new BusinessException("开始日期不可为空");
            }
            if (endDate == null)
            {
                throw new BusinessException("结束日期不可为空");
            }
            var controlPlanStage = (int)SipType.IPQC;
            var inspType = (int)InspType.FirstArticleInspection;
            var query = from a in _DbContext.InspOrder.AsNoTracking()
                        join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                        from b in inv.DefaultIfEmpty()
                        join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                        from c in sip.DefaultIfEmpty()
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuTemp
                        from cu in cuTemp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                        from ru in ruTemp.DefaultIfEmpty()
                        join gu in _DbContext.User.AsNoTracking() on a.GeneratedBy equals gu.UserId into guTemp
                        from gu in guTemp.DefaultIfEmpty()
                        join ju in _DbContext.User.AsNoTracking() on a.JudgedBy equals ju.UserId into juTemp
                        from ju in juTemp.DefaultIfEmpty()
                        where a.ControlPlanStage == controlPlanStage && a.InspType == inspType && a.InspOrderDate >= startDate && a.InspOrderDate <= endDate && a.InspOrderStatus == orderStatus
                        select new FirstArticleInspOrderDto
                        {
                            InspOrderId = a.InspOrderId,
                            InspOrderDate = a.InspOrderDate,
                            InspOrderNo = a.InspOrderNo,
                            InspOrderStatus = a.InspOrderStatus,
                            SourceType = a.SourceType,
                            SourceId = a.SourceId,
                            ControlPlanStage = a.ControlPlanStage,
                            InventoryId = a.InventoryId,
                            InventoryCode = b.InventoryCode,
                            InventoryName = b.InventoryName,
                            BatchNo = a.BatchNo,
                            SipId = a.SipId,
                            SipName = c == null ? "" : c.SipName,
                            SipVersion = c == null ? "" : c.SipVersion,
                            SipStatus = c == null ? 0 : c.SipStatus,
                            InspType = a.InspType,
                            Qty = a.Qty,
                            QualifiedQty = a.QualifiedQty,
                            Memo = a.Memo,
                            CreatedBy = a.CreatedBy,
                            CreatedAt = a.CreatedAt,
                            CreatedByName = cu != null ? cu.UserName : null,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedAt = a.ReviewedAt,
                            ReviewedByName = ru != null ? ru.UserName : null,
                            GeneratedBy = a.GeneratedBy,
                            GeneratedAt = a.GeneratedAt,
                            GeneratedByName = gu != null ? gu.UserName : null,
                            JudgedBy = a.JudgedBy,
                            JudgedAt = a.JudgedAt,
                            JudgedByName = ju != null ? ju.UserName : null,
                            InspResult = a.InspResult,
                            MachineNo = a.MachineNo,
                            Technician = a.Technician,
                            InspOrderDetail = (from m in _DbContext.InspOrderDetail.Include(m => m.SipInspItem)
                                               where m.InspOrderId == a.InspOrderId
                                               select new Data.Dtos.InspOrderDetailDto()
                                               {
                                                   InspOrderId = m.InspOrderId,
                                                   InspOrderDetailId = m.InspOrderDetailId,
                                                   SipInspItemId = m.SipInspItemId,
                                                   InspItemValue = m.InspItemValue,
                                                   InspItemName = m.SipInspItem.InspItemName,
                                                   InspItemType = m.SipInspItem.InspItemType,
                                                   InventorySn = m.InventorySn,
                                                   InspSn = m.SipInspItem.InspItemSn,
                                                   ValueType = m.SipInspItem.ValueType,
                                                   InspResult = m.InspResult
                                               }).ToList(),
                            InspOrderImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                              where aa.SourceType == "InspOrder" && aa.SourceId == a.InspOrderId
                                              select new AttachmentDto
                                              {
                                                  AttachmentId = aa.AttachmentId,
                                                  ServerPath = aa.ServerPath,
                                                  SourceType = aa.SourceType,
                                                  SourceId = aa.SourceId,
                                                  FileName = aa.FileName,
                                                  FileType = aa.FileType,
                                                  ServerFileName = aa.ServerFileName,
                                                  UploadDateTime = aa.UploadDateTime,
                                                  Memo = aa.Memo
                                              }).ToList()
                        };
            if (inspResult != null)
            {
                query = query.Where(m => m.InspResult == inspResult);
            }
            if (!string.IsNullOrEmpty(inspOrderNo))
            {
                query = query.Where(m => m.InspOrderNo.Contains(inspOrderNo));
            }
            if (!string.IsNullOrEmpty(batchNo))
            {
                query = query.Where(m => m.BatchNo.Contains(batchNo));
            }
            if (inventoryId != null && inventoryId > 0)
            {
                query = query.Where(m => m.InventoryId == inventoryId);
            }
            if (!string.IsNullOrEmpty(inventoryCode))
            {
                query = query.Where(m => m.InventoryCode.Contains(inventoryCode));
            }

            var list = query.ToList();
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    switch (item.SourceType)
                    {
                        case "WorkOrder":
                            {
                                var workOrder = _DbContext.WorkOrder.AsNoTracking().Include(m => m.MfgOrder).Where(x => x.WorkOrderId == item.SourceId).FirstOrDefault();
                                if (workOrder != null)
                                {
                                    item.SourceOrderNo = workOrder.WorkOrderNo;
                                    item.MfgOrderNo = workOrder.MfgOrder.MfgOrderNo;
                                    var workCenterAsgmt = _DbContext.WorkOrderCenterAsgmt
                                        .Include(m => m.WorkCenter)
                                        .Include(m => m.WorkCenter.Area)
                                        .Where(m => m.WorkOrderId == item.SourceId && m.RcdStatus == (int)RcdStatus.Active)
                                        .FirstOrDefault();
                                    if (workCenterAsgmt != null)
                                    {
                                        item.AreaId = workCenterAsgmt.WorkCenter.AreaId;
                                        item.AreaCode = workCenterAsgmt.WorkCenter.Area.AreaCode;
                                        item.AreaName = workCenterAsgmt.WorkCenter.Area.AreaName;
                                    }
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            if (areaId != null && areaId > 0)
            {
                list = list.Where(m => m.AreaId == areaId).ToList();
            }
            if (!string.IsNullOrEmpty(batchNo))
            {
                list = list.Where(m => m.BatchNo.Contains(batchNo)).ToList();
            }
            foreach (var item in list)
            {
                if (item.InspOrderStatus == (int)InspOrderStatus.Wait)
                {
                    var sips = _DbContext.Sip.AsNoTracking()
        .Where(s => s.InventoryId == item.InventoryId
                    && s.SipType == (int)SipType.IPQC
                    && s.InspType == (int)InspType.FirstArticleInspection
                    && s.SipStatus != (int)SipStatus.Obsolete)
        .Select(s => new { s.SipId, s.InventoryId, s.SipVersion, s.SipStatus })
        .ToList();
                    var latestSipId = 0;
                    if (sips != null && sips.Count > 0)
                    {
                        latestSipId = sips
                           .OrderByDescending(s => ParseSipVersionKey(s.SipVersion))
                           .ThenByDescending(s => s.SipId)
                           .Select(m => m.SipId)
                           .First();
                    }
                    if (latestSipId != 0)
                    {
                        var sip = _DbContext.Sip.Find(latestSipId);
                        if (sip != null)
                        {
                            item.SipId = sip.SipId;
                            item.SipName = sip.SipName;
                            item.SipVersion = sip.SipVersion;
                            item.SipStatus = sip.SipStatus;
                        }
                    }
                }
            }
            return list;
        }

        public List<PatrolInspOrderDto> GetPatrolInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult)
        {
            if (orderStatus == null)
            {
                throw new BusinessException("单据状态不可为空");
            }
            if (startDate == null)
            {
                throw new BusinessException("开始日期不可为空");
            }
            if (endDate == null)
            {
                throw new BusinessException("结束日期不可为空");
            }
            var controlPlanStage = (int)SipType.IPQC;
            var inspType = (int)InspType.PatrolInspection;
            var query = from a in _DbContext.InspOrder.AsNoTracking()
                        join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                        from b in inv.DefaultIfEmpty()
                        join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                        from c in sip.DefaultIfEmpty()
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuTemp
                        from cu in cuTemp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                        from ru in ruTemp.DefaultIfEmpty()
                        join gu in _DbContext.User.AsNoTracking() on a.GeneratedBy equals gu.UserId into guTemp
                        from gu in guTemp.DefaultIfEmpty()
                        join ju in _DbContext.User.AsNoTracking() on a.JudgedBy equals ju.UserId into juTemp
                        from ju in juTemp.DefaultIfEmpty()
                        where a.ControlPlanStage == controlPlanStage && a.InspType == inspType && a.InspOrderDate >= startDate && a.InspOrderDate <= endDate && a.InspOrderStatus == orderStatus
                        select new PatrolInspOrderDto
                        {
                            InspOrderId = a.InspOrderId,
                            InspOrderDate = a.InspOrderDate,
                            InspOrderNo = a.InspOrderNo,
                            InspOrderStatus = a.InspOrderStatus,
                            SourceType = a.SourceType,
                            SourceId = a.SourceId,
                            ControlPlanStage = a.ControlPlanStage,
                            InventoryId = a.InventoryId,
                            InventoryCode = b.InventoryCode,
                            InventoryName = b.InventoryName,
                            BatchNo = a.BatchNo,
                            SipId = a.SipId,
                            SipName = c == null ? "" : c.SipName,
                            SipVersion = c == null ? "" : c.SipVersion,
                            SipStatus = c == null ? 0 : c.SipStatus,
                            InspType = a.InspType,
                            Qty = a.Qty,
                            QualifiedQty = a.QualifiedQty,
                            Memo = a.Memo,
                            CreatedBy = a.CreatedBy,
                            CreatedAt = a.CreatedAt,
                            CreatedByName = cu != null ? cu.UserName : null,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedAt = a.ReviewedAt,
                            ReviewedByName = ru != null ? ru.UserName : null,
                            GeneratedBy = a.GeneratedBy,
                            GeneratedAt = a.GeneratedAt,
                            GeneratedByName = gu != null ? gu.UserName : null,
                            JudgedBy = a.JudgedBy,
                            JudgedAt = a.JudgedAt,
                            JudgedByName = ju != null ? ju.UserName : null,
                            InspResult = a.InspResult,
                            MachineNo = a.MachineNo,
                            Technician = a.Technician,
                            InspOrderDetail = (from m in _DbContext.InspOrderDetail.Include(m => m.SipInspItem)
                                               where m.InspOrderId == a.InspOrderId
                                               select new Data.Dtos.InspOrderDetailDto()
                                               {
                                                   InspOrderId = m.InspOrderId,
                                                   InspOrderDetailId = m.InspOrderDetailId,
                                                   SipInspItemId = m.SipInspItemId,
                                                   InspItemValue = m.InspItemValue,
                                                   InspItemName = m.SipInspItem.InspItemName,
                                                   InspItemType = m.SipInspItem.InspItemType,
                                                   InventorySn = m.InventorySn,
                                                   InspSn = m.SipInspItem.InspItemSn,
                                                   ValueType = m.SipInspItem.ValueType,
                                                   InspResult = m.InspResult
                                               }).ToList(),
                            InspOrderImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                              where aa.SourceType == "InspOrder" && aa.SourceId == a.InspOrderId
                                              select new AttachmentDto
                                              {
                                                  AttachmentId = aa.AttachmentId,
                                                  ServerPath = aa.ServerPath,
                                                  SourceType = aa.SourceType,
                                                  SourceId = aa.SourceId,
                                                  FileName = aa.FileName,
                                                  FileType = aa.FileType,
                                                  ServerFileName = aa.ServerFileName,
                                                  UploadDateTime = aa.UploadDateTime,
                                                  Memo = aa.Memo
                                              }).ToList()
                        };
            if (inspResult != null)
            {
                query = query.Where(m => m.InspResult == inspResult);
            }
            if (!string.IsNullOrEmpty(inspOrderNo))
            {
                query = query.Where(m => m.InspOrderNo.Contains(inspOrderNo));
            }
            if (!string.IsNullOrEmpty(batchNo))
            {
                query = query.Where(m => m.BatchNo.Contains(batchNo));
            }
            if (inventoryId != null && inventoryId > 0)
            {
                query = query.Where(m => m.InventoryId == inventoryId);
            }
            if (!string.IsNullOrEmpty(inventoryCode))
            {
                query = query.Where(m => m.InventoryCode.Contains(inventoryCode));
            }

            var list = query.ToList();
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    switch (item.SourceType)
                    {
                        case "WorkOrder":
                            {
                                var workOrder = _DbContext.WorkOrder.AsNoTracking().Include(m => m.MfgOrder).Where(x => x.WorkOrderId == item.SourceId).FirstOrDefault();
                                if (workOrder != null)
                                {
                                    item.SourceOrderNo = workOrder.WorkOrderNo;
                                    item.MfgOrderNo = workOrder.MfgOrder.MfgOrderNo;
                                    var workCenterAsgmt = _DbContext.WorkOrderCenterAsgmt
                                        .Include(m => m.WorkCenter)
                                        .Include(m => m.WorkCenter.Area)
                                        .Where(m => m.WorkOrderId == item.SourceId && m.RcdStatus == (int)RcdStatus.Active)
                                        .FirstOrDefault();
                                    if (workCenterAsgmt != null)
                                    {
                                        item.AreaId = workCenterAsgmt.WorkCenter.AreaId;
                                        item.AreaCode = workCenterAsgmt.WorkCenter.Area.AreaCode;
                                        item.AreaName = workCenterAsgmt.WorkCenter.Area.AreaName;
                                    }
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            if (areaId != null && areaId > 0)
            {
                list = list.Where(m => m.AreaId == areaId).ToList();
            }
            if (!string.IsNullOrEmpty(batchNo))
            {
                list = list.Where(m => m.BatchNo.Contains(batchNo)).ToList();
            }
            foreach (var item in list)
            {
                if (item.InspOrderStatus == (int)InspOrderStatus.Wait)
                {
                    var sips = _DbContext.Sip.AsNoTracking()
        .Where(s => s.InventoryId == item.InventoryId
                    && s.SipType == (int)SipType.IPQC
                    && s.InspType == (int)InspType.PatrolInspection
                    && s.SipStatus != (int)SipStatus.Obsolete)
        .Select(s => new { s.SipId, s.InventoryId, s.SipVersion, s.SipStatus })
        .ToList();
                    var latestSipId = 0;
                    if (sips != null && sips.Count > 0)
                    {
                        latestSipId = sips
                           .OrderByDescending(s => ParseSipVersionKey(s.SipVersion))
                           .ThenByDescending(s => s.SipId)
                           .Select(m => m.SipId)
                           .First();
                    }
                    if (latestSipId != 0)
                    {
                        var sip = _DbContext.Sip.Find(latestSipId);
                        if (sip != null)
                        {
                            item.SipId = sip.SipId;
                            item.SipName = sip.SipName;
                            item.SipVersion = sip.SipVersion;
                            item.SipStatus = sip.SipStatus;
                        }
                    }
                }
            }
            return list;
        }

        public List<FinalInspOrderDto> GetFinalInspOrderList(int? areaId, DateOnly? startDate, DateOnly? endDate, string inspOrderNo, string mfgOrderNo, int? orderStatus, int? inventoryId, string inventoryCode, string batchNo, int? inspResult)
        {
            if (orderStatus == null)
            {
                throw new BusinessException("单据状态不可为空");
            }
            if (startDate == null)
            {
                throw new BusinessException("开始日期不可为空");
            }
            if (endDate == null)
            {
                throw new BusinessException("结束日期不可为空");
            }
            var controlPlanStage = (int)SipType.FQC;
            var inspType = (int)InspType.FullInspection;
            var query = from a in _DbContext.InspOrder.AsNoTracking()
                        join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                        from b in inv.DefaultIfEmpty()
                        join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                        from c in sip.DefaultIfEmpty()
                        join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuTemp
                        from cu in cuTemp.DefaultIfEmpty()
                        join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                        from ru in ruTemp.DefaultIfEmpty()
                        join gu in _DbContext.User.AsNoTracking() on a.GeneratedBy equals gu.UserId into guTemp
                        from gu in guTemp.DefaultIfEmpty()
                        join ju in _DbContext.User.AsNoTracking() on a.JudgedBy equals ju.UserId into juTemp
                        from ju in juTemp.DefaultIfEmpty()
                        where a.ControlPlanStage == controlPlanStage && a.InspType == inspType && a.InspOrderDate >= startDate && a.InspOrderDate <= endDate && a.InspOrderStatus == orderStatus
                        select new FinalInspOrderDto
                        {
                            InspOrderId = a.InspOrderId,
                            InspOrderDate = a.InspOrderDate,
                            InspOrderNo = a.InspOrderNo,
                            InspOrderStatus = a.InspOrderStatus,
                            SourceType = a.SourceType,
                            SourceId = a.SourceId,
                            ControlPlanStage = a.ControlPlanStage,
                            InventoryId = a.InventoryId,
                            InventoryCode = b.InventoryCode,
                            InventoryName = b.InventoryName,
                            BatchNo = a.BatchNo,
                            SipId = a.SipId,
                            SipName = c == null ? "" : c.SipName,
                            SipVersion = c == null ? "" : c.SipVersion,
                            InspType = a.InspType,
                            Qty = a.Qty,
                            QualifiedQty = a.QualifiedQty,
                            Memo = a.Memo,
                            CreatedBy = a.CreatedBy,
                            CreatedAt = a.CreatedAt,
                            CreatedByName = cu != null ? cu.UserName : null,
                            ReviewedBy = a.ReviewedBy,
                            ReviewedAt = a.ReviewedAt,
                            ReviewedByName = ru != null ? ru.UserName : null,
                            GeneratedBy = a.GeneratedBy,
                            GeneratedAt = a.GeneratedAt,
                            GeneratedByName = gu != null ? gu.UserName : null,
                            JudgedBy = a.JudgedBy,
                            JudgedAt = a.JudgedAt,
                            JudgedByName = ju != null ? ju.UserName : null,
                            InspResult = a.InspResult,
                            MachineNo = a.MachineNo,
                            Technician = a.Technician,
                            InspOrderDetail = (from m in _DbContext.InspOrderDetail.Include(m => m.SipInspItem)
                                               where m.InspOrderId == a.InspOrderId
                                               select new Data.Dtos.InspOrderDetailDto()
                                               {
                                                   InspOrderId = m.InspOrderId,
                                                   InspOrderDetailId = m.InspOrderDetailId,
                                                   SipInspItemId = m.SipInspItemId,
                                                   InspItemValue = m.InspItemValue,
                                                   InspItemName = m.SipInspItem.InspItemName,
                                                   InspItemType = m.SipInspItem.InspItemType,
                                                   InventorySn = m.InventorySn,
                                                   InspSn = m.SipInspItem.InspItemSn,
                                                   ValueType = m.SipInspItem.ValueType,
                                                   InspResult = m.InspResult
                                               }).ToList(),
                            InspOrderImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                              where aa.SourceType == "InspOrder" && aa.SourceId == a.InspOrderId
                                              select new AttachmentDto
                                              {
                                                  AttachmentId = aa.AttachmentId,
                                                  ServerPath = aa.ServerPath,
                                                  SourceType = aa.SourceType,
                                                  SourceId = aa.SourceId,
                                                  FileName = aa.FileName,
                                                  FileType = aa.FileType,
                                                  ServerFileName = aa.ServerFileName,
                                                  UploadDateTime = aa.UploadDateTime,
                                                  Memo = aa.Memo
                                              }).ToList()
                        };
            if (inspResult != null)
            {
                query = query.Where(m => m.InspResult == inspResult);
            }
            if (!string.IsNullOrEmpty(inspOrderNo))
            {
                query = query.Where(m => m.InspOrderNo.Contains(inspOrderNo));
            }
            if (!string.IsNullOrEmpty(batchNo))
            {
                query = query.Where(m => m.BatchNo.Contains(batchNo));
            }
            if (inventoryId != null && inventoryId > 0)
            {
                query = query.Where(m => m.InventoryId == inventoryId);
            }
            if (!string.IsNullOrEmpty(inventoryCode))
            {
                query = query.Where(m => m.InventoryCode.Contains(inventoryCode));
            }

            var list = query.ToList();
            if (list.Count > 0)
            {
                foreach (var item in list)
                {
                    switch (item.SourceType)
                    {
                        case "ProdCpltOrder":
                            {
                                var prodCpltOrder = _DbContext.ProdCpltOrder.AsNoTracking().Include(m => m.Area).Include(m => m.MfgOrder).Where(x => x.ProdCpltOrderId == item.SourceId).FirstOrDefault();
                                if (prodCpltOrder != null)
                                {
                                    item.SourceOrderNo = prodCpltOrder.OrderNo;
                                    item.MfgOrderNo = prodCpltOrder.MfgOrder.MfgOrderNo;
                                    item.AreaId = prodCpltOrder.Area.AreaId;
                                    item.AreaCode = prodCpltOrder.Area.AreaCode;
                                    item.AreaName = prodCpltOrder.Area.AreaName;
                                }
                            }
                            break;
                        default:
                            break;
                    }
                }
            }
            if (areaId != null && areaId > 0)
            {
                list = list.Where(m => m.AreaId == areaId).ToList();
            }
            if (!string.IsNullOrEmpty(batchNo))
            {
                query = query.Where(m => m.BatchNo.Contains(batchNo));
            }
            return list;
        }

        /// <summary>
        /// 首件检、巡检、FQC 通用分页。筛选和分页在数据库完成，列表不加载明细与图片。
        /// </summary>
        public InspOrderPageResultDto GetInspOrderPage(InspOrderPageQueryDto query)
        {
            if (query == null)
                throw new BusinessException("查询条件不可为空");
            if (query.StartDate != null && query.EndDate != null && query.EndDate.Value < query.StartDate.Value)
                throw new BusinessException("结束日期不能早于开始日期");

            var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
            var pageSize = query.PageSize <= 0 ? 20 : query.PageSize;

            int controlPlanStage;
            bool fromWorkOrder;
            if (query.InspType == (int)InspType.FirstArticleInspection || query.InspType == (int)InspType.PatrolInspection)
            {
                controlPlanStage = (int)SipType.IPQC;
                fromWorkOrder = true;
            }
            else if (query.InspType == (int)InspType.FullInspection)
            {
                controlPlanStage = (int)SipType.FQC;
                fromWorkOrder = false;
            }
            else
            {
                throw new BusinessException("检验类型仅支持首件检、巡检、FQC");
            }

            var orderStatuses = ParseOrderStatuses(query.OrderStatus);
            var source = fromWorkOrder
                ? QueryWorkOrderInspOrderList(controlPlanStage, query.InspType, query.StartDate, query.EndDate, orderStatuses)
                : QueryFinalInspOrderList(controlPlanStage, query.InspType, query.StartDate, query.EndDate, orderStatuses);
            source = ApplyInspOrderListFilters(source, query);

            var total = source.Count();
            var pageCount = total == 0 ? 0 : (int)Math.Ceiling(total / (double)pageSize);
            var list = total == 0 || (pageIndex - 1L) * pageSize >= total
                ? new List<InspOrderListItemDto>()
                : source.OrderByDescending(m => m.InspOrderDate)
                    .ThenByDescending(m => m.InspOrderId)
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

            if (orderStatuses == null || orderStatuses.Contains((int)InspOrderStatus.Wait))
                FillLatestSipForWaitOrders(list, controlPlanStage, query.InspType);

            return new InspOrderPageResultDto
            {
                TotalCount = total,
                PageSize = pageSize,
                PageNumber = pageIndex,
                PageCount = pageCount,
                Collection = list,
                Summary = SummarizeInspOrders(fromWorkOrder, controlPlanStage, query.InspType, query)
            };
        }

        /// <summary>
        /// 按状态、结果分组计数。不套用当前页的状态和检验结果，避免页签数量被自己筛没。
        /// 只有区域、制令单号、物料编码这些条件才关联其他表。
        /// </summary>
        private InspOrderStatusSummaryDto SummarizeInspOrders(bool fromWorkOrder, int controlPlanStage, int inspType, InspOrderPageQueryDto query)
        {
            var sourceType = fromWorkOrder ? "WorkOrder" : "ProdCpltOrder";
            var orders = _DbContext.InspOrder.AsNoTracking().Where(a =>
                a.ControlPlanStage == controlPlanStage
                && a.InspType == inspType
                && a.SourceType == sourceType);
            orders = ApplyInspOrderDateStatus(orders, query.StartDate, query.EndDate, null);

            if (!string.IsNullOrEmpty(query.InspOrderNo))
                orders = orders.Where(a => a.InspOrderNo.Contains(query.InspOrderNo));
            if (!string.IsNullOrEmpty(query.BatchNo))
                orders = orders.Where(a => a.BatchNo.Contains(query.BatchNo));
            if (query.InventoryId != null && query.InventoryId > 0)
                orders = orders.Where(a => a.InventoryId == query.InventoryId);
            if (!string.IsNullOrEmpty(query.InventoryCode))
            {
                var inventoryCode = query.InventoryCode;
                orders = orders.Where(a => _DbContext.Inventory.Any(b => b.InventoryId == a.InventoryId && b.InventoryCode.Contains(inventoryCode)));
            }

            orders = fromWorkOrder
                ? FilterWorkOrderSummary(orders, query)
                : FilterFinalSummary(orders, query);

            var buckets = orders
                .GroupBy(a => new { a.InspOrderStatus, a.InspResult })
                .Select(g => new { g.Key.InspOrderStatus, g.Key.InspResult, Count = g.Count() })
                .ToList();

            int CountStatus(int status) => buckets.Where(x => x.InspOrderStatus == status).Sum(x => x.Count);
            int CountResult(int status, int result) => buckets.Where(x => x.InspOrderStatus == status && x.InspResult == result).Sum(x => x.Count);
            int CountUnqualified(int status) =>
                CountResult(status, (int)InspOrderResult.Unqualified)
                + CountResult(status, (int)InspOrderResult.Return)
                + CountResult(status, (int)InspOrderResult.Rework);

            var judged = (int)InspOrderStatus.Judge;
            var reviewed = (int)InspOrderStatus.Review;
            var qualified = (int)InspOrderResult.Qualified;
            return new InspOrderStatusSummaryDto
            {
                WaitCount = CountStatus((int)InspOrderStatus.Wait),
                InspectingCount = CountStatus((int)InspOrderStatus.Create),
                JudgedCount = CountStatus(judged),
                ReviewedCount = CountStatus(reviewed),
                JudgedQualifiedCount = CountResult(judged, qualified),
                JudgedUnqualifiedCount = CountUnqualified(judged),
                ReviewedQualifiedCount = CountResult(reviewed, qualified),
                ReviewedUnqualifiedCount = CountUnqualified(reviewed)
            };
        }

        private IQueryable<InspOrder> FilterWorkOrderSummary(IQueryable<InspOrder> orders, InspOrderPageQueryDto query)
        {
            var filterArea = query.AreaId != null && query.AreaId > 0;
            var filterMfg = !string.IsNullOrEmpty(query.MfgOrderNo);
            if (!filterArea && !filterMfg)
                return orders;

            if (filterMfg)
            {
                var mfgOrderNo = query.MfgOrderNo;
                orders =
                    from a in orders
                    join wo in _DbContext.WorkOrder.AsNoTracking() on a.SourceId equals wo.WorkOrderId
                    join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId
                    where mo.MfgOrderNo.Contains(mfgOrderNo)
                    select a;
            }
            if (filterArea)
            {
                var areaId = query.AreaId.Value;
                var active = (int)RcdStatus.Active;
                var asgmtKey =
                    from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                    where asgmt.RcdStatus == active
                    group asgmt by asgmt.WorkOrderId into g
                    select new { WorkOrderId = g.Key, AsgmtId = g.Min(x => x.Id) };
                orders =
                    from a in orders
                    join wo in _DbContext.WorkOrder.AsNoTracking() on a.SourceId equals wo.WorkOrderId
                    join ak in asgmtKey on wo.WorkOrderId equals ak.WorkOrderId
                    join assigned in _DbContext.WorkOrderCenterAsgmt.AsNoTracking() on ak.AsgmtId equals assigned.Id
                    join wc in _DbContext.WorkCenter.AsNoTracking() on assigned.WorkCenterId equals wc.WorkCenterId
                    where wc.AreaId == areaId
                    select a;
            }
            return orders;
        }

        private IQueryable<InspOrder> FilterFinalSummary(IQueryable<InspOrder> orders, InspOrderPageQueryDto query)
        {
            var filterArea = query.AreaId != null && query.AreaId > 0;
            var filterMfg = !string.IsNullOrEmpty(query.MfgOrderNo);
            if (!filterArea && !filterMfg)
                return orders;

            if (filterMfg)
            {
                var mfgOrderNo = query.MfgOrderNo;
                orders =
                    from a in orders
                    join pco in _DbContext.ProdCpltOrder.AsNoTracking() on a.SourceId equals pco.ProdCpltOrderId
                    join mo in _DbContext.MfgOrder.AsNoTracking() on pco.MfgOrderId equals mo.MfgOrderId
                    where mo.MfgOrderNo.Contains(mfgOrderNo)
                    select a;
            }
            if (filterArea)
            {
                var areaId = query.AreaId.Value;
                orders =
                    from a in orders
                    join pco in _DbContext.ProdCpltOrder.AsNoTracking() on a.SourceId equals pco.ProdCpltOrderId
                    where pco.AreaId == areaId
                    select a;
            }
            return orders;
        }

        private IQueryable<InspOrderListItemDto> QueryWorkOrderInspOrderList(int controlPlanStage, int inspType, DateOnly? startDate, DateOnly? endDate, List<int> orderStatuses)
        {
            var active = (int)RcdStatus.Active;
            var matchedOrders = _DbContext.InspOrder.AsNoTracking().Where(a =>
                a.ControlPlanStage == controlPlanStage
                && a.InspType == inspType
                && a.SourceType == "WorkOrder");
            matchedOrders = ApplyInspOrderDateStatus(matchedOrders, startDate, endDate, orderStatuses);
            // 每个工单只取一条有效派工，避免列表行被工作中心拆重
            var asgmtKey =
                from asgmt in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                where asgmt.RcdStatus == active
                group asgmt by asgmt.WorkOrderId into g
                select new { WorkOrderId = g.Key, AsgmtId = g.Min(x => x.Id) };

            return
                from a in matchedOrders
                join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                from b in inv.DefaultIfEmpty()
                join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                from c in sip.DefaultIfEmpty()
                join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuTemp
                from cu in cuTemp.DefaultIfEmpty()
                join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                from ru in ruTemp.DefaultIfEmpty()
                join gu in _DbContext.User.AsNoTracking() on a.GeneratedBy equals gu.UserId into guTemp
                from gu in guTemp.DefaultIfEmpty()
                join ju in _DbContext.User.AsNoTracking() on a.JudgedBy equals ju.UserId into juTemp
                from ju in juTemp.DefaultIfEmpty()
                join wo in _DbContext.WorkOrder.AsNoTracking() on a.SourceId equals wo.WorkOrderId into woTemp
                from wo in woTemp.DefaultIfEmpty()
                join mo in _DbContext.MfgOrder.AsNoTracking() on wo.MfgOrderId equals mo.MfgOrderId into moTemp
                from mo in moTemp.DefaultIfEmpty()
                join ak in asgmtKey on wo.WorkOrderId equals ak.WorkOrderId into akTemp
                from ak in akTemp.DefaultIfEmpty()
                join assigned in _DbContext.WorkOrderCenterAsgmt.AsNoTracking() on ak.AsgmtId equals assigned.Id into assignedTemp
                from assigned in assignedTemp.DefaultIfEmpty()
                join wc in _DbContext.WorkCenter.AsNoTracking() on assigned.WorkCenterId equals wc.WorkCenterId into wcTemp
                from wc in wcTemp.DefaultIfEmpty()
                join area in _DbContext.Area.AsNoTracking() on wc.AreaId equals area.AreaId into areaTemp
                from area in areaTemp.DefaultIfEmpty()
                select new InspOrderListItemDto
                {
                    InspOrderId = a.InspOrderId,
                    InspOrderDate = a.InspOrderDate,
                    InspOrderNo = a.InspOrderNo,
                    InspOrderStatus = a.InspOrderStatus,
                    SourceType = a.SourceType,
                    SourceId = a.SourceId,
                    SourceOrderNo = wo == null ? null : wo.WorkOrderNo,
                    ControlPlanStage = a.ControlPlanStage,
                    InventoryId = a.InventoryId,
                    InventoryCode = b == null ? null : b.InventoryCode,
                    InventoryName = b == null ? null : b.InventoryName,
                    BatchNo = a.BatchNo,
                    SipId = a.SipId,
                    SipName = c == null ? "" : c.SipName,
                    SipVersion = c == null ? "" : c.SipVersion,
                    SipStatus = c == null ? 0 : c.SipStatus,
                    InspType = a.InspType,
                    Qty = a.Qty,
                    QualifiedQty = a.QualifiedQty,
                    Memo = a.Memo,
                    CreatedBy = a.CreatedBy,
                    CreatedAt = a.CreatedAt,
                    CreatedByName = cu != null ? cu.UserName : null,
                    ReviewedBy = a.ReviewedBy,
                    ReviewedAt = a.ReviewedAt,
                    ReviewedByName = ru != null ? ru.UserName : null,
                    GeneratedBy = a.GeneratedBy,
                    GeneratedAt = a.GeneratedAt,
                    GeneratedByName = gu != null ? gu.UserName : null,
                    JudgedBy = a.JudgedBy,
                    JudgedAt = a.JudgedAt,
                    JudgedByName = ju != null ? ju.UserName : null,
                    InspResult = a.InspResult,
                    MachineNo = a.MachineNo,
                    Technician = a.Technician,
                    AreaId = area == null ? 0 : area.AreaId,
                    AreaCode = area == null ? null : area.AreaCode,
                    AreaName = area == null ? null : area.AreaName,
                    MfgOrderNo = mo == null ? null : mo.MfgOrderNo,
                    WorkOrderQty = wo == null ? 0 : wo.Qty
                };
        }

        private IQueryable<InspOrderListItemDto> QueryFinalInspOrderList(int controlPlanStage, int inspType, DateOnly? startDate, DateOnly? endDate, List<int> orderStatuses)
        {
            var matchedOrders = _DbContext.InspOrder.AsNoTracking().Where(a =>
                a.ControlPlanStage == controlPlanStage
                && a.InspType == inspType
                && a.SourceType == "ProdCpltOrder");
            matchedOrders = ApplyInspOrderDateStatus(matchedOrders, startDate, endDate, orderStatuses);

            return
                from a in matchedOrders
                join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                from b in inv.DefaultIfEmpty()
                join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                from c in sip.DefaultIfEmpty()
                join cu in _DbContext.User.AsNoTracking() on a.CreatedBy equals cu.UserId into cuTemp
                from cu in cuTemp.DefaultIfEmpty()
                join ru in _DbContext.User.AsNoTracking() on a.ReviewedBy equals ru.UserId into ruTemp
                from ru in ruTemp.DefaultIfEmpty()
                join gu in _DbContext.User.AsNoTracking() on a.GeneratedBy equals gu.UserId into guTemp
                from gu in guTemp.DefaultIfEmpty()
                join ju in _DbContext.User.AsNoTracking() on a.JudgedBy equals ju.UserId into juTemp
                from ju in juTemp.DefaultIfEmpty()
                join pco in _DbContext.ProdCpltOrder.AsNoTracking() on a.SourceId equals pco.ProdCpltOrderId into pcoTemp
                from pco in pcoTemp.DefaultIfEmpty()
                join mo in _DbContext.MfgOrder.AsNoTracking() on pco.MfgOrderId equals mo.MfgOrderId into moTemp
                from mo in moTemp.DefaultIfEmpty()
                join area in _DbContext.Area.AsNoTracking() on pco.AreaId equals area.AreaId into areaTemp
                from area in areaTemp.DefaultIfEmpty()
                select new InspOrderListItemDto
                {
                    InspOrderId = a.InspOrderId,
                    InspOrderDate = a.InspOrderDate,
                    InspOrderNo = a.InspOrderNo,
                    InspOrderStatus = a.InspOrderStatus,
                    SourceType = a.SourceType,
                    SourceId = a.SourceId,
                    SourceOrderNo = pco == null ? null : pco.OrderNo,
                    ControlPlanStage = a.ControlPlanStage,
                    InventoryId = a.InventoryId,
                    InventoryCode = b == null ? null : b.InventoryCode,
                    InventoryName = b == null ? null : b.InventoryName,
                    BatchNo = a.BatchNo,
                    SipId = a.SipId,
                    SipName = c == null ? "" : c.SipName,
                    SipVersion = c == null ? "" : c.SipVersion,
                    SipStatus = c == null ? 0 : c.SipStatus,
                    InspType = a.InspType,
                    Qty = a.Qty,
                    QualifiedQty = a.QualifiedQty,
                    Memo = a.Memo,
                    CreatedBy = a.CreatedBy,
                    CreatedAt = a.CreatedAt,
                    CreatedByName = cu != null ? cu.UserName : null,
                    ReviewedBy = a.ReviewedBy,
                    ReviewedAt = a.ReviewedAt,
                    ReviewedByName = ru != null ? ru.UserName : null,
                    GeneratedBy = a.GeneratedBy,
                    GeneratedAt = a.GeneratedAt,
                    GeneratedByName = gu != null ? gu.UserName : null,
                    JudgedBy = a.JudgedBy,
                    JudgedAt = a.JudgedAt,
                    JudgedByName = ju != null ? ju.UserName : null,
                    InspResult = a.InspResult,
                    MachineNo = a.MachineNo,
                    Technician = a.Technician,
                    AreaId = area == null ? 0 : area.AreaId,
                    AreaCode = area == null ? null : area.AreaCode,
                    AreaName = area == null ? null : area.AreaName,
                    MfgOrderNo = mo == null ? null : mo.MfgOrderNo,
                    WorkOrderQty = 0
                };
        }

        private static List<int> ParseOrderStatuses(string orderStatus)
        {
            if (string.IsNullOrWhiteSpace(orderStatus))
                return null;

            var parts = orderStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length == 0)
                return null;

            var result = new List<int>(parts.Length);
            foreach (var part in parts)
            {
                if (!int.TryParse(part, NumberStyles.Integer, CultureInfo.InvariantCulture, out var status))
                    throw new BusinessException("单据状态格式不正确，多个状态请用英文逗号分隔");
                if (!result.Contains(status))
                    result.Add(status);
            }
            return result;
        }

        private static IQueryable<InspOrder> ApplyInspOrderDateStatus(IQueryable<InspOrder> orders, DateOnly? startDate, DateOnly? endDate, List<int> orderStatuses)
        {
            if (startDate != null)
            {
                var start = startDate.Value;
                orders = orders.Where(a => a.InspOrderDate >= start);
            }
            if (endDate != null)
            {
                var end = endDate.Value;
                orders = orders.Where(a => a.InspOrderDate <= end);
            }
            if (orderStatuses != null && orderStatuses.Count > 0)
                orders = orders.Where(a => orderStatuses.Contains(a.InspOrderStatus));
            return orders;
        }

        private static IQueryable<InspOrderListItemDto> ApplyInspOrderListFilters(IQueryable<InspOrderListItemDto> query, InspOrderPageQueryDto condition)
        {
            if (condition.InspResult != null)
                query = query.Where(m => m.InspResult == condition.InspResult);
            if (!string.IsNullOrEmpty(condition.InspOrderNo))
                query = query.Where(m => m.InspOrderNo.Contains(condition.InspOrderNo));
            if (!string.IsNullOrEmpty(condition.BatchNo))
                query = query.Where(m => m.BatchNo.Contains(condition.BatchNo));
            if (condition.InventoryId != null && condition.InventoryId > 0)
                query = query.Where(m => m.InventoryId == condition.InventoryId);
            if (!string.IsNullOrEmpty(condition.InventoryCode))
                query = query.Where(m => m.InventoryCode.Contains(condition.InventoryCode));
            if (condition.AreaId != null && condition.AreaId > 0)
                query = query.Where(m => m.AreaId == condition.AreaId);
            if (!string.IsNullOrEmpty(condition.MfgOrderNo))
                query = query.Where(m => m.MfgOrderNo.Contains(condition.MfgOrderNo));
            return query;
        }

        private void FillLatestSipForWaitOrders(List<InspOrderListItemDto> list, int sipType, int inspType)
        {
            if (list.Count == 0)
                return;

            var inventoryIds = list.Where(x => x.InspOrderStatus == (int)InspOrderStatus.Wait).Select(x => x.InventoryId).Distinct().ToList();
            if (inventoryIds.Count == 0)
                return;
            var sips = _DbContext.Sip.AsNoTracking()
                .Where(s => inventoryIds.Contains(s.InventoryId)
                    && s.SipType == sipType
                    && s.InspType == inspType
                    && s.SipStatus != (int)SipStatus.Obsolete)
                .Select(s => new { s.SipId, s.InventoryId, s.SipName, s.SipVersion, s.SipStatus })
                .ToList();
            var latestByInventory = sips
                .GroupBy(s => s.InventoryId)
                .ToDictionary(
                    g => g.Key,
                    g => g.OrderByDescending(s => ParseSipVersionKey(s.SipVersion)).ThenByDescending(s => s.SipId).First());

            foreach (var item in list)
            {
                if (item.InspOrderStatus != (int)InspOrderStatus.Wait)
                    continue;
                if (!latestByInventory.TryGetValue(item.InventoryId, out var sip))
                    continue;
                item.SipId = sip.SipId;
                item.SipName = sip.SipName ?? "";
                item.SipVersion = sip.SipVersion ?? "";
                item.SipStatus = sip.SipStatus;
            }
        }

        public void ReviewInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Judge)
                        throw new BusinessException("只有已判定的质检单才能审核");

                    if (order.SipId != null)
                    {
                        EnsureInspOrderDetailsComplete(id, Convert.ToInt32(order.SipId));
                    }
                    order.InspOrderStatus = (int)InspOrderStatus.Review;
                    order.ReviewedAt = DateTime.Now;
                    order.ReviewedBy = userId;
                    _DbContext.SaveChanges();

                    if (order.SourceType == "ProdCpltOrder" && order.InspResult == (int)InspOrderResult.Qualified)
                    {
                        var prodCpltOrder = _DbContext.ProdCpltOrder.Find(order.SourceId);
                        if (prodCpltOrder.IsDelete)
                        {
                            prodCpltOrder.IsDelete = false;
                            _DbContext.SaveChanges();
                        }
                    }
                    else
                    {
                        var prodCpltOrder = _DbContext.ProdCpltOrder.Find(order.SourceId);
                        if (prodCpltOrder != null)
                        {
                            prodCpltOrder.IsDelete = true;
                            _DbContext.SaveChanges();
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

        public void UnReviewInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Review)
                        throw new BusinessException("只有审核状态的质检单才允许撤审");
                    if (order.SourceType == "ProdCpltOrder" && order.SourceId > 0)
                    {
                        var cpltOrder = _DbContext.ProdCpltOrder.Find(order.SourceId);
                        if (cpltOrder != null)
                        {
                            if (cpltOrder.OrderStatus != (int)ProdCpltOrderStatus.Create)
                            {
                                throw new BusinessException("完工单已入库，无法撤审");
                            }
                        }
                    }
                    order.InspOrderStatus = (int)InspOrderStatus.Judge;
                    order.ReviewedAt = null;
                    order.ReviewedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void JudgeInspOrder(int id, int userId, int result)
        {
            try
            {
                if (result == 0)
                {
                    throw new BusinessException("请给予判定结果");
                }
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Create)
                        throw new BusinessException("只有检验中的质检单才能判定");
                    if (order.SipId == null)
                    {
                        throw new BusinessException("质检单未指定SIP");
                    }
                    if (!(order.InspType == (int)InspType.FirstArticleInspection || order.InspType == (int)InspType.PatrolInspection))
                    {
                        var UnQualifiedQty = order.Qty - order.QualifiedQty;
                        if (UnQualifiedQty > 0)
                        {
                            if (!_DbContext.InspOrderDefectDetail.Any(m => m.InspOrderId == id))
                            {
                                throw new BusinessException("本次质检包含不良品，请填写不良原因");
                            }
                            else
                            {
                                var defectQty = _DbContext.InspOrderDefectDetail.Where(m => m.InspOrderId == id).Sum(m => m.Quantity);
                                if (defectQty < UnQualifiedQty)
                                {
                                    throw new BusinessException("不良数量总和不能小于不合格数量");
                                }
                            }
                        }
                    }
                    EnsureInspOrderDetailsComplete(id, Convert.ToInt32(order.SipId));
                    order.InspOrderStatus = (int)InspOrderStatus.Judge;
                    order.InspResult = result;
                    order.JudgedAt = DateTime.Now;
                    order.JudgedBy = userId;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void JudgeUnQualified(int id, int userId, string memo)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Wait)
                        throw new BusinessException("只有待检状态中的质检单才能直接判定");

                    order.InspOrderStatus = (int)InspOrderStatus.Judge;
                    order.InspResult = InspOrderResult.Unqualified.ToInt32();
                    order.CreatedAt = DateTime.Now;
                    order.CreatedBy = userId;
                    order.JudgedAt = DateTime.Now;
                    order.JudgedBy = userId;
                    order.Memo = memo ?? "";
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnJudgeInspOrder(int id, int userId)
        {
            try
            {
                EnsureOpUserExists(userId);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Judge)
                        throw new BusinessException("只有判定状态的质检单才允许取消判定");

                    order.InspOrderStatus = (int)InspOrderStatus.Create;
                    //order.InspResult = 0;
                    order.JudgedAt = null;
                    order.JudgedBy = null;
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public string GetErpAvailableQty(string mfgOrderNo)
        {
            try
            {
                var empNo = _ErpOptions.User;
                if (string.IsNullOrWhiteSpace(empNo))
                    throw new BusinessException("未配置鼎捷 ERP 账号（DigiwinTiptopUser），无法推送审核");

                if (string.IsNullOrWhiteSpace(mfgOrderNo))
                    throw new BusinessException("完工单未关联有效制造订单号，无法推送 ERP");

                var inspAt = DateTime.Now;
                var fqcResult = CallDigiwin(() => _Erp.CreateFqcDataAsync(new CreateFqcDataRequest
                {
                    FQCNO = "HWBA",
                    MfgOrderNo = mfgOrderNo,
                    InspectType = "N",
                    NG_Flag = "N",
                    InspectDate = inspAt.ToString("yyyy/MM/dd"),
                    InspectTime = inspAt.ToString("HH:mm"),
                    InspectSampleQTY = FormatErpQty(1),
                    OKQTY = FormatErpQty(1),
                    InspectResult = "1",
                    InspectEmpNO = empNo,
                    OtherReason = "",
                    InspectHour = "0",
                    ConfirmEmpNO = "",
                    CheckStatus = "2"
                }));
                if (!fqcResult.Success || string.IsNullOrWhiteSpace(fqcResult.ReturnValue))
                    throw new BusinessException($"推送 ERP-FQC 失败：[{fqcResult.Code}] {fqcResult.Description}");

                decimal erpAvailableQty = 0m;
                if (decimal.TryParse(fqcResult.ReturnValue, out erpAvailableQty))
                {
                    var reviewStatus = (int)ProdCpltOrderStatus.Review;
                    //查询这个订单还有多少在途的FQC数量
                    var waitQty = (from a in _DbContext.MfgOrder
                                   join b in _DbContext.ProdCpltOrder on a.MfgOrderId equals b.MfgOrderId
                                   join c in _DbContext.InspOrder on b.ProdCpltOrderId equals c.SourceId
                                   where c.SourceType == "ProdCpltOrder" && b.OrderStatus != reviewStatus && a.MfgOrderNo == mfgOrderNo
                                   select c.QualifiedQty).Sum();
                    return (erpAvailableQty - waitQty).ToString();
                }
                else
                {
                    return fqcResult.ReturnValue;
                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public string GetErpAvailableQtyWithInTransit(string mfgOrderNo)
        {
            try
            {
                var empNo = _ErpOptions.User;
                if (string.IsNullOrWhiteSpace(empNo))
                    throw new BusinessException("未配置鼎捷 ERP 账号（DigiwinTiptopUser），无法推送审核");

                if (string.IsNullOrWhiteSpace(mfgOrderNo))
                    throw new BusinessException("完工单未关联有效制造订单号，无法推送 ERP");

                var inspAt = DateTime.Now;
                var fqcResult = CallDigiwin(() => _Erp.CreateFqcDataAsync(new CreateFqcDataRequest
                {
                    FQCNO = "HWBA",
                    MfgOrderNo = mfgOrderNo,
                    InspectType = "N",
                    NG_Flag = "N",
                    InspectDate = inspAt.ToString("yyyy/MM/dd"),
                    InspectTime = inspAt.ToString("HH:mm"),
                    InspectSampleQTY = FormatErpQty(1),
                    OKQTY = FormatErpQty(1),
                    InspectResult = "1",
                    InspectEmpNO = empNo,
                    OtherReason = "",
                    InspectHour = "0",
                    ConfirmEmpNO = "",
                    CheckStatus = "2"
                }));
                if (!fqcResult.Success || string.IsNullOrWhiteSpace(fqcResult.ReturnValue))
                    throw new BusinessException($"推送 ERP-FQC 失败：[{fqcResult.Code}] {fqcResult.Description}");

                decimal erpAvailableQty = 0m;
                if (decimal.TryParse(fqcResult.ReturnValue, out erpAvailableQty))
                {
                    var reviewStatus = (int)ProdCpltOrderStatus.Review;
                    //查询这个订单还有多少在途的FQC数量
                    var waitQty = (from a in _DbContext.MfgOrder
                                   join b in _DbContext.ProdCpltOrder on a.MfgOrderId equals b.MfgOrderId
                                   join c in _DbContext.InspOrder on b.ProdCpltOrderId equals c.SourceId
                                   where c.SourceType == "ProdCpltOrder" && b.OrderStatus != reviewStatus && a.MfgOrderNo == mfgOrderNo
                                   select c.QualifiedQty).Sum();
                    //return (erpAvailableQty - waitQty).ToString();
                    return "ERP可用量：" + erpAvailableQty + ", MES在途量：" + waitQty;
                }
                else
                {
                    return "ERP可用量：" + fqcResult.ReturnValue;
                }
            }
            catch (Exception ex)
            {
                return "";
            }
        }
        private static string FormatErpQty(decimal qty) => qty.ToString("0.####", CultureInfo.InvariantCulture);
        private static DigiwinCallResult<string> CallDigiwin(Func<Task<DigiwinCallResult<string>>> call)
        {
            try
            {
                return call().GetAwaiter().GetResult();
            }
            catch (DigiwinGatewayException ex)
            {
                throw new BusinessException(ex.Message, ex);
            }
        }

        public QueryResult<InspOrderDefectDetailDto> GetInspOrderDefectDetails(QueryCondition queryCondition)
        {
            var InspOrderStatusReview = (int)InspOrderStatus.Review;
            var query_IPQC = from a in _DbContext.InspOrderDefectDetail
                             .Include(m => m.Defect)
                             .Include(m => m.InspOrder)
                             .Include(m => m.InspOrder.Sip)
                             .Include(m => m.InspOrder.Sip.Inventory)
                             .Include(m => m.InspOrder.CreatedByNavigation)
                             join b in _DbContext.WorkOrder
                             .Include(m => m.MfgOrder)
                             .Include(m => m.MfgOrder.Area)
                             on a.InspOrder.SourceId equals b.WorkOrderId
                             where a.InspOrder.InspOrderStatus == InspOrderStatusReview && a.InspOrder.SourceType == "WorkOrder"
                             select new InspOrderDefectDetailDto()
                             {
                                 ControlPlanStage = a.InspOrder.ControlPlanStage,
                                 InspType = a.InspOrder.InspType,
                                 CreateAt = a.InspOrder.CreatedAt,
                                 CreateByName = a.InspOrder.CreatedByNavigation == null ? "" : a.InspOrder.CreatedByNavigation.UserName,
                                 DefectId = a.DefectId,
                                 DefectCode = a.Defect.DefectCode,
                                 DefectName = a.Defect.DefectName,
                                 InspOrderDate = a.InspOrder.InspOrderDate,
                                 InspOrderId = a.InspOrderId,
                                 InspOrderDefectDetailId = a.InspOrderDefectDetailId,
                                 InventoryId = a.InspOrder.Sip.InventoryId,
                                 InventoryCode = a.InspOrder.Sip.Inventory.InventoryCode,
                                 InventoryName = a.InspOrder.Sip.Inventory.InventoryName,
                                 Quantity = a.Quantity,
                                 AreaId = b.MfgOrder.Area.AreaId,
                                 AreaCode = b.MfgOrder.Area.AreaCode,
                                 AreaName = b.MfgOrder.Area.AreaName
                             };
            var query_FQC = from a in _DbContext.InspOrderDefectDetail
                 .Include(m => m.Defect)
                 .Include(m => m.InspOrder)
                 .Include(m => m.InspOrder.Sip)
                 .Include(m => m.InspOrder.Sip.Inventory)
                 .Include(m => m.InspOrder.CreatedByNavigation)
                            join b in _DbContext.ProdCpltOrder
                            .Include(m => m.MfgOrder)
                            .Include(m => m.MfgOrder.Area)
                            on a.InspOrder.SourceId equals b.ProdCpltOrderId
                            where a.InspOrder.InspOrderStatus == InspOrderStatusReview && a.InspOrder.SourceType == "ProdCpltOrder"
                            select new InspOrderDefectDetailDto()
                            {
                                ControlPlanStage = a.InspOrder.ControlPlanStage,
                                InspType = a.InspOrder.InspType,
                                CreateAt = a.InspOrder.CreatedAt,
                                CreateByName = a.InspOrder.CreatedByNavigation == null ? "" : a.InspOrder.CreatedByNavigation.UserName,
                                DefectId = a.DefectId,
                                DefectCode = a.Defect.DefectCode,
                                DefectName = a.Defect.DefectName,
                                InspOrderDate = a.InspOrder.InspOrderDate,
                                InspOrderId = a.InspOrderId,
                                InspOrderDefectDetailId = a.InspOrderDefectDetailId,
                                InventoryId = a.InspOrder.Sip.InventoryId,
                                InventoryCode = a.InspOrder.Sip.Inventory.InventoryCode,
                                InventoryName = a.InspOrder.Sip.Inventory.InventoryName,
                                Quantity = a.Quantity,
                                AreaId = b.MfgOrder.Area.AreaId,
                                AreaCode = b.MfgOrder.Area.AreaCode,
                                AreaName = b.MfgOrder.Area.AreaName
                            };
            var query = query_IPQC.Union(query_FQC);
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void SaveInspOrderDefect(int inspOrderId, decimal UnQualifiedQty, List<InspOrderDefectDetailDto> defectDetails)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var inspOrder = _DbContext.InspOrder.Find(inspOrderId);
                    inspOrder.Qty = inspOrder.QualifiedQty + UnQualifiedQty;
                    _DbContext.SaveChanges();
                    _DbContext.InspOrderDefectDetail.RemoveRange(_DbContext.InspOrderDefectDetail.Where(m => m.InspOrderId == inspOrder.InspOrderId));
                    _DbContext.SaveChanges();
                    foreach (var defectDetail in defectDetails)
                    {
                        _DbContext.InspOrderDefectDetail.Add(new InspOrderDefectDetail()
                        {
                            InspOrderDefectDetailId = 0,
                            InspOrderId = inspOrder.InspOrderId,
                            DefectId = defectDetail.DefectId,
                            Quantity = defectDetail.Quantity
                        });
                        _DbContext.SaveChanges();
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void SetNonInspOrder(int workOrderId, int userId, string memo)
        {
            try
            {
                if (!_DbContext.WorkOrderNonFai.Any(m => m.WorkOrderId == workOrderId))
                {
                    _DbContext.WorkOrderNonFai.Add(new WorkOrderNonFai()
                    {
                        WorkOrderId = workOrderId,
                        CreateBy = userId,
                        CreateAt = DateTime.Now,
                        Memo = memo ?? ""
                    });
                    _DbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CancelNonInspOrder(int workOrderId)
        {
            try
            {
                _DbContext.WorkOrderNonFai.RemoveRange(_DbContext.WorkOrderNonFai.Where(m => m.WorkOrderId == workOrderId));
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<SpcSipInspItemOptionDto> GetSpcSipInspItems(int inventoryId, int inspType)
        {
            if (inventoryId <= 0)
                throw new BusinessException("产品不可为空");
            if (inspType != (int)InspType.FirstArticleInspection && inspType != (int)InspType.PatrolInspection)
                throw new BusinessException("检验类型仅支持首件检或巡检");

            var releaseStatus = (int)SipStatus.Release;
            var sipTypeIpqc = (int)SipType.IPQC;
            var sips = _DbContext.Sip.AsNoTracking()
                .Where(s => s.InventoryId == inventoryId
                            && s.SipType == sipTypeIpqc
                            && s.InspType == inspType
                            && s.SipStatus == releaseStatus)
                .Select(s => new { s.SipId, s.SipVersion })
                .ToList();
            if (sips.Count == 0)
                return new List<SpcSipInspItemOptionDto>();

            var latestSipId = sips
                .OrderByDescending(s => ParseSipVersionKey(s.SipVersion))
                .ThenByDescending(s => s.SipId)
                .Select(s => s.SipId)
                .First();
            var latestVersion = sips.First(s => s.SipId == latestSipId).SipVersion;
            var numeric = (int)InspValueType.Numeric;

            return _DbContext.SipInspItem.AsNoTracking()
                .Where(i => i.SipId == latestSipId && i.ValueType == numeric)
                .OrderBy(i => i.InspItemSn)
                .Select(i => new SpcSipInspItemOptionDto
                {
                    SipInspItemId = i.SipInspItemId,
                    SipId = i.SipId,
                    SipVersion = latestVersion,
                    InspItemName = i.InspItemName,
                    LslValue = i.LslValue,
                    UslValue = i.UslValue,
                    UnitSymbol = i.UnitSymbol,
                    ValuePrecision = i.ValuePrecision
                })
                .ToList();
        }

        public SpcAnalysisReportDto GetSpcAnalysisReport(DateOnly startDate, DateOnly endDate, int? areaId, int inventoryId, int inspType, int sipInspItemId)
        {
            if (inventoryId <= 0)
                throw new BusinessException("产品不可为空");
            if (sipInspItemId <= 0)
                throw new BusinessException("检验项目不可为空");
            if (inspType != (int)InspType.FirstArticleInspection && inspType != (int)InspType.PatrolInspection)
                throw new BusinessException("检验类型仅支持首件检或巡检");
            if (endDate < startDate)
                throw new BusinessException("结束日期不可早于开始日期");

            var item = _DbContext.SipInspItem.AsNoTracking()
                .Where(i => i.SipInspItemId == sipInspItemId)
                .Select(i => new
                {
                    i.SipInspItemId,
                    i.SipId,
                    i.InspItemName,
                    i.LslValue,
                    i.UslValue,
                    i.UnitSymbol,
                    i.ValueType
                })
                .FirstOrDefault();
            if (item == null)
                throw new BusinessException("检验项目不存在");
            if (item.ValueType != (int)InspValueType.Numeric)
                throw new BusinessException("仅支持数值型检验项目");

            var sip = _DbContext.Sip.AsNoTracking()
                .Where(s => s.SipId == item.SipId)
                .Select(s => new { s.SipId, s.SipVersion, s.InventoryId, s.InspType })
                .FirstOrDefault();
            if (sip == null)
                throw new BusinessException("SIP 不存在");

            decimal? lsl = TryParseDecimal(item.LslValue);
            decimal? usl = TryParseDecimal(item.UslValue);
            var itemName = item.InspItemName ?? "";

            // 跨 SIP 版本：同产品+IPQC+类型下同名项目的 Id 均纳入取样
            var sipTypeIpqc = (int)SipType.IPQC;
            var matchingItemIds = (from i in _DbContext.SipInspItem.AsNoTracking()
                                   join s in _DbContext.Sip.AsNoTracking() on i.SipId equals s.SipId
                                   where s.InventoryId == inventoryId
                                         && s.SipType == sipTypeIpqc
                                         && s.InspType == inspType
                                         && i.InspItemName == itemName
                                         && i.ValueType == (int)InspValueType.Numeric
                                   select i.SipInspItemId).Distinct().ToList();
            if (!matchingItemIds.Contains(sipInspItemId))
                matchingItemIds.Add(sipInspItemId);

            var controlPlanStage = (int)SipType.IPQC;
            var allowedStatuses = new[] { (int)InspOrderStatus.Judge, (int)InspOrderStatus.Review };
            var activeAsgmt = (int)RcdStatus.Active;

            var orderRows = (from o in _DbContext.InspOrder.AsNoTracking()
                             where o.ControlPlanStage == controlPlanStage
                                   && o.InspType == inspType
                                   && o.InventoryId == inventoryId
                                   && o.InspOrderDate >= startDate
                                   && o.InspOrderDate <= endDate
                                   && allowedStatuses.Contains(o.InspOrderStatus)
                             select new
                             {
                                 o.InspOrderId,
                                 o.InspOrderDate,
                                 o.SourceType,
                                 o.SourceId,
                                 o.JudgedAt,
                                 o.ReviewedAt,
                                 o.CreatedAt
                             }).ToList();

            if (areaId != null && areaId > 0)
            {
                var workOrderIds = orderRows
                    .Where(o => o.SourceType == "WorkOrder")
                    .Select(o => o.SourceId)
                    .Distinct()
                    .ToList();
                var areaMap = _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                    .Include(m => m.WorkCenter)
                    .Where(m => workOrderIds.Contains(m.WorkOrderId) && m.RcdStatus == activeAsgmt)
                    .Select(m => new { m.WorkOrderId, m.WorkCenter.AreaId })
                    .ToList()
                    .GroupBy(m => m.WorkOrderId)
                    .ToDictionary(g => g.Key, g => g.First().AreaId);

                orderRows = orderRows.Where(o =>
                    o.SourceType == "WorkOrder"
                    && areaMap.TryGetValue(o.SourceId, out var aid)
                    && aid == areaId.Value).ToList();
            }

            var orderIds = orderRows.Select(o => o.InspOrderId).ToList();
            var details = _DbContext.InspOrderDetail.AsNoTracking()
                .Where(d => orderIds.Contains(d.InspOrderId) && matchingItemIds.Contains(d.SipInspItemId))
                .Select(d => new { d.InspOrderId, d.InspItemValue })
                .ToList();

            var orderLookup = orderRows.ToDictionary(o => o.InspOrderId);
            var samplePoints = new List<Scutum.Core.Spc.SpcSamplePoint>();
            foreach (var grp in details.GroupBy(d => d.InspOrderId))
            {
                var nums = new List<decimal>();
                foreach (var d in grp)
                {
                    if (TryParseDecimal(d.InspItemValue) is decimal v)
                        nums.Add(v);
                }
                if (nums.Count == 0)
                    continue;
                var ord = orderLookup[grp.Key];
                var time = ord.JudgedAt ?? ord.ReviewedAt ?? ord.CreatedAt;
                samplePoints.Add(new Scutum.Core.Spc.SpcSamplePoint
                {
                    InspOrderId = grp.Key,
                    Value = nums.Average(),
                    Time = time
                });
            }

            samplePoints = samplePoints
                .OrderBy(p => p.Time ?? DateTime.MinValue)
                .ThenBy(p => p.InspOrderId)
                .ToList();

            var analyzed = Scutum.Core.Spc.SpcCalculator.Analyze(samplePoints, lsl, usl);
            return MapSpcReport(analyzed, item.SipInspItemId, item.InspItemName, item.UnitSymbol, sip.SipId, sip.SipVersion);
        }

        private static SpcAnalysisReportDto MapSpcReport(
            Scutum.Core.Spc.SpcAnalysisResult analyzed,
            int sipInspItemId,
            string inspItemName,
            string unitSymbol,
            int sipId,
            string sipVersion)
        {
            return new SpcAnalysisReportDto
            {
                Summary = new SpcSummaryDto
                {
                    TotalCount = analyzed.TotalCount,
                    QualifiedCount = analyzed.QualifiedCount,
                    UnqualifiedCount = analyzed.UnqualifiedCount,
                    DefectRate = analyzed.DefectRate,
                    Lsl = analyzed.Lsl,
                    Usl = analyzed.Usl,
                    SpecificationRange = analyzed.SpecificationRangeText
                },
                XBarChart = new SpcControlChartDto
                {
                    Ucl = analyzed.XBarChart?.Ucl,
                    Cl = analyzed.XBarChart?.Cl,
                    Lcl = analyzed.XBarChart?.Lcl,
                    Points = (analyzed.XBarChart?.Points ?? new List<Scutum.Core.Spc.SpcChartPoint>())
                        .Select(p => new SpcChartPointDto
                        {
                            Index = p.Index,
                            InspOrderId = p.InspOrderId,
                            Value = p.Value,
                            Time = p.Time
                        }).ToList()
                },
                RChart = new SpcControlChartDto
                {
                    Ucl = analyzed.RChart?.Ucl,
                    Cl = analyzed.RChart?.Cl,
                    Lcl = analyzed.RChart?.Lcl,
                    Points = (analyzed.RChart?.Points ?? new List<Scutum.Core.Spc.SpcChartPoint>())
                        .Select(p => new SpcChartPointDto
                        {
                            Index = p.Index,
                            InspOrderId = p.InspOrderId,
                            Value = p.Value,
                            Time = p.Time
                        }).ToList()
                },
                Histogram = new SpcHistogramDto
                {
                    Lsl = analyzed.Histogram?.Lsl,
                    Usl = analyzed.Histogram?.Usl,
                    Bins = (analyzed.Histogram?.Bins ?? new List<Scutum.Core.Spc.SpcHistogramBin>())
                        .Select(b => new SpcHistogramBinDto
                        {
                            From = b.From,
                            To = b.To,
                            Center = b.Center,
                            Count = b.Count
                        }).ToList(),
                    NormalCurve = (analyzed.Histogram?.NormalCurve ?? new List<Scutum.Core.Spc.SpcCurvePoint>())
                        .Select(c => new SpcCurvePointDto { X = c.X, Y = c.Y }).ToList()
                },
                Capability = new SpcCapabilityDto
                {
                    Cp = analyzed.Capability?.Cp,
                    Cpk = analyzed.Capability?.Cpk,
                    Pp = analyzed.Capability?.Pp,
                    Ppk = analyzed.Capability?.Ppk
                },
                Meta = new SpcReportMetaDto
                {
                    SipId = sipId,
                    SipVersion = sipVersion,
                    SipInspItemId = sipInspItemId,
                    InspItemName = inspItemName,
                    UnitSymbol = unitSymbol
                }
            };
        }

        private static decimal? TryParseDecimal(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;
            if (decimal.TryParse(raw.Trim(), System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var v))
                return v;
            if (decimal.TryParse(raw.Trim(), out v))
                return v;
            return null;
        }
        #endregion
    }
}
