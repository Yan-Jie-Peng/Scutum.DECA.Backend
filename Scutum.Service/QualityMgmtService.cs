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
                Memo = item.Memo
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
            target.Memo = item.Memo;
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
                Memo = item.Memo
            };
        }

        private static SipDto ToSipDto(Sip sip, Inventory inventory)
        {
            return new SipDto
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
                Memo = sip.Memo
            };
        }

        public int CreateSip(SipDto entity)
        {
            try
            {
                if (entity == null) throw new BusinessException("质检规程数据不能为空");
                if (string.IsNullOrWhiteSpace(entity.SipName)) throw new BusinessException("质检规程名称不能为空");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var sip = new Sip
                    {
                        SipType = entity.SipType,
                        InspType = entity.InspType,
                        SamplingPlanNo = entity.SamplingPlanNo,
                        SamplingType = entity.SamplingType,
                        SampleSize = entity.SampleSize,
                        InspLevel = entity.InspLevel,
                        AqlValue = entity.AqlValue,
                        SamplingInterval = entity.SamplingInterval,
                        InventoryId = entity.InventoryId,
                        SipName = entity.SipName,
                        SipStatus = (int)SipStatus.Create,
                        SipVersion = entity.SipVersion ?? "",
                        Memo = entity.Memo
                    };
                    _DbContext.Sip.Add(sip);
                    _DbContext.SaveChanges();

                    _DbContext.SipTransRcd.Add(new SipTransRcd
                    {
                        SipId = sip.SipId,
                        SipStatus = SipStatus.Create.ToInt32(),
                        OpUserId = entity.OpUserId,
                        OpDateTime = entity.OpDateTime != default ? entity.OpDateTime : DateTime.Now,
                    });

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
                if (sip.SipStatus != (int)SipStatus.Create) throw new BusinessException("只有状态为创建的质检规程才能修改");
                if (string.IsNullOrWhiteSpace(entity.SipName)) throw new BusinessException("质检规程名称不能为空");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    sip.SipType = entity.SipType;
                    sip.InspType = entity.InspType;
                    sip.SamplingPlanNo = entity.SamplingPlanNo;
                    sip.SamplingType = entity.SamplingType;
                    sip.SampleSize = entity.SampleSize;
                    sip.InspLevel = entity.InspLevel;
                    sip.AqlValue = entity.AqlValue;
                    sip.SamplingInterval = entity.SamplingInterval;
                    sip.InventoryId = entity.InventoryId;
                    sip.SipName = entity.SipName;
                    sip.SipVersion = entity.SipVersion ?? sip.SipVersion;
                    sip.Memo = entity.Memo;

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
                    if (sip.SipStatus != (int)SipStatus.Create)
                        throw new BusinessException("只有状态为创建的质检规程才能删除");

                    _DbContext.SipTransRcd.RemoveRange(_DbContext.SipTransRcd.Where(x => x.SipId == id));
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
            var sip = _DbContext.Sip.AsNoTracking()
                .Include(x => x.Inventory)
                .Include(x => x.SipInspItem)
                .FirstOrDefault(x => x.SipId == id);
            if (sip == null) return null;

            var dto = ToSipDto(sip, sip.Inventory);
            dto.SipInspItem = sip.SipInspItem
                .OrderBy(x => x.InspItemSn)
                .Select(ToSipInspItemDto)
                .ToList();

            var lastTrans = _DbContext.SipTransRcd.AsNoTracking()
                .Where(x => x.SipId == id)
                .OrderByDescending(x => x.OpDateTime)
                .FirstOrDefault();
            if (lastTrans != null)
            {
                dto.OpUserId = lastTrans.OpUserId;
                dto.OpDateTime = lastTrans.OpDateTime;
            }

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
