using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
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

        public QualityMgmtService(ScutumContext context, ISystemMgmtService systemMgmtService)
        {
            _DbContext = context;
            _SystemMgmtService = systemMgmtService;
        }

        #region 枚举

        public List<EnumEntry<InspItemType, int>> GetInspItemTypeList() =>
            EnumHelper.ConvertEnumToEntryList<InspItemType, int>();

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

        public List<EnumEntry<InspOrderStatus, int>> GetInspOrderStatusList() =>
            EnumHelper.ConvertEnumToEntryList<InspOrderStatus, int>();

        #endregion

        #region 缺陷 Defect

        public void CreateDefect(DefectDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("缺陷数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.DefectCode)) throw new BusinessException("缺陷编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.DefectName)) throw new BusinessException("缺陷名称不能为空");
                if (_DbContext.Defect.Any(x => x.DefectCode == entity.DefectCode))
                    throw new BusinessException("缺陷编码不能重复");

                var model = new Defect
                {
                    DefectCode = entity.DefectCode,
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

        public void UpdateDefect(DefectDto entity)
        {
            try
            {
                if (entity == null || entity.DefectId <= 0) throw new BusinessException("数据无效");
                var model = _DbContext.Defect.Find(entity.DefectId);
                if (model == null) throw new BusinessException("缺陷不存在");
                if (string.IsNullOrWhiteSpace(entity.DefectCode)) throw new BusinessException("缺陷编码不能为空");
                if (string.IsNullOrWhiteSpace(entity.DefectName)) throw new BusinessException("缺陷名称不能为空");
                if (_DbContext.Defect.Any(x => x.DefectCode == entity.DefectCode && x.DefectId != entity.DefectId))
                    throw new BusinessException("缺陷编码不能重复");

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
            return new DefectDto
            {
                DefectId = model.DefectId,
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
                    DefectCode = x.DefectCode,
                    DefectName = x.DefectName,
                    Memo = x.Memo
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

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new SamplingPlan
                    {
                        SamplingPlanNo = entity.SamplingPlanNo,
                        SamplingPlanStatus = entity.SamplingPlanStatus > 0
                            ? entity.SamplingPlanStatus
                            : (int)BomStatus.Design,
                        Memo = entity.Memo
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
                                InspLevel = item.InspLevel,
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
                if (string.IsNullOrWhiteSpace(entity.SamplingPlanNo)) throw new BusinessException("抽样方案编号不能为空");
                if (_DbContext.SamplingPlan.Any(x => x.SamplingPlanNo == entity.SamplingPlanNo && x.SamplingPlanId != entity.SamplingPlanId))
                    throw new BusinessException("抽样方案编号不能重复");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    model.SamplingPlanNo = entity.SamplingPlanNo;
                    model.SamplingPlanStatus = entity.SamplingPlanStatus;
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
                                    InspLevel = item.InspLevel,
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
                                detail.InspLevel = item.InspLevel;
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
                var model = _DbContext.SamplingPlan.Find(id);
                if (model == null) throw new BusinessException("抽样方案不存在");
                _DbContext.SamplingPlanDetail.RemoveRange(_DbContext.SamplingPlanDetail.Where(x => x.SamplingPlanId == id));
                _DbContext.SamplingPlan.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public SamplingPlanDto GetSamplingPlanById(int id)
        {
            var model = _DbContext.SamplingPlan.AsNoTracking()
                .Include(x => x.SamplingPlanDetail)
                .FirstOrDefault(x => x.SamplingPlanId == id);
            if (model == null) return null;

            return new SamplingPlanDto
            {
                SamplingPlanId = model.SamplingPlanId,
                SamplingPlanNo = model.SamplingPlanNo,
                SamplingPlanStatus = model.SamplingPlanStatus,
                Memo = model.Memo,
                SamplingPlanDetail = model.SamplingPlanDetail.Select(x => new SamplingPlanDetailDto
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
                }).ToList()
            };
        }

        public QueryResult<SamplingPlanDto> GetSamplingPlanList(QueryCondition queryCondition)
        {
            var query = _DbContext.SamplingPlan.AsNoTracking()
                .Select(x => new SamplingPlanDto
                {
                    SamplingPlanId = x.SamplingPlanId,
                    SamplingPlanNo = x.SamplingPlanNo,
                    SamplingPlanStatus = x.SamplingPlanStatus,
                    Memo = x.Memo
                });
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        #endregion

        #region 检测项目 InspItem

        public void CreateInspItem(InspItemDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (entity == null)
                        throw new BusinessException("检测项目数据不能为空");

                    var model = new InspItem()
                    {
                        InspItemId = 0,
                        InspItemType = entity.InspItemType,
                        ValueType = entity.ValueType,
                        ValuePrecision = entity.ValuePrecision,
                        ValueDefault = entity.ValueDefault,
                        InspItemCode = entity.InspItemCode,
                        InspItemName = entity.InspItemName,
                        IsEnable = entity.IsEnable,
                        Memo = entity.Memo
                    };
                    _DbContext.InspItem.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.InspItemDefect != null && entity.InspItemDefect.Count > 0)
                    {
                        foreach (var defect in entity.InspItemDefect)
                        {
                            if (defect == null || defect.InspDefectId <= 0) continue;
                            _DbContext.InspItemDefect.Add(new InspItemDefect
                            {
                                InspItemId = model.InspItemId,
                                InspDefectId = defect.InspDefectId
                            });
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

        public void UpdateInspItem(InspItemDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (entity == null || entity.InspItemId <= 0) throw new BusinessException("数据无效");
                    var model = _DbContext.InspItem.Find(entity.InspItemId);
                    if (model == null) throw new BusinessException("检测项目不存在");
                    model.InspItemType = entity.InspItemType;
                    model.ValueType = entity.ValueType;
                    model.ValuePrecision = entity.ValuePrecision;
                    model.ValueDefault = entity.ValueDefault;
                    model.InspItemCode = entity.InspItemCode;
                    model.InspItemName = entity.InspItemName;
                    model.IsEnable = entity.IsEnable;
                    model.Memo = entity.Memo;

                    // 精细同步 InspItemDefect（按 InspDefectId 比对增删）
                    var existingDefects = _DbContext.InspItemDefect.Where(x => x.InspItemId == entity.InspItemId).ToList();
                    var existingDefectIds = existingDefects.Select(d => d.InspDefectId).ToHashSet();
                    var incomingDefectIds = (entity.InspItemDefect ?? new List<InspDefectDto>())
                        .Where(d => d != null)
                        .Select(d => d.InspDefectId)
                        .ToHashSet();

                    // 需要新增的缺陷关联
                    var toAdd = incomingDefectIds.Except(existingDefectIds).ToList();
                    foreach (var defectId in toAdd)
                    {
                        _DbContext.InspItemDefect.Add(new InspItemDefect
                        {
                            InspItemId = model.InspItemId,
                            InspDefectId = defectId
                        });
                    }

                    // 需要删除的缺陷关联
                    var toRemove = existingDefects.Where(d => !incomingDefectIds.Contains(d.InspDefectId)).ToList();
                    if (toRemove.Count > 0)
                    {
                        _DbContext.InspItemDefect.RemoveRange(toRemove);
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

        public void DeleteInspItemById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.InspItem.Find(id);
                    if (model == null) throw new BusinessException("检测项目不存在");
                    _DbContext.InspItemDefect.RemoveRange(_DbContext.InspItemDefect.Where(x => x.InspItemId == id));
                    _DbContext.InspItem.Remove(model);
                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public InspItemDto GetInspItemById(int id)
        {
            var model = _DbContext.InspItem.AsNoTracking().FirstOrDefault(x => x.InspItemId == id);
            if (model == null) return null;
            var defects = _DbContext.InspItemDefect.AsNoTracking()
                .Where(x => x.InspItemId == id)
                .Join(_DbContext.InspDefect.AsNoTracking(),
                    lid => lid.InspDefectId,
                    rid => rid.InspDefectId,
                    (lid, rid) => new InspDefectDto
                    {
                        InspDefectId = rid.InspDefectId,
                        InspDefectSeverity = rid.InspDefectSeverity,
                        InspDefectCode = rid.InspDefectCode,
                        InspDefectName = rid.InspDefectName,
                        SuggestedAction = rid.SuggestedAction,
                        Memo = rid.Memo
                    })
                .ToList();
            return new InspItemDto
            {
                InspItemId = model.InspItemId,
                InspItemType = model.InspItemType,
                ValueType = model.ValueType,
                ValueDefault = model.ValueDefault,
                ValuePrecision = model.ValuePrecision,
                InspItemCode = model.InspItemCode,
                InspItemName = model.InspItemName,
                IsEnable = model.IsEnable,
                Memo = model.Memo,
                InspItemDefect = defects
            };
        }

        public QueryResult<InspItemDto> GetInspItemList(QueryCondition queryCondition)
        {
            var query = _DbContext.InspItem.AsNoTracking()
                .Select(x => new InspItemDto
                {
                    InspItemId = x.InspItemId,
                    InspItemType = x.InspItemType,
                    ValueType = x.ValueType,
                    ValueDefault = x.ValueDefault,
                    ValuePrecision = x.ValuePrecision,
                    InspItemCode = x.InspItemCode,
                    InspItemName = x.InspItemName,
                    IsEnable = x.IsEnable,
                    Memo = x.Memo
                });
            var result = query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());

            if (result?.Collection != null && result.Collection.Count > 0)
            {
                var itemIds = result.Collection.Select(i => i.InspItemId).ToList();
                var defectRows = _DbContext.InspItemDefect.AsNoTracking()
                    .Where(x => itemIds.Contains(x.InspItemId))
                    .Join(_DbContext.InspDefect.AsNoTracking(),
                        lid => lid.InspDefectId,
                        rid => rid.InspDefectId,
                        (lid, rid) => new
                        {
                            lid.InspItemId,
                            Defect = new InspDefectDto
                            {
                                InspDefectId = rid.InspDefectId,
                                InspDefectSeverity = rid.InspDefectSeverity,
                                InspDefectCode = rid.InspDefectCode,
                                InspDefectName = rid.InspDefectName,
                                SuggestedAction = rid.SuggestedAction,
                                Memo = rid.Memo
                            }
                        })
                    .ToList();

                var defectsByItemId = defectRows
                    .GroupBy(x => x.InspItemId)
                    .ToDictionary(g => g.Key, g => g.Select(z => z.Defect).ToList());

                foreach (var item in result.Collection)
                {
                    if (defectsByItemId.TryGetValue(item.InspItemId, out var list))
                        item.InspItemDefect = list;
                    else
                        item.InspItemDefect = new List<InspDefectDto>();
                }
            }

            return result;
        }

        #endregion

        #region 质检规程 Sip

        public int CreateSip(SipDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("质检规程数据不能为空");
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = new Sip
                    {
                        SipType = entity.SipType,
                        InspType = entity.InspType,
                        SamplingPlanNo = entity.SamplingPlanNo,
                        SamplingSize = entity.SamplingSize,
                        SamplingIntervalType = entity.SamplingIntervalType,
                        SamplingInterval = entity.SamplingInterval,
                        SamplingMethodDesc = entity.SamplingMethodDesc,
                        InventoryId = entity.InventoryId,
                        SipCode = entity.SipCode,
                        SipName = entity.SipName,
                        SipStatus = (int)SipStatus.Create,
                        SipVersion = entity.SipVersion ?? "",
                        Memo = entity.Memo
                    };
                    _DbContext.Sip.Add(sip);
                    _DbContext.SaveChanges();

                    var sipTransRcd = new SipTransRcd()
                    {
                        Id = 0,
                        SipId = sip.SipId,
                        SipStatus = SipStatus.Create.ToInt32(),
                        OpUserId = entity.OpUserId,
                        OpDateTime = entity.OpDateTime,
                    };
                    _DbContext.SipTransRcd.Add(sipTransRcd);
                    _DbContext.SaveChanges();

                    if (entity.SipProp != null)
                    {
                        foreach (var p in entity.SipProp)
                        {
                            _DbContext.SipProp.Add(new SipProp
                            {
                                SipId = sip.SipId,
                                PropId = p.PropId,
                                IsKey = p.IsKey,
                                DefaultPropValue = p.DefaultPropValue
                            });
                        }
                    }
                    if (entity.SipInspItem != null)
                    {
                        foreach (var item in entity.SipInspItem)
                        {
                            _DbContext.SipInspItem.Add(new SipInspItem
                            {
                                SipId = sip.SipId,
                                InspItemId = item.InspItemId,
                                InspItemSn = item.InspItemSn,
                                NominalValue = item.NominalValue,
                                LslValue = item.LslValue,
                                UslValue = item.UslValue,
                                AqlValue = item.AqlValue,
                                AcceptPoint = item.AcceptPoint,
                                RejectPoint = item.RejectPoint,
                                Memo = item.Memo,
                                InspMethodDesc = item.InspMethodDesc,
                                IsSpcItem = item.IsSpcItem
                            });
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
                var sip = _DbContext.Sip.Find(entity.SipId);
                if (sip == null) throw new BusinessException("质检规程不存在");
                if (sip.SipStatus != (int)SipStatus.Create) throw new BusinessException("只有状态为创建的质检规程才能修改");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    sip.SipType = entity.SipType;
                    sip.InspType = entity.InspType;
                    sip.SamplingIntervalType = entity.SamplingIntervalType;
                    sip.SamplingInterval = entity.SamplingInterval;
                    sip.SamplingMethodDesc = entity.SamplingMethodDesc;
                    sip.SamplingSize = entity.SamplingSize;
                    sip.InventoryId = entity.InventoryId;
                    sip.SipCode = entity.SipCode;
                    sip.SipName = entity.SipName;
                    sip.SipVersion = entity.SipVersion ?? sip.SipVersion;
                    sip.Memo = entity.Memo;

                    _DbContext.SipProp.RemoveRange(_DbContext.SipProp.Where(x => x.SipId == entity.SipId));
                    if (entity.SipProp != null)
                    {
                        foreach (var p in entity.SipProp)
                        {
                            _DbContext.SipProp.Add(new SipProp { SipId = sip.SipId, PropId = p.PropId, IsKey = p.IsKey, DefaultPropValue = p.DefaultPropValue });
                        }
                    }

                    _DbContext.SipInspItem.RemoveRange(_DbContext.SipInspItem.Where(x => x.SipId == entity.SipId));
                    if (entity.SipInspItem != null)
                    {
                        foreach (var item in entity.SipInspItem)
                        {
                            _DbContext.SipInspItem.Add(new SipInspItem
                            {
                                SipId = sip.SipId,
                                InspItemId = item.InspItemId,
                                InspItemSn = item.InspItemSn,
                                NominalValue = item.NominalValue,
                                LslValue = item.LslValue,
                                UslValue = item.UslValue,
                                AqlValue = item.AqlValue,
                                AcceptPoint = item.AcceptPoint,
                                RejectPoint = item.RejectPoint,
                                Memo = item.Memo,
                                InspMethodDesc = item.InspMethodDesc,
                                IsSpcItem = item.IsSpcItem
                            });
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

                    if (sip.SipStatus != (int)SipStatus.Create)
                        throw new BusinessException("只有状态为创建的质检规程才能删除");

                    _DbContext.SipTransRcd.RemoveRange(_DbContext.SipTransRcd.Where(x => x.SipId == id));
                    _DbContext.SipProp.RemoveRange(_DbContext.SipProp.Where(x => x.SipId == id));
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

        public SipDto GetSipById(int id)
        {
            var sip = _DbContext.Sip.AsNoTracking().Include(x => x.Inventory).FirstOrDefault(x => x.SipId == id);
            if (sip == null) return null;
            var dto = new SipDto
            {
                SipId = sip.SipId,
                SipType = sip.SipType,
                InspType = sip.InspType,
                SamplingIntervalType = sip.SamplingIntervalType,
                SamplingInterval = sip.SamplingInterval,
                SamplingSize = sip.SamplingSize,
                SamplingMethodDesc = sip.SamplingMethodDesc,
                InventoryId = sip.InventoryId,
                InventoryCode = sip.Inventory?.InventoryCode,
                InventoryName = sip.Inventory?.InventoryName,
                SipCode = sip.SipCode,
                SipName = sip.SipName,
                SipStatus = sip.SipStatus,
                SipVersion = sip.SipVersion,
                Memo = sip.Memo
            };
            var props = _DbContext.SipProp.AsNoTracking().Where(x => x.SipId == id).Include(x => x.Prop).ToList();
            dto.SipProp = props.Select(p => new SipPropDto
            {
                SipPropId = p.SipPropId,
                SipId = p.SipId,
                PropId = p.PropId,
                PropCode = p.Prop?.PropCode,
                PropName = p.Prop?.PropName,
                IsKey = p.IsKey,
                DefaultPropValue = p.DefaultPropValue
            }).ToList();
            var items = _DbContext.SipInspItem.AsNoTracking().Where(x => x.SipId == id).Include(x => x.InspItem).ToList();
            dto.SipInspItem = items.Select(i => new SipInspItemDto
            {
                SipInspItemId = i.SipInspItemId,
                SipId = i.SipId,
                InspItemId = i.InspItemId,
                InspItemCode = i.InspItem.InspItemCode,
                InspItemName = i.InspItem.InspItemName,
                ValueDefault = i.InspItem.ValueDefault,
                ValuePrecision = i.InspItem.ValuePrecision,
                ValueType = i.InspItem.ValueType,
                InspItemSn = i.InspItemSn,
                NominalValue = i.NominalValue,
                LslValue = i.LslValue,
                UslValue = i.UslValue,
                AqlValue = i.AqlValue,
                AcceptPoint = i.AcceptPoint,
                RejectPoint = i.RejectPoint,
                InspMethodDesc = i.InspMethodDesc,
                Memo = i.Memo,
                IsSpcItem = i.IsSpcItem
            }).ToList();
            return dto;
        }

        public QueryResult<SipDto> GetSipList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.Sip.AsNoTracking()
                        join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                        from b in inv.DefaultIfEmpty()
                        select new SipDto
                        {
                            SipId = a.SipId,
                            SipType = a.SipType,
                            InspType = a.InspType,
                            SamplingIntervalType = a.SamplingIntervalType,
                            SamplingInterval = a.SamplingInterval,
                            SamplingMethodDesc = a.SamplingMethodDesc,
                            SamplingSize = a.SamplingSize,
                            InventoryId = a.InventoryId,
                            InventoryCode = b.InventoryCode,
                            InventoryName = b.InventoryName,
                            SipCode = a.SipCode,
                            SipName = a.SipName,
                            SipStatus = a.SipStatus,
                            SipVersion = a.SipVersion,
                            Memo = a.Memo
                        };
            return query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());
        }

        public void ApproveSip(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = _DbContext.Sip.Find(id);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                    if (sip.SipStatus != (int)SipStatus.Create) throw new BusinessException("只有状态为创建的质检规程才能审核");
                    sip.SipStatus = (int)SipStatus.Review;
                    _DbContext.SaveChanges();

                    var sipTransRcd = new SipTransRcd()
                    {
                        Id = 0,
                        SipId = sip.SipId,
                        SipStatus = SipStatus.Review.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.SipTransRcd.Add(sipTransRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnApproveSip(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = _DbContext.Sip.Find(id);
                    if (sip == null) throw new BusinessException("质检规程不存在");
                    if (sip.SipStatus != (int)SipStatus.Review) throw new BusinessException("只有状态为已审核的质检规程才允许撤审");
                    sip.SipStatus = (int)SipStatus.Create;
                    _DbContext.SaveChanges();

                    var sipTransRcd = new SipTransRcd()
                    {
                        Id = 0,
                        SipId = sip.SipId,
                        SipStatus = SipStatus.Create.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.SipTransRcd.Add(sipTransRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region 质检单 InspOrder

        public int CreateInspOrder(InspOrderDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("质检单数据不能为空");
                var orderNo = _SystemMgmtService.GetOrderNo((int)OrderType.QcOrder);
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = new InspOrder
                    {
                        InspOrderDate = entity.InspOrderDate,
                        InspOrderNo = orderNo,
                        InspOrderStatus = (int)InspOrderStatus.Waiting,
                        InventoryId = entity.InventoryId,
                        SipId = entity.SipId,
                        Qty = entity.Qty,
                        QualifiedQty = entity.QualifiedQty,
                        Memo = entity.Memo
                    };
                    _DbContext.InspOrder.Add(order);
                    _DbContext.SaveChanges();

                    var inspOrderTransRcd = new InspOrderTransRcd()
                    {
                        Id = 0,
                        InspOrderId = order.InspOrderId,
                        InspOrderStatus = InspOrderStatus.Waiting.ToInt32(),
                        OpUserId = entity.OpUserId,
                        OpDateTime = entity.OpDateTime,
                    };
                    _DbContext.InspOrderTransRcd.Add(inspOrderTransRcd);
                    _DbContext.SaveChanges();

                    // 质检单-工单关联（用于查询返回工单号）
                    if (entity.WorkOrderId > 0)
                    {
                        _DbContext.InspOrderToWo.Add(new InspOrderToWo
                        {
                            InspOrderId = order.InspOrderId,
                            WorkOrderId = entity.WorkOrderId
                        });
                        _DbContext.SaveChanges();
                    }

                    if (entity.InspOrderPropItem != null)
                    {
                        foreach (var p in entity.InspOrderPropItem)
                        {
                            _DbContext.InspOrderPropItem.Add(new InspOrderPropItem { InspOrderId = order.InspOrderId, PropId = p.PropId, PropValue = p.PropValue });
                        }
                        _DbContext.SaveChanges();
                    }

                    if (entity.InspOrderItem != null)
                    {
                        foreach (var item in entity.InspOrderItem)
                        {
                            var oi = new InspOrderItem
                            {
                                InspOrderId = order.InspOrderId,
                                InspItemId = item.InspItemId,
                                InspItemValue = item.InspItemValue,
                                InspResult = item.InspResult
                            };
                            _DbContext.InspOrderItem.Add(oi);
                            _DbContext.SaveChanges();

                            if (item.InspOrderDefect != null && item.InspOrderDefect.Count > 0)
                            {
                                foreach (var d in item.InspOrderDefect)
                                {
                                    _DbContext.InspOrderDefect.Add(new InspOrderDefect { InspOrderItemId = oi.InspOrderItemId, InspDefectId = d.InspDefectId, InspDefectQty = d.InspDefectQty });
                                }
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

        public void UpdateInspOrder(InspOrderDto entity)
        {
            try
            {
                if (entity == null || entity.InspOrderId <= 0)
                    throw new BusinessException("数据无效");

                var order = _DbContext.InspOrder.Find(entity.InspOrderId);
                if (order == null)
                    throw new BusinessException("质检单不存在");

                if (order.InspOrderStatus == (int)InspOrderStatus.Review)
                    throw new BusinessException("质检单已进入评审状态，无法修改");
                if (order.InspOrderStatus == (int)InspOrderStatus.Closed)
                    throw new BusinessException("质检单已被关闭，无法修改");
                if (order.InspOrderStatus == (int)InspOrderStatus.Completed)
                    throw new BusinessException("质检单已被完成，无法修改");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    order.InspOrderDate = entity.InspOrderDate;
                    order.InventoryId = entity.InventoryId;
                    order.SipId = entity.SipId;
                    order.Qty = entity.Qty;
                    order.QualifiedQty = entity.QualifiedQty;
                    order.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    // 更新质检单-工单关联（只维护 InspOrderToWo 关联，不影响质检明细）
                    _DbContext.InspOrderToWo.RemoveRange(_DbContext.InspOrderToWo.Where(x => x.InspOrderId == entity.InspOrderId));
                    _DbContext.SaveChanges();
                    if (entity.WorkOrderId > 0)
                    {
                        _DbContext.InspOrderToWo.Add(new InspOrderToWo
                        {
                            InspOrderId = order.InspOrderId,
                            WorkOrderId = entity.WorkOrderId
                        });
                        _DbContext.SaveChanges();
                    }

                    _DbContext.InspOrderPropItem.RemoveRange(_DbContext.InspOrderPropItem.Where(x => x.InspOrderId == entity.InspOrderId));
                    _DbContext.SaveChanges();
                    if (entity.InspOrderPropItem != null)
                    {
                        foreach (var p in entity.InspOrderPropItem)
                        {
                            _DbContext.InspOrderPropItem.Add(new InspOrderPropItem { InspOrderId = order.InspOrderId, PropId = p.PropId, PropValue = p.PropValue });
                        }
                        _DbContext.SaveChanges();
                    }

                    var existingItems = _DbContext.InspOrderItem.Where(x => x.InspOrderId == entity.InspOrderId).ToList();
                    foreach (var oi in existingItems)
                    {
                        _DbContext.InspOrderDefect.RemoveRange(_DbContext.InspOrderDefect.Where(x => x.InspOrderItemId == oi.InspOrderItemId));
                    }
                    _DbContext.SaveChanges();

                    _DbContext.InspOrderItem.RemoveRange(existingItems);
                    _DbContext.SaveChanges();

                    if (entity.InspOrderItem != null)
                    {
                        foreach (var item in entity.InspOrderItem)
                        {
                            var oi = new InspOrderItem
                            {
                                InspOrderId = order.InspOrderId,
                                InspItemId = item.InspItemId,
                                InspItemValue = item.InspItemValue,
                                InspResult = item.InspResult
                            };
                            _DbContext.InspOrderItem.Add(oi);
                            _DbContext.SaveChanges();

                            if (item.InspOrderDefect != null && item.InspOrderDefect.Count > 0)
                            {
                                foreach (var d in item.InspOrderDefect)
                                {
                                    _DbContext.InspOrderDefect.Add(new InspOrderDefect { InspOrderItemId = oi.InspOrderItemId, InspDefectId = d.InspDefectId, InspDefectQty = d.InspDefectQty });
                                }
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
                    if (order.InspOrderStatus != (int)InspOrderStatus.Waiting) throw new BusinessException("只有状态为创建的质检单才能删除");
                    foreach (var oi in _DbContext.InspOrderItem.Where(x => x.InspOrderId == id))
                    {
                        _DbContext.InspOrderDefect.RemoveRange(_DbContext.InspOrderDefect.Where(x => x.InspOrderItemId == oi.InspOrderItemId));
                    }
                    _DbContext.InspOrderItem.RemoveRange(_DbContext.InspOrderItem.Where(x => x.InspOrderId == id));
                    _DbContext.InspOrderPropItem.RemoveRange(_DbContext.InspOrderPropItem.Where(x => x.InspOrderId == id));
                    _DbContext.InspOrderToWo.RemoveRange(_DbContext.InspOrderToWo.Where(x => x.InspOrderId == id));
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

        public InspOrderDto GetInspOrderById(int id)
        {
            var order = _DbContext.InspOrder.AsNoTracking().Include(x => x.Inventory).Include(x => x.Sip).FirstOrDefault(x => x.InspOrderId == id);
            if (order == null) return null;
            var dto = new InspOrderDto
            {
                InspOrderId = order.InspOrderId,
                InspOrderDate = order.InspOrderDate,
                InspOrderNo = order.InspOrderNo,
                InspOrderStatus = order.InspOrderStatus,
                InventoryId = order.InventoryId,
                InventoryCode = order.Inventory?.InventoryCode,
                InventoryName = order.Inventory?.InventoryName,
                SipId = order.SipId,
                SipCode = order.Sip?.SipCode,
                SipName = order.Sip?.SipName,
                InspType = order.Sip?.InspType ?? 0,
                Qty = order.Qty,
                QualifiedQty = order.QualifiedQty,
                Memo = order.Memo
            };

            // 工单号：通过 InspOrderToWo 关联查询
            var woInfo = _DbContext.InspOrderToWo.AsNoTracking()
                .Where(x => x.InspOrderId == id)
                .Select(x => new { x.WorkOrderId, WorkOrderNo = x.WorkOrder.WorkOrderNo })
                .FirstOrDefault();
            dto.WorkOrderId = woInfo?.WorkOrderId ?? 0;
            dto.WorkOrderNo = woInfo?.WorkOrderNo ?? "";

            // 根据工单ID查找所在工作中心以及区域
            dto.WorkCenterId = 0;
            dto.WorkCenterCode = "";
            dto.WorkCenterName = "";
            dto.AreaId = 0;
            dto.AreaCode = "";
            dto.AreaName = "";
            if (dto.WorkOrderId > 0)
            {
                var workCenterAsgmt = _DbContext.WorkOrderCenterAsgmt.AsNoTracking().FirstOrDefault(a => a.RcdStatus == RcdStatus.Active.ToInt32() && a.WorkOrderId == dto.WorkOrderId);
                if (workCenterAsgmt != null)
                {
                    var workCenter = _DbContext.WorkCenter.AsNoTracking().FirstOrDefault(a => a.WorkCenterId == workCenterAsgmt.WorkCenterId);
                    if (workCenter != null)
                    {
                        dto.WorkCenterId = workCenter.WorkCenterId;
                        dto.WorkCenterCode = workCenter.WorkCenterCode;
                        dto.WorkCenterName = workCenter.WorkCenterName;
                        var area = _DbContext.Area.AsNoTracking().FirstOrDefault(a => a.AreaId == workCenter.AreaId);
                        if (area != null)
                        {
                            dto.AreaId = area.AreaId;
                            dto.AreaCode = area.AreaCode;
                            dto.AreaName = area.AreaName;
                        }
                    }
                }
            }

            dto.InspOrderPropItem = _DbContext.InspOrderPropItem.AsNoTracking().Where(x => x.InspOrderId == id).Include(x => x.Prop)
                .Select(p => new InspOrderPropItemDto
                {
                    InspOrderPropItemId = p.InspOrderPropItemId,
                    InspOrderId = p.InspOrderId,
                    PropId = p.PropId,
                    PropCode = p.Prop != null ? p.Prop.PropCode : null,
                    PropName = p.Prop != null ? p.Prop.PropName : null,
                    PropValue = p.PropValue
                }).ToList();
            var items = _DbContext.InspOrderItem.AsNoTracking().Where(x => x.InspOrderId == id).Include(x => x.InspItem).ToList();
            dto.InspOrderItem = new List<InspOrderItemDto>();
            foreach (var oi in items)
            {
                var itemDto = new InspOrderItemDto
                {
                    InspOrderItemId = oi.InspOrderItemId,
                    InspOrderId = oi.InspOrderId,
                    InspItemId = oi.InspItemId,
                    InspItemCode = oi.InspItem?.InspItemCode,
                    InspItemName = oi.InspItem?.InspItemName,
                    InspItemValue = oi.InspItemValue,
                    InspResult = oi.InspResult
                };
                itemDto.InspOrderDefect = _DbContext.InspOrderDefect.AsNoTracking().Where(x => x.InspOrderItemId == oi.InspOrderItemId).Include(x => x.InspDefect)
                    .Select(d => new InspOrderDefectDto
                    {
                        InspOrderDefectId = d.InspOrderDefectId,
                        InspOrderItemId = d.InspOrderItemId,
                        InspDefectId = d.InspDefectId,
                        InspDefectCode = d.InspDefect.InspDefectCode,
                        InspDefectName = d.InspDefect.InspDefectName,
                        InspDefectQty = d.InspDefectQty
                    }).ToList();
                dto.InspOrderItem.Add(itemDto);
            }
            return dto;
        }

        public QueryResult<InspOrderDto> GetInspOrderList(QueryCondition queryCondition)
        {
            var query = from a in _DbContext.InspOrder.AsNoTracking()
                        join b in _DbContext.Inventory.AsNoTracking() on a.InventoryId equals b.InventoryId into inv
                        from b in inv.DefaultIfEmpty()
                        join c in _DbContext.Sip.AsNoTracking() on a.SipId equals c.SipId into sip
                        from c in sip.DefaultIfEmpty()
                        join d in _DbContext.InspOrderToWo.AsNoTracking() on a.InspOrderId equals d.InspOrderId into dTemp
                        from ds in dTemp.DefaultIfEmpty()
                        join e in _DbContext.WorkOrder.AsNoTracking() on ds.WorkOrderId equals e.WorkOrderId into eTemp
                        from es in eTemp.DefaultIfEmpty()
                        join f in _DbContext.WorkOrderCenterAsgmt.AsNoTracking() on new { es.WorkOrderId, RcdStatus = RcdStatus.Active.ToInt32() } equals new { f.WorkOrderId, f.RcdStatus } into fTemp
                        from fs in fTemp.DefaultIfEmpty()
                        join g in _DbContext.WorkCenter.AsNoTracking() on fs.WorkCenterId equals g.WorkCenterId into gTemp
                        from gs in gTemp.DefaultIfEmpty()
                        select new InspOrderDto
                        {
                            InspOrderId = a.InspOrderId,
                            InspOrderDate = a.InspOrderDate,
                            InspOrderNo = a.InspOrderNo,
                            InspOrderStatus = a.InspOrderStatus,
                            InventoryId = a.InventoryId,
                            InventoryCode = b.InventoryCode,
                            InventoryName = b.InventoryName,
                            SipId = a.SipId,
                            SipCode = c.SipCode,
                            SipName = c.SipName,
                            InspType = c != null ? c.InspType : 0,

                            WorkOrderId = ds == null ? 0 : ds.WorkOrderId,
                            WorkOrderNo = es == null ? "" : es.WorkOrderNo,
                            WorkCenterId = fs == null ? 0 : fs.WorkCenterId,
                            WorkCenterCode = gs == null ? "" : gs.WorkCenterCode,
                            WorkCenterName = gs == null ? "" : gs.WorkCenterName,
                            AreaId = gs == null ? 0 : gs.AreaId,
                            AreaCode = gs == null ? "" : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == gs.AreaId).AreaCode,
                            AreaName = gs == null ? "" : _DbContext.Area.AsNoTracking().FirstOrDefault(z => z.AreaId == gs.AreaId).AreaName,

                            Qty = a.Qty,
                            QualifiedQty = a.QualifiedQty,
                            Memo = a.Memo,

                            OpUserId = _DbContext.InspOrderTransRcd.Any(m => m.InspOrderId == a.InspOrderId && m.InspOrderStatus == (int)InspOrderStatus.Waiting) ?
                                        _DbContext.InspOrderTransRcd.Where(m => m.InspOrderId == a.InspOrderId && m.InspOrderStatus == (int)InspOrderStatus.Waiting).First().OpUserId : 0,
                            OpUserName = _DbContext.InspOrderTransRcd.Any(m => m.InspOrderId == a.InspOrderId && m.InspOrderStatus == (int)InspOrderStatus.Waiting) ?
                                        _DbContext.User.First(m => m.UserId == _DbContext.InspOrderTransRcd.Where(m => m.InspOrderId == a.InspOrderId && m.InspOrderStatus == (int)InspOrderStatus.Waiting).First().OpUserId).UserName : "",
                            OpDateTime = _DbContext.InspOrderTransRcd.Any(m => m.InspOrderId == a.InspOrderId && m.InspOrderStatus == (int)InspOrderStatus.Waiting) ?
                                        _DbContext.InspOrderTransRcd.Where(m => m.InspOrderId == a.InspOrderId && m.InspOrderStatus == (int)InspOrderStatus.Waiting).First().OpDateTime : DateTime.MinValue,
                        };
            var result = query.ToQueryResultByCondition(queryCondition ?? new QueryCondition());

            return result;
        }

        public void StartInspOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Waiting) throw new BusinessException("只有状态为创建的质检单才能启动");
                    order.InspOrderStatus = (int)InspOrderStatus.Inspecting;
                    _DbContext.SaveChanges();

                    var inspOrderTransRcd = new InspOrderTransRcd()
                    {
                        Id = 0,
                        InspOrderId = order.InspOrderId,
                        InspOrderStatus = InspOrderStatus.Waiting.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.InspOrderTransRcd.Add(inspOrderTransRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveInspOrder(InspOrderDto entity)
        {
            try
            {
                if (entity == null || entity.InspOrderId <= 0) throw new BusinessException("数据无效");
                var order = _DbContext.InspOrder.Find(entity.InspOrderId);
                if (order == null) throw new BusinessException("质检单不存在");
                if (order.InspOrderStatus != (int)InspOrderStatus.Inspecting) throw new BusinessException("只有检验状态的质检单可以保存");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    order.Qty = entity.Qty;
                    order.QualifiedQty = entity.QualifiedQty;
                    order.Memo = entity.Memo;

                    // 先取出现有的检测项目及其不良数据
                    var existingItems = _DbContext.InspOrderItem
                        .Where(x => x.InspOrderId == entity.InspOrderId)
                        .Include(x => x.InspOrderDefect)
                        .ToList();

                    var existingItemMap = existingItems.ToDictionary(x => x.InspOrderItemId);
                    var incomingItems = entity.InspOrderItem ?? new List<InspOrderItemDto>();
                    var handledItemIds = new HashSet<int>();

                    foreach (var itemDto in incomingItems)
                    {
                        InspOrderItem itemModel;
                        if (itemDto.InspOrderItemId > 0 && existingItemMap.TryGetValue(itemDto.InspOrderItemId, out itemModel))
                        {
                            // 更新已有记录
                            itemModel.InspItemId = itemDto.InspItemId;
                            itemModel.InspItemValue = itemDto.InspItemValue;
                            itemModel.InspResult = itemDto.InspResult;
                        }
                        else
                        {
                            // 新增记录
                            itemModel = new InspOrderItem
                            {
                                InspOrderId = order.InspOrderId,
                                InspItemId = itemDto.InspItemId,
                                InspItemValue = itemDto.InspItemValue,
                                InspResult = itemDto.InspResult
                            };
                            _DbContext.InspOrderItem.Add(itemModel);
                            _DbContext.SaveChanges();
                            // 由于上面 SaveChanges() 后才有主键，这里再加入 map 以便后续使用
                            existingItemMap[itemModel.InspOrderItemId] = itemModel;
                        }

                        handledItemIds.Add(itemModel.InspOrderItemId);

                        // 处理不良原因明细（按主键比对增删改）
                        var existingDefects = _DbContext.InspOrderDefect
                            .Where(x => x.InspOrderItemId == itemModel.InspOrderItemId)
                            .ToList();
                        var existingDefectMap = existingDefects.ToDictionary(x => x.InspOrderDefectId);
                        var incomingDefects = itemDto.InspOrderDefect ?? new List<InspOrderDefectDto>();
                        var handledDefectIds = new HashSet<int>();

                        foreach (var defectDto in incomingDefects)
                        {
                            InspOrderDefect defectModel;
                            if (defectDto.InspOrderDefectId > 0 && existingDefectMap.TryGetValue(defectDto.InspOrderDefectId, out defectModel))
                            {
                                defectModel.InspDefectId = defectDto.InspDefectId;
                                defectModel.InspDefectQty = defectDto.InspDefectQty;
                            }
                            else
                            {
                                defectModel = new InspOrderDefect
                                {
                                    InspOrderItemId = itemModel.InspOrderItemId,
                                    InspDefectId = defectDto.InspDefectId,
                                    InspDefectQty = defectDto.InspDefectQty
                                };
                                _DbContext.InspOrderDefect.Add(defectModel);
                            }
                            handledDefectIds.Add(defectModel.InspOrderDefectId);
                        }

                        // 删除多余的不良记录
                        foreach (var defect in existingDefects)
                        {
                            if (!handledDefectIds.Contains(defect.InspOrderDefectId))
                            {
                                _DbContext.InspOrderDefect.Remove(defect);
                            }
                        }

                        _DbContext.SaveChanges();
                    }

                    // 删除多余的检测项目（以及其不良记录）
                    foreach (var existing in existingItems)
                    {
                        if (!handledItemIds.Contains(existing.InspOrderItemId))
                        {
                            _DbContext.InspOrderDefect.RemoveRange(
                                _DbContext.InspOrderDefect.Where(x => x.InspOrderItemId == existing.InspOrderItemId));
                            _DbContext.InspOrderItem.Remove(existing);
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

        public void SubmitInspOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Inspecting) throw new BusinessException("只有检验状态的质检单可以提交");
                    var sipItems = _DbContext.SipInspItem.Include(m => m.InspItem).Where(m => m.SipId == order.SipId).ToList();
                    foreach (var item in sipItems)
                    {
                        var record = _DbContext.InspOrderItem.FirstOrDefault(m => m.InspOrderId == id && m.InspItemId == item.InspItemId);
                        if (record == null || string.IsNullOrEmpty(record.InspItemValue))
                        {
                            throw new BusinessException($"【{item.InspItem.InspItemName}】为必填项目，请检查");
                        }
                    }

                    var sipProps = _DbContext.SipProp.Include(m => m.Prop).Where(m => m.SipId == order.SipId && m.IsKey).ToList();
                    foreach (var item in sipProps)
                    {
                        var record = _DbContext.InspOrderPropItem.FirstOrDefault(m => m.InspOrderId == id && m.PropId == item.PropId);
                        if (record == null || string.IsNullOrEmpty(record.PropValue))
                        {
                            throw new BusinessException($"【{item.Prop.PropName}】为必填属性，请检查");
                        }
                    }

                    order.InspOrderStatus = (int)InspOrderStatus.Review;
                    _DbContext.SaveChanges();

                    var inspOrderTransRcd = new InspOrderTransRcd()
                    {
                        Id = 0,
                        InspOrderId = order.InspOrderId,
                        InspOrderStatus = InspOrderStatus.Review.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.InspOrderTransRcd.Add(inspOrderTransRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UnSubmitInspOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Review) throw new BusinessException("只有评审状态的质检单需要撤销");
                    order.InspOrderStatus = (int)InspOrderStatus.Inspecting;
                    _DbContext.SaveChanges();

                    var inspOrderTransRcd = new InspOrderTransRcd()
                    {
                        Id = 0,
                        InspOrderId = order.InspOrderId,
                        InspOrderStatus = InspOrderStatus.Inspecting.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.InspOrderTransRcd.Add(inspOrderTransRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ReviewInspOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Review) throw new BusinessException("只有待评审状态的质检单可以评审");
                    order.InspOrderStatus = (int)InspOrderStatus.Completed;
                    _DbContext.SaveChanges();

                    var inspOrderTransRcd = new InspOrderTransRcd()
                    {
                        Id = 0,
                        InspOrderId = order.InspOrderId,
                        InspOrderStatus = InspOrderStatus.Inspecting.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.InspOrderTransRcd.Add(inspOrderTransRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void CloseInspOrder(int id, int userId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var order = _DbContext.InspOrder.Find(id);
                    if (order == null) throw new BusinessException("质检单不存在");
                    if (order.InspOrderStatus != (int)InspOrderStatus.Inspecting) throw new BusinessException("只有检验中的质检单允许关闭");
                    order.InspOrderStatus = (int)InspOrderStatus.Closed;
                    _DbContext.SaveChanges();
                    var inspOrderTransRcd = new InspOrderTransRcd()
                    {
                        Id = 0,
                        InspOrderId = order.InspOrderId,
                        InspOrderStatus = InspOrderStatus.Inspecting.ToInt32(),
                        OpUserId = userId,
                        OpDateTime = DateTime.Now,
                    };
                    _DbContext.InspOrderTransRcd.Add(inspOrderTransRcd);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion
    }
}
