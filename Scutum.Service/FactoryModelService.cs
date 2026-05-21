using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
    public partial class FactoryModelService : IFactoryModelService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly IHttpContextAccessor _httpContext;

        public FactoryModelService(ScutumContext context, IOptions<AppSettingArgs> settings, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _Appsetting = settings;
            _httpContext = httpContext;
        }

        public List<Core.EnumEntry<Core.PhysicalModelType, int>> GetPhysicalModelTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.PhysicalModelType, int>();
            }
            catch
            {
                throw;
            }
        }

        public List<Core.EnumEntry<Core.WorkCenterType, int>> GetWorkCenterTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.WorkCenterType, int>();
            }
            catch
            {
                throw;
            }
        }

        #region Enterprise

        public void SetEnterprise(EnterpriseDto entity)
        {
            try
            {
                var model = _DbContext.Enterprise.FirstOrDefault(a => a.EnterpriseId == entity.EnterpriseId);
                if (model == null)
                {
                    var enterprise = new Enterprise()
                    {
                        EnterpriseId = entity.EnterpriseId,
                        EnterpriseCode = entity.EnterpriseCode,
                        EnterpriseName = entity.EnterpriseName,
                        EnterpriseShortName = entity.EnterpriseShortName,
                        EnterpriseLogo = entity.EnterpriseLogo,
                        EnterpriseSlogan = entity.EnterpriseSlogan,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.Enterprise.Add(enterprise);
                }
                else
                {
                    model.EnterpriseCode = entity.EnterpriseCode;
                    model.EnterpriseName = entity.EnterpriseName;
                    model.EnterpriseShortName = entity.EnterpriseShortName;
                    model.EnterpriseLogo = entity.EnterpriseLogo;
                    model.EnterpriseSlogan = entity.EnterpriseSlogan;
                    model.Memo = entity.Memo;
                }

                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EnterpriseDto GetEnterprise()
        {
            try
            {
                var query = from a in _DbContext.Enterprise.AsNoTracking()
                            select new EnterpriseDto
                            {
                                EnterpriseId = a.EnterpriseId,
                                EnterpriseCode = a.EnterpriseCode,
                                EnterpriseName = a.EnterpriseName,
                                EnterpriseShortName = a.EnterpriseShortName,
                                EnterpriseLogo = a.EnterpriseLogo,
                                EnterpriseSlogan = a.EnterpriseSlogan,
                                Memo = a.Memo,
                            };

                return query.FirstOrDefault();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #region Site

        public int CreateSite(SiteDto entity)
        {
            try
            {
                if (_DbContext.Site.Any(m => m.SiteCode == entity.SiteCode))
                    throw new BusinessException("工厂编码重复，请检查");

                var model = new Site()
                {
                    SiteId = 0,
                    EnterpriseId = entity.EnterpriseId,
                    SiteCode = entity.SiteCode,
                    SiteName = entity.SiteName,
                    Memo = entity.Memo ?? "",
                    Latitude = entity.Latitude,
                    Longitude = entity.Longitude
                };

                _DbContext.Site.Add(model);
                _DbContext.SaveChanges();

                return model.SiteId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateSite(SiteDto entity)
        {
            try
            {
                var model = _DbContext.Site.Find(entity.SiteId) ?? throw new BusinessException("工厂不存在，请检查");

                if (_DbContext.Site.Any(m => m.SiteCode == entity.SiteCode && m.SiteId != entity.SiteId))
                    throw new BusinessException("工厂编码重复，请检查");

                model.EnterpriseId = entity.EnterpriseId;
                model.SiteCode = entity.SiteCode;
                model.SiteName = entity.SiteName;
                model.Memo = entity.Memo;
                model.Latitude = entity.Latitude;
                model.Longitude = entity.Longitude;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteSiteById(int id)
        {
            try
            {
                var model = _DbContext.Site.Find(id) ?? throw new BusinessException("工厂不存在，请检查");

                if (_DbContext.Area.Any(a => a.SiteId == model.SiteId))
                    throw new BusinessException("工厂下存在关联区域，不允许删除");

                _DbContext.Site.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public SiteDto GetSiteById(int id)
        {
            try
            {
                var query = from a in _DbContext.Site.AsNoTracking()
                            join b in _DbContext.Enterprise.AsNoTracking() on a.EnterpriseId equals b.EnterpriseId
                            where a.SiteId == id
                            select new SiteDto
                            {
                                SiteId = a.SiteId,
                                EnterpriseId = a.EnterpriseId,
                                EnterpriseCode = b.EnterpriseCode,
                                EnterpriseName = b.EnterpriseName,
                                EnterpriseShortName = b.EnterpriseShortName,
                                SiteCode = a.SiteCode,
                                SiteName = a.SiteName,
                                Longitude = a.Longitude,
                                Latitude = a.Latitude,
                                Memo = a.Memo,
                            };

                return query.FirstOrDefault() ?? throw new BusinessException("工厂不存在，请检查");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<SiteDto> GetSiteList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Site.AsNoTracking()
                            join b in _DbContext.Enterprise.AsNoTracking() on a.EnterpriseId equals b.EnterpriseId
                            select new SiteDto
                            {
                                SiteId = a.SiteId,
                                EnterpriseId = a.EnterpriseId,
                                EnterpriseCode = b.EnterpriseCode,
                                EnterpriseName = b.EnterpriseName,
                                EnterpriseShortName = b.EnterpriseShortName,
                                SiteCode = a.SiteCode,
                                SiteName = a.SiteName,
                                Longitude = a.Longitude,
                                Latitude = a.Latitude,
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

        #region Area

        public void CreateArea(AreaDto entity)
        {
            try
            {
                if (_DbContext.Area.Any(m => m.AreaCode == entity.AreaCode && entity.SiteCode == m.Site.SiteCode))
                    throw new BusinessException("区域编码重复，请检查");

                var model = new Area()
                {
                    AreaId = 0,
                    SiteId = entity.SiteId,
                    AreaCode = entity.AreaCode,
                    AreaName = entity.AreaName,
                    Memo = entity.Memo ?? "",
                };

                _DbContext.Area.Add(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateArea(AreaDto entity)
        {
            try
            {
                var model = _DbContext.Area.Find(entity.AreaId) ?? throw new BusinessException("区域不存在，请检查");

                if (_DbContext.Area.Any(m => m.AreaCode == entity.AreaCode && m.AreaId != entity.AreaId))
                    throw new BusinessException("区域编码重复，请检查");

                model.SiteId = entity.SiteId;
                model.AreaCode = entity.AreaCode;
                model.AreaName = entity.AreaName;
                model.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteAreaById(int id)
        {
            try
            {
                var model = _DbContext.Area.Find(id) ?? throw new BusinessException("区域不存在，请检查");

                if (_DbContext.WorkCenter.Any(a => a.AreaId == model.AreaId))
                    throw new BusinessException("区域下存在关联生产中心，不允许删除");

                _DbContext.Area.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public AreaDto GetAreaById(int id)
        {
            try
            {
                var query = from a in _DbContext.Area.AsNoTracking()
                            join b in _DbContext.Site.AsNoTracking() on a.SiteId equals b.SiteId
                            where a.AreaId == id
                            select new AreaDto
                            {
                                AreaId = a.AreaId,
                                SiteId = a.SiteId,
                                SiteCode = b.SiteCode,
                                SiteName = b.SiteName,
                                AreaCode = a.AreaCode,
                                AreaName = a.AreaName,
                                Memo = a.Memo,
                            };

                return query.FirstOrDefault() ?? throw new BusinessException("区域不存在，请检查");
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<AreaDto> GetAreaList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Area.AsNoTracking()
                            join b in _DbContext.Site.AsNoTracking() on a.SiteId equals b.SiteId
                            select new AreaDto
                            {
                                AreaId = a.AreaId,
                                SiteId = a.SiteId,
                                SiteCode = b.SiteCode,
                                SiteName = b.SiteName,
                                AreaCode = a.AreaCode,
                                AreaName = a.AreaName,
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

        #region WorkCenter

        public int CreateWorkCenter(WorkCenterDto entity)
        {
            try
            {
                if (_DbContext.WorkCenter.Any(m => m.WorkCenterCode == entity.WorkCenterCode))
                    throw new BusinessException("生产中心编码重复，请检查");

                var area = _DbContext.Area.Find(entity.AreaId);
                if (area == null)
                    throw new BusinessException("选择的区域不存在，请检查");

                var model = new WorkCenter()
                {
                    WorkCenterId = 0,
                    AreaId = entity.AreaId,
                    WorkCenterType = entity.WorkCenterType,
                    WorkCenterCode = entity.WorkCenterCode,
                    WorkCenterName = entity.WorkCenterName,
                    Memo = entity.Memo ?? "",
                };
                _DbContext.WorkCenter.Add(model);
                _DbContext.SaveChanges();

                return model.WorkCenterId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateWorkCenter(WorkCenterDto entity)
        {
            try
            {
                var model = _DbContext.WorkCenter.Find(entity.WorkCenterId);
                if (model == null)
                    throw new BusinessException("生产中心不存在，请检查");

                if (_DbContext.WorkCenter.Any(m => m.WorkCenterCode == entity.WorkCenterCode && m.WorkCenterId != entity.WorkCenterId))
                    throw new BusinessException("生产中心编码重复，请检查");

                var area = _DbContext.Area.Find(entity.AreaId);
                if (area == null)
                    throw new BusinessException("选择的区域不存在，请检查");

                model.AreaId = entity.AreaId;
                model.WorkCenterType = entity.WorkCenterType;
                model.WorkCenterCode = entity.WorkCenterCode;
                model.WorkCenterName = entity.WorkCenterName;
                model.Memo = entity.Memo;
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteWorkCenterById(int id)
        {
            try
            {
                var model = _DbContext.WorkCenter.Find(id);
                if (model == null)
                    throw new BusinessException("生产中心不存在，请检查");

                if (_DbContext.WorkUnit.Any(a => a.WorkCenterId == id))
                    throw new BusinessException("生产中心下存在关联生产单元，不允许删除");

                _DbContext.WorkCenter.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public WorkCenterDto GetWorkCenterById(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkCenter.AsNoTracking()
                            join b in _DbContext.Area.AsNoTracking() on a.AreaId equals b.AreaId
                            where a.WorkCenterId == id
                            select new WorkCenterDto
                            {
                                WorkCenterId = a.WorkCenterId,
                                AreaId = a.AreaId,
                                AreaCode = b.AreaCode,
                                AreaName = b.AreaName,
                                WorkCenterType = a.WorkCenterType,
                                WorkCenterCode = a.WorkCenterCode,
                                WorkCenterName = a.WorkCenterName,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("生产中心不存在，请检查");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<WorkCenterDto> GetWorkCenterList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkCenter.AsNoTracking()
                            join b in _DbContext.Area.AsNoTracking() on a.AreaId equals b.AreaId
                            select new WorkCenterDto
                            {
                                WorkCenterId = a.WorkCenterId,
                                AreaId = a.AreaId,
                                AreaCode = b.AreaCode,
                                AreaName = b.AreaName,
                                WorkCenterType = a.WorkCenterType,
                                WorkCenterCode = a.WorkCenterCode,
                                WorkCenterName = a.WorkCenterName,
                                WorkCenterSpec = "",
                                Memo = a.Memo
                            };

                query = query.ToQueryableByCondition(queryCondition);
                var result = query.ToQueryResultByCondition(queryCondition?.PageCondition);
                FillWorkCenterSpecs(result.Collection);
                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 为列表项填充 WorkCenterSpec：取各中心 WorkUnitCode 最大的 WorkUnit 下主机设备的 EqSpec。
        /// </summary>
        private void FillWorkCenterSpecs(List<WorkCenterDto> items)
        {
            if (items == null || items.Count == 0)
                return;

            var workCenterIds = items.Select(a => a.WorkCenterId).ToList();
            var workUnitList = _DbContext.WorkUnit.AsNoTracking()
                .Where(a => workCenterIds.Contains(a.WorkCenterId))
                .ToList();

            var workUnitByWorkCenterId = workUnitList
                .GroupBy(w => w.WorkCenterId)
                .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.WorkUnitCode).First());

            var workUnitIds = workUnitByWorkCenterId.Values.Select(w => w.WorkUnitId).ToList();
            if (workUnitIds.Count == 0)
                return;

            var hostEqByWorkUnitId = _DbContext.EqUnitAsgmt.AsNoTracking()
                .Include(a => a.Eq)
                .Where(a => workUnitIds.Contains(a.WorkUnitId) && a.IsHost)
                .ToList()
                .GroupBy(a => a.WorkUnitId)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var item in items)
            {
                if (!workUnitByWorkCenterId.TryGetValue(item.WorkCenterId, out var workUnit))
                    continue;
                if (!hostEqByWorkUnitId.TryGetValue(workUnit.WorkUnitId, out var eqUnit))
                    continue;
                if (eqUnit.Eq != null)
                    item.WorkCenterSpec = eqUnit.Eq.EqSpec;
            }
        }

        public WorkCenterSummaryDto GetWorkCenterSummaryById(int id)
        {
            try
            {
                var currentDateTime = DateTime.Now.ToLocalTime();
                var currentDate = DateOnly.FromDateTime(currentDateTime);

                var workCenter = _DbContext.WorkCenter.AsNoTracking().FirstOrDefault(a => a.WorkCenterId == id);
                if (workCenter == null)
                    return null;

                // 获取该WorkCenter下最后一个WorkUnit下主机（根据WorkUnitCode排序）
                var workCenterDetail = new WorkCenterSummaryDto();
                workCenterDetail.WorkCenterId = workCenter.WorkCenterId;
                workCenterDetail.AreaId = workCenter.AreaId;
                workCenterDetail.WorkCenterType = workCenter.WorkCenterType;
                workCenterDetail.WorkCenterCode = workCenter.WorkCenterCode;
                workCenterDetail.WorkCenterName = workCenter.WorkCenterName;
                workCenterDetail.Memo = workCenter.Memo;
                workCenterDetail.WorkCenterImage = "";
                workCenterDetail.WorkCenterStatus = Core.EquipmentStatus.Offline.ToInt32();
                workCenterDetail.CycleCount = 0;
                workCenterDetail.Qty = 0;
                workCenterDetail.CalcQty = 0;
                workCenterDetail.CpltQty = 0;
                workCenterDetail.Ct = 0;
                workCenterDetail.Oee = 0;
                workCenterDetail.YesterdayOee = 0;

                var workUnit = _DbContext.WorkUnit.AsNoTracking().Where(a => a.WorkCenterId == workCenter.WorkCenterId).OrderByDescending(a => a.WorkUnitCode).FirstOrDefault();
                if (workUnit != null)
                {
                    var eqUnit = _DbContext.EqUnitAsgmt.AsNoTracking().Include(a => a.Eq).Where(a => a.IsHost == true && a.WorkUnitId == workUnit.WorkUnitId).FirstOrDefault();
                    if (eqUnit != null)
                    {
                        // 获取图片
                        var attachment = _DbContext.Attachment.AsNoTracking().FirstOrDefault(a => a.SourceType == "Eq" && a.SourceId == eqUnit.Eq.EqId);
                        if (attachment != null)
                            workCenterDetail.WorkCenterImage = attachment.ServerPath;

                        var newestTagList = IIoT.DataPool.Instance.NewestTagList;
                        Dictionary<int, TagDto>? newestTagById = null;
                        if (newestTagList != null)
                        {
                            newestTagById = newestTagList
                                .GroupBy(a => a.TagId)
                                .ToDictionary(g => g.Key, g => g.First());
                        }

                        var eqParamItems = _DbContext.DigitalEntityParamItem
                            .AsNoTracking()
                            .Include(a => a.Param)
                            .Where(a => a.DigitalEntityId == eqUnit.Eq.DigitalEntityId)
                            .ToList();
                        var eqParamByCode = eqParamItems
                            .Where(a => a.Param != null)
                            .GroupBy(a => a.Param.ParamCode)
                            .ToDictionary(g => g.Key, g => g.First());

                        // 获取状态
                        eqParamByCode.TryGetValue("EquipmentStatus", out var eqStatusTag);
                        if (eqStatusTag != null)
                        {
                            var dataResult = _DbContext.ts_tag_orig.AsNoTracking().Where(a => a.tagid == eqStatusTag.TagId).OrderByDescending(a => a.timestamp).FirstOrDefault();
                            if (dataResult != null)
                                workCenterDetail.WorkCenterStatus = Convert.ToInt32(dataResult.tagvalue);
                        }

                        // 获取当前设备对应工单的产量
                        eqParamByCode.TryGetValue("CycleCount", out var eqOutputTag);
                        // 获取正在执行工单对应的生产中心
                        var workOrderCenterAsgmt = (from wca in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                                                    join wo in _DbContext.WorkOrder.AsNoTracking() on wca.WorkOrderId equals wo.WorkOrderId
                                                    where wo.WorkOrderStatus == WorkOrderStatus.InProcess.ToInt32()
                                                          && wca.RcdStatus == RcdStatus.Active.ToInt32()
                                                          && wca.WorkCenterId == workCenter.WorkCenterId
                                                    select wca).FirstOrDefault();
                        if (workOrderCenterAsgmt != null)
                        {
                            // 工单号跟计划数量
                            var currentWorkOrder = _DbContext.WorkOrder.AsNoTracking().FirstOrDefault(a => a.WorkOrderId == workOrderCenterAsgmt.WorkOrderId);
                            workCenterDetail.WorkOrderNo = currentWorkOrder.WorkOrderNo;
                            workCenterDetail.Qty = currentWorkOrder.Qty;

                            // 根据获取到的工单，找到工单的实际开始时间
                            var workOrderTransRcd = _DbContext.WorkOrderTransRcd.AsNoTracking().Where(a => a.WorkOrderId == workOrderCenterAsgmt.WorkOrderId && a.WorkOrderStatus == WorkOrderStatus.InProcess.ToInt32()).OrderBy(a => a.OpDateTime).FirstOrDefault();
                            if (workOrderTransRcd != null)
                            {
                                var start = workOrderTransRcd.OpDateTime.ToUniversalTime();
                                var end = currentDateTime.ToUniversalTime();

                                if (eqOutputTag != null)
                                {
                                    // 直接使用sql语句查询，直接计算出与上一条记录的差值
                                    var sql = @"select
                                                    ""timestamp"",
                                                    tagid,
                                                    tagvalue, 
                                                    lag(tagvalue) over (partition by tagid order by ""timestamp"") as pretagvalue
                                                from ts_tag_orig
                                                where tagid = {0}
                                                and tagvalue <> '0'
                                                and ""timestamp"" > {1}
                                                and ""timestamp"" < {2}
                                                order by ""timestamp""";

                                    // 查询结果集
                                    var dataResults = _DbContext.Database.SqlQueryRaw<tagValueDto>(sql, eqOutputTag.TagId, start, end).ToList();
                                    if (dataResults != null && dataResults.Count > 0)
                                    {
                                        decimal outputValue = 0;
                                        foreach (var dataResult in dataResults)
                                        {
                                            if (dataResult.pretagvalue == null)
                                                continue;

                                            if (dataResult.pretagvalue != null && Convert.ToInt32(dataResult.tagvalue) - Convert.ToInt32(dataResult.pretagvalue) <= 0)
                                                continue;

                                            outputValue += (Convert.ToInt32(dataResult.tagvalue) - Convert.ToInt32(dataResult.pretagvalue));
                                        }

                                        // 理论常量
                                        workCenterDetail.CalcQty = outputValue;
                                    }
                                }
                            }
                        }

                        // 理论周期Ct，取理论合模时间
                        eqParamByCode.TryGetValue("CycleTime", out var eqCycleTimeTag);
                        if (newestTagById != null)
                        {
                            if (eqCycleTimeTag != null)
                            {
                                newestTagById.TryGetValue(eqCycleTimeTag.TagId, out var result);
                                if (result != null && result.RealtimeValue != "")
                                {
                                    workCenterDetail.Ct = Convert.ToDecimal(result.RealtimeValue);
                                }
                            }

                            if (eqOutputTag != null)
                            {
                                newestTagById.TryGetValue(eqOutputTag.TagId, out var result);
                                if (result != null && result.RealtimeValue != "")
                                {
                                    workCenterDetail.CycleCount = Convert.ToDecimal(result.RealtimeValue);
                                }
                            }
                        }

                        // 计算OEE
                        var statusResults = _DbContext.EqStatusConcat.AsNoTracking().Where(a => a.StatsDate >= currentDate.AddDays(-1) && a.StatsDate <= currentDate && a.EqId == eqUnit.Eq.EqId).ToList();

                        // 计算今日OEE
                        double currentOee = 0;
                        var cStatusResults = statusResults.Where(a => a.StatsDate == currentDate && a.EqId == eqUnit.Eq.EqId).ToList();
                        double cIdlingDuration = 0;
                        double cRunningDuration = 0;
                        double cFailedDuration = 0;
                        foreach (var cStatusResult in cStatusResults)
                        {
                            if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                            {
                                var idlingSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                cIdlingDuration += idlingSpan.TotalSeconds;
                            }
                            else if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                            {
                                var runningSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                cRunningDuration += runningSpan.TotalSeconds;
                            }
                            else if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                            {
                                var failedSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                cFailedDuration += failedSpan.TotalSeconds;
                            }
                        }

                        if ((cIdlingDuration + cRunningDuration + cFailedDuration) > 0)
                        {
                            currentOee = cRunningDuration / (cIdlingDuration + cRunningDuration + cFailedDuration);
                        }

                        workCenterDetail.Oee = currentOee;

                        // 计算昨日OEE
                        double yesterdayOee = 0;
                        var yStatusResults = statusResults.Where(a => a.StatsDate == currentDate.AddDays(-1) && a.EqId == eqUnit.Eq.EqId).ToList();
                        double yIdlingDuration = 0;
                        double yRunningDuration = 0;
                        double yFailedDuration = 0;
                        foreach (var yStatusResult in yStatusResults)
                        {
                            if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                            {
                                var idlingSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                yIdlingDuration += idlingSpan.TotalSeconds;
                            }
                            else if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                            {
                                var runningSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                yRunningDuration += runningSpan.TotalSeconds;
                            }
                            else if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                            {
                                var failedSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                yFailedDuration += failedSpan.TotalSeconds;
                            }
                        }

                        if ((yIdlingDuration + yRunningDuration + yFailedDuration) > 0)
                        {
                            yesterdayOee = yRunningDuration / (yIdlingDuration + yRunningDuration + yFailedDuration);
                        }

                        workCenterDetail.YesterdayOee = yesterdayOee;

                        // 获取报警信息
                        var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                          join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                          join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                          join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                          join e in _DbContext.DigitalEntityParamClass.AsNoTracking() on b.DigitalEntityParamClassId equals e.DigitalEntityParamClassId
                                          where d.EqId == eqUnit.Eq.EqId && b.DigitalEntityParamTypeId == 40000000
                                          select new
                                          {
                                              d.EqId,
                                              a.DigitalEntityId,
                                              a.ParamId,
                                              c.ParamCode,
                                              c.ParamName,
                                              e.DigitalEntityParamClassCode,
                                              a.TagId
                                          }).ToList();

                        if (paramItems != null && paramItems.Count > 0 && newestTagById != null)
                        {
                            var paramClassByTagId = paramItems
                                .GroupBy(a => a.TagId)
                                .ToDictionary(g => g.Key, g => g.First().DigitalEntityParamClassCode);
                            foreach (var kv in paramClassByTagId)
                            {
                                if (!newestTagById.TryGetValue(kv.Key, out var tagData) || tagData == null || tagData.RealtimeValue == "0")
                                    continue;

                                var classCode = kv.Value;
                                if (classCode == "Fault")
                                    workCenterDetail.HasFault = true;
                                else if (classCode == "Alarm")
                                    workCenterDetail.HasAlarm = true;
                                else if (classCode == "Notification")
                                    workCenterDetail.HasNotification = true;
                            }
                        }
                    }
                }

                return workCenterDetail;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<WorkCenterSummaryDto> GetWorkCenterSummaryByAreaId(int areaId)
        {
            try
            {
                var currentDateTime = DateTime.Now.ToLocalTime();
                var currentDate = DateOnly.FromDateTime(currentDateTime);

                List<WorkCenterSummaryDto> workCenterDetails = new List<WorkCenterSummaryDto>();

                // 根据AreaId获取WorkCenter的列表
                var query = (from a in _DbContext.WorkCenter.AsNoTracking()
                             where a.AreaId == areaId
                             select new
                             {
                                 a.WorkCenterId,
                                 a.AreaId,
                                 a.WorkCenterType,
                                 a.WorkCenterCode,
                                 a.WorkCenterName,
                                 a.Memo
                             }).ToList();

                if (query.Count == 0)
                    return workCenterDetails;

                var newestTagList = IIoT.DataPool.Instance.NewestTagList;
                Dictionary<int, TagDto>? newestTagById = null;
                if (newestTagList != null)
                {
                    newestTagById = newestTagList
                        .GroupBy(a => a.TagId)
                        .ToDictionary(g => g.Key, g => g.First());
                }

                var workCenterIds = query.Select(a => a.WorkCenterId).ToList();

                // 该区域下派工关联：正在执行工单 + Active，按生产中心分组（与循环内 FirstOrDefault 等价取每组首条）
                var workOrderAssignments = (from wca in _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                                            join wo in _DbContext.WorkOrder.AsNoTracking() on wca.WorkOrderId equals wo.WorkOrderId
                                            where wo.WorkOrderStatus == WorkOrderStatus.InProcess.ToInt32()
                                                  && wca.RcdStatus == RcdStatus.Active.ToInt32()
                                                  && workCenterIds.Contains(wca.WorkCenterId)
                                            select new { wca, wo }).ToList();

                var asmtByWorkCenter = workOrderAssignments
                    .GroupBy(x => x.wca.WorkCenterId)
                    .ToDictionary(g => g.Key, g => g.First());

                var woIdsNeedingTrans = asmtByWorkCenter.Values.Select(x => x.wca.WorkOrderId).Distinct().ToList();
                Dictionary<int, WorkOrderTransRcd>? transFirstByWo = null;
                if (woIdsNeedingTrans.Count > 0)
                {
                    var transRows = _DbContext.WorkOrderTransRcd.AsNoTracking()
                        .Where(a => woIdsNeedingTrans.Contains(a.WorkOrderId) && a.WorkOrderStatus == WorkOrderStatus.InProcess.ToInt32())
                        .OrderBy(a => a.OpDateTime)
                        .ToList();
                    transFirstByWo = transRows
                        .GroupBy(a => a.WorkOrderId)
                        .ToDictionary(g => g.Key, g => g.First());
                }

                // 获取WorkUnitList
                var workUnitList = _DbContext.WorkUnit.AsNoTracking().Where(a => workCenterIds.Contains(a.WorkCenterId)).ToList();

                var workUnitByWorkCenterId = workUnitList
                    .GroupBy(w => w.WorkCenterId)
                    .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.WorkUnitCode).First());

                // 获取WorkUnit下的EqList
                var workUnitIds = workUnitList.Select(a => a.WorkUnitId).ToList();
                var eqUnitAsgmtList = workUnitIds.Count == 0
                    ? new List<EqUnitAsgmt>()
                    : _DbContext.EqUnitAsgmt.AsNoTracking().Include(a => a.Eq).Where(a => workUnitIds.Contains(a.WorkUnitId)).ToList();
                var hostEqByWorkUnitId = eqUnitAsgmtList
                    .Where(a => a.IsHost == true)
                    .GroupBy(a => a.WorkUnitId)
                    .ToDictionary(g => g.Key, g => g.First());

                // 获取EqImageList
                var eqIds = eqUnitAsgmtList.Select(a => a.EqId).Distinct().ToList();
                var eqImageList = eqIds.Count == 0 ? new List<Attachment>() : _DbContext.Attachment.AsNoTracking()
                    .Where(a => a.SourceType == "Eq" && eqIds.Contains(a.SourceId))
                    .ToList();
                var imageByEqId = eqImageList.GroupBy(a => a.SourceId).ToDictionary(g => g.Key, g => g.First());

                // 获取EqStatusConcatList
                var statsStart = currentDate.AddDays(-1);
                var eqStatusConcatList = eqIds.Count == 0 ? new List<EqStatusConcat>() : _DbContext.EqStatusConcat.AsNoTracking()
                    .Where(a => a.StatsDate >= statsStart && a.StatsDate <= currentDate && eqIds.Contains(a.EqId))
                    .ToList();
                var concatByEqId = eqStatusConcatList.GroupBy(a => a.EqId).ToDictionary(g => g.Key, g => g.ToList());

                // 获取eqParamList
                var digitalEntityIds = eqUnitAsgmtList.Select(a => a.Eq.DigitalEntityId).Distinct().ToList();
                var eqParamList = _DbContext.DigitalEntityParamItem.AsNoTracking().Include(a => a.Param).Where(a => digitalEntityIds.Contains(a.DigitalEntityId)).ToList();

                var paramByEntityAndCode = eqParamList
                    .Where(a => a.Param != null)
                    .GroupBy(a => (a.DigitalEntityId, a.Param.ParamCode))
                    .ToDictionary(g => g.Key, g => g.First());

                // 告警类参数点位：该区域涉及的全部设备一次性查出
                Dictionary<int, List<(int TagId, string DigitalEntityParamClassCode)>>? alarmRowsByEqId = null;
                if (eqIds.Count > 0 && digitalEntityIds.Count > 0)
                {
                    const int AlarmParamTypeId = 40000000;
                    var alarmRows = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                     join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                     join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                     join e in _DbContext.DigitalEntityParamClass.AsNoTracking() on b.DigitalEntityParamClassId equals e.DigitalEntityParamClassId
                                     where eqIds.Contains(d.EqId) && b.DigitalEntityParamTypeId == AlarmParamTypeId
                                     select new { d.EqId, a.TagId, e.DigitalEntityParamClassCode }).ToList();
                    alarmRowsByEqId = alarmRows
                        .GroupBy(x => x.EqId)
                        .ToDictionary(g => g.Key, g => g.Select(x => (x.TagId, x.DigitalEntityParamClassCode)).ToList());
                }

                // 获取该WorkCenter下最后一个WorkUnit下主机（根据WorkUnitCode排序）
                foreach (var item in query)
                {
                    var workCenterDetail = new WorkCenterSummaryDto();
                    workCenterDetail.WorkCenterId = item.WorkCenterId;
                    workCenterDetail.AreaId = item.AreaId;
                    workCenterDetail.WorkCenterType = item.WorkCenterType;
                    workCenterDetail.WorkCenterCode = item.WorkCenterCode;
                    workCenterDetail.WorkCenterName = item.WorkCenterName;
                    workCenterDetail.Memo = item.Memo;
                    workCenterDetail.WorkCenterImage = "";
                    workCenterDetail.WorkCenterStatus = EquipmentStatus.Offline.ToInt32();
                    workCenterDetail.HasFault = false;
                    workCenterDetail.HasAlarm = false;
                    workCenterDetail.HasNotification = false;
                    workCenterDetail.CycleCount = 0;
                    workCenterDetail.Qty = 0;
                    workCenterDetail.CalcQty = 0;
                    workCenterDetail.CpltQty = 0;
                    workCenterDetail.Ct = 0;
                    workCenterDetail.Oee = 0;
                    workCenterDetail.YesterdayOee = 0;

                    workUnitByWorkCenterId.TryGetValue(item.WorkCenterId, out var workUnit);
                    if (workUnit != null)
                    {
                        hostEqByWorkUnitId.TryGetValue(workUnit.WorkUnitId, out var eqUnit);
                        if (eqUnit != null)
                        {
                            // 获取图片
                            if (imageByEqId.TryGetValue(eqUnit.Eq.EqId, out var attachment))
                                workCenterDetail.WorkCenterImage = attachment.ServerPath;

                            // 获取状态
                            paramByEntityAndCode.TryGetValue((eqUnit.Eq.DigitalEntityId, "EquipmentStatus"), out var eqStatusTag);
                            if (eqStatusTag != null)
                            {
                                if (newestTagById != null && newestTagById.TryGetValue(eqStatusTag.TagId, out var statusTagResult))
                                {
                                    if (statusTagResult.RealtimeValue != "")
                                        workCenterDetail.WorkCenterStatus = Convert.ToInt32(statusTagResult.RealtimeValue);
                                }

                                // 设备状态历史
                                List<EqStatusConcatDto>? statusConcatListForDto = null;
                                if (concatByEqId.TryGetValue(eqUnit.Eq.EqId, out var ecsRows))
                                    statusConcatListForDto = ecsRows.Where(a => a.StatsDate == currentDate).Select(a => new EqStatusConcatDto { Id = a.Id, EqId = a.EqId, StatsDate = a.StatsDate, EqRunningStatus = a.EqRunningStatus, PeriodBeginDt = a.PeriodBeginDt, PeriodEndDt = a.PeriodEndDt }).ToList();
                                else
                                    statusConcatListForDto = new List<EqStatusConcatDto>();
                                workCenterDetail.EqStatusConcat = statusConcatListForDto;
                            }

                            // 获取当前设备对应工单的产量
                            paramByEntityAndCode.TryGetValue((eqUnit.Eq.DigitalEntityId, "CycleCount"), out var eqOutputTag);

                            // 获取正在执行工单对应的生产中心（已批量预加载）
                            if (asmtByWorkCenter.TryGetValue(item.WorkCenterId, out var asmtRow))
                            {
                                var workOrderCenterAsgmt = asmtRow.wca;
                                var currentWorkOrder = asmtRow.wo;

                                workCenterDetail.WorkOrderNo = currentWorkOrder.WorkOrderNo;
                                workCenterDetail.Qty = currentWorkOrder.Qty;

                                WorkOrderTransRcd? workOrderTransRcd = null;
                                transFirstByWo?.TryGetValue(workOrderCenterAsgmt.WorkOrderId, out workOrderTransRcd);
                                if (workOrderTransRcd != null)
                                {
                                    var start = workOrderTransRcd.OpDateTime.ToUniversalTime();
                                    var end = currentDateTime.ToUniversalTime();

                                    if (eqOutputTag != null)
                                    {
                                        // 直接使用sql语句查询，直接计算出与上一条记录的差值
                                        var sql = @"select
                                                    ""timestamp"",
                                                    tagid,
                                                    tagvalue, 
                                                    lag(tagvalue) over (partition by tagid order by ""timestamp"") as pretagvalue
                                                from ts_tag_orig
                                                where tagid = {0}
                                                and tagvalue <> '0'
                                                and ""timestamp"" > {1}
                                                and ""timestamp"" < {2}
                                                order by ""timestamp""";

                                        // 查询结果集
                                        var dataResults = _DbContext.Database.SqlQueryRaw<tagValueDto>(sql, eqOutputTag.TagId, start, end).ToList();
                                        if (dataResults != null && dataResults.Count > 0)
                                        {
                                            decimal outputValue = 0;
                                            foreach (var dataResult in dataResults)
                                            {
                                                if (dataResult.pretagvalue == null)
                                                    continue;

                                                if (dataResult.pretagvalue != null && Convert.ToInt32(dataResult.tagvalue) - Convert.ToInt32(dataResult.pretagvalue) <= 0)
                                                    continue;

                                                outputValue += (Convert.ToInt32(dataResult.tagvalue) - Convert.ToInt32(dataResult.pretagvalue));
                                            }

                                            // 理论产量
                                            workCenterDetail.CalcQty = outputValue;
                                        }
                                    }
                                }
                            }

                            // 理论周期Ct，取理论合模时间
                            paramByEntityAndCode.TryGetValue((eqUnit.Eq.DigitalEntityId, "CycleTime"), out var eqCycleTimeTag);
                            if (newestTagById != null)
                            {
                                if (eqCycleTimeTag != null && newestTagById.TryGetValue(eqCycleTimeTag.TagId, out var ctRtResult) && ctRtResult.RealtimeValue != "")
                                    workCenterDetail.Ct = Convert.ToDecimal(ctRtResult.RealtimeValue);

                                if (eqOutputTag != null && newestTagById.TryGetValue(eqOutputTag.TagId, out var ccRtResult) && ccRtResult.RealtimeValue != "")
                                    workCenterDetail.CycleCount = Convert.ToDecimal(ccRtResult.RealtimeValue);
                            }

                            // 计算OEE
                            if (!concatByEqId.TryGetValue(eqUnit.Eq.EqId, out var statusRowsForEq))
                                statusRowsForEq = new List<EqStatusConcat>();

                            // 计算今日OEE
                            double currentOee = 0;
                            var cStatusResults = statusRowsForEq.Where(a => a.StatsDate == currentDate).ToList();
                            double cIdlingDuration = 0;
                            double cRunningDuration = 0;
                            double cFailedDuration = 0;
                            foreach (var cStatusResult in cStatusResults)
                            {
                                if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                                {
                                    var idlingSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                    cIdlingDuration += idlingSpan.TotalSeconds;
                                }
                                else if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                                {
                                    var runningSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                    cRunningDuration += runningSpan.TotalSeconds;
                                }
                                else if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                                {
                                    var failedSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                    cFailedDuration += failedSpan.TotalSeconds;
                                }
                            }

                            if ((cIdlingDuration + cRunningDuration + cFailedDuration) > 0)
                            {
                                currentOee = cRunningDuration / (cIdlingDuration + cRunningDuration + cFailedDuration);
                            }

                            workCenterDetail.Oee = currentOee;

                            // 计算昨日OEE
                            double yesterdayOee = 0;
                            var yStatusResults = statusRowsForEq.Where(a => a.StatsDate == currentDate.AddDays(-1)).ToList();
                            double yIdlingDuration = 0;
                            double yRunningDuration = 0;
                            double yFailedDuration = 0;
                            foreach (var yStatusResult in yStatusResults)
                            {
                                if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                                {
                                    var idlingSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                    yIdlingDuration += idlingSpan.TotalSeconds;
                                }
                                else if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                                {
                                    var runningSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                    yRunningDuration += runningSpan.TotalSeconds;
                                }
                                else if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                                {
                                    var failedSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                    yFailedDuration += failedSpan.TotalSeconds;
                                }
                            }

                            if ((yIdlingDuration + yRunningDuration + yFailedDuration) > 0)
                            {
                                yesterdayOee = yRunningDuration / (yIdlingDuration + yRunningDuration + yFailedDuration);
                            }

                            workCenterDetail.YesterdayOee = yesterdayOee;

                            // 获取报警信息（批量查询结果字典）
                            if (alarmRowsByEqId != null && alarmRowsByEqId.TryGetValue(eqUnit.Eq.EqId, out var alarmParamRowsForEq) && alarmParamRowsForEq.Count > 0 && newestTagById != null)
                            {
                                foreach (var ap in alarmParamRowsForEq)
                                {
                                    if (!newestTagById.TryGetValue(ap.TagId, out var tagDv) || tagDv == null || tagDv.RealtimeValue == "0")
                                        continue;

                                    var classCode = ap.DigitalEntityParamClassCode;
                                    if (classCode == "Fault")
                                        workCenterDetail.HasFault = true;
                                    else if (classCode == "Alarm")
                                        workCenterDetail.HasAlarm = true;
                                    else if (classCode == "Notification")
                                        workCenterDetail.HasNotification = true;
                                }
                            }
                        }
                    }

                    workCenterDetails.Add(workCenterDetail);
                }

                return workCenterDetails;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<WorkCenterSummaryDto> GetWCSummaryByAreaId(int areaId)
        {
            try
            {
                var currentDate = DateOnly.FromDateTime(DateTime.Now.ToLocalTime());

                List<WorkCenterSummaryDto> workCenterDetails = new List<WorkCenterSummaryDto>();

                // 根据AreaId获取WorkCenter的列表
                var query = (from a in _DbContext.WorkCenter.AsNoTracking()
                             where a.AreaId == areaId
                             select new
                             {
                                 a.WorkCenterId,
                                 a.AreaId,
                                 a.WorkCenterType,
                                 a.WorkCenterCode,
                                 a.WorkCenterName,
                                 a.Memo
                             }).ToList();

                if (query.Count == 0)
                    return workCenterDetails;

                var newestTagList = IIoT.DataPool.Instance.NewestTagList;
                Dictionary<int, TagDto>? newestTagById = null;
                if (newestTagList != null)
                {
                    newestTagById = newestTagList
                        .GroupBy(a => a.TagId)
                        .ToDictionary(g => g.Key, g => g.First());
                }

                var workCenterIds = query.Select(a => a.WorkCenterId).ToList();

                // 获取WorkUnitList
                var workUnitList = _DbContext.WorkUnit.AsNoTracking().Where(a => workCenterIds.Contains(a.WorkCenterId)).ToList();

                var workUnitByWorkCenterId = workUnitList
                    .GroupBy(w => w.WorkCenterId)
                    .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.WorkUnitCode).First());

                // 各中心最新 WorkUnit 下的主机设备
                var latestWorkUnitIds = workUnitByWorkCenterId.Values.Select(w => w.WorkUnitId).ToList();
                var eqUnitAsgmtList = latestWorkUnitIds.Count == 0
                    ? new List<EqUnitAsgmt>()
                    : _DbContext.EqUnitAsgmt.AsNoTracking()
                        .Include(a => a.Eq)
                        .Where(a => latestWorkUnitIds.Contains(a.WorkUnitId) && a.IsHost)
                        .ToList();
                var hostEqByWorkUnitId = eqUnitAsgmtList
                    .GroupBy(a => a.WorkUnitId)
                    .ToDictionary(g => g.Key, g => g.First());

                var eqIds = eqUnitAsgmtList.Select(a => a.EqId).Distinct().ToList();

                var workShifts = _DbContext.WorkShift.AsNoTracking().ToList();
                var hhrAggByEqId = eqIds.Count == 0
                    ? new Dictionary<int, List<EqHhrAgg>>()
                    : _DbContext.EqHhrAgg.AsNoTracking()
                        .Where(a => eqIds.Contains(a.EqId) && a.StatsDate == currentDate)
                        .ToList()
                        .GroupBy(a => a.EqId)
                        .ToDictionary(g => g.Key, g => g.ToList());

                // 获取EqImageList
                var eqImageList = eqIds.Count == 0 ? new List<Attachment>() : _DbContext.Attachment.AsNoTracking()
                    .Where(a => a.SourceType == "Eq" && eqIds.Contains(a.SourceId))
                    .ToList();
                var imageByEqId = eqImageList.GroupBy(a => a.SourceId).ToDictionary(g => g.Key, g => g.First());

                // 获取EqStatusConcatList
                var statsStart = currentDate.AddDays(-1);
                var eqStatusConcatList = eqIds.Count == 0 ? new List<EqStatusConcat>() : _DbContext.EqStatusConcat.AsNoTracking()
                    .Where(a => a.StatsDate >= statsStart && a.StatsDate <= currentDate && eqIds.Contains(a.EqId))
                    .ToList();
                var concatByEqId = eqStatusConcatList.GroupBy(a => a.EqId).ToDictionary(g => g.Key, g => g.ToList());

                // 获取eqParamList
                var digitalEntityIds = eqUnitAsgmtList.Select(a => a.Eq.DigitalEntityId).Distinct().ToList();
                var eqParamList = _DbContext.DigitalEntityParamItem.AsNoTracking().Include(a => a.Param).Where(a => digitalEntityIds.Contains(a.DigitalEntityId)).ToList();

                var paramByEntityAndCode = eqParamList
                    .Where(a => a.Param != null)
                    .GroupBy(a => (a.DigitalEntityId, a.Param.ParamCode))
                    .ToDictionary(g => g.Key, g => g.First());

                // 告警类参数点位：该区域涉及的全部设备一次性查出
                Dictionary<int, List<(int TagId, string DigitalEntityParamClassCode)>>? alarmRowsByEqId = null;
                if (eqIds.Count > 0 && digitalEntityIds.Count > 0)
                {
                    const int AlarmParamTypeId = 40000000;
                    var alarmRows = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                     join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                     join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                     join e in _DbContext.DigitalEntityParamClass.AsNoTracking() on b.DigitalEntityParamClassId equals e.DigitalEntityParamClassId
                                     where eqIds.Contains(d.EqId) && b.DigitalEntityParamTypeId == AlarmParamTypeId
                                     select new { d.EqId, a.TagId, e.DigitalEntityParamClassCode }).ToList();
                    alarmRowsByEqId = alarmRows
                        .GroupBy(x => x.EqId)
                        .ToDictionary(g => g.Key, g => g.Select(x => (x.TagId, x.DigitalEntityParamClassCode)).ToList());
                }

                // 获取该WorkCenter下最后一个WorkUnit下主机（根据WorkUnitCode排序）
                foreach (var item in query)
                {
                    var workCenterDetail = new WorkCenterSummaryDto();
                    workCenterDetail.WorkCenterId = item.WorkCenterId;
                    workCenterDetail.AreaId = item.AreaId;
                    workCenterDetail.WorkCenterType = item.WorkCenterType;
                    workCenterDetail.WorkCenterCode = item.WorkCenterCode;
                    workCenterDetail.WorkCenterName = item.WorkCenterName;
                    workCenterDetail.Memo = item.Memo;
                    workCenterDetail.WorkCenterImage = "";
                    workCenterDetail.WorkCenterStatus = EquipmentStatus.Offline.ToInt32();
                    workCenterDetail.HasFault = false;
                    workCenterDetail.HasAlarm = false;
                    workCenterDetail.HasNotification = false;
                    workCenterDetail.CycleCount = 0;
                    workCenterDetail.Qty = 0;
                    workCenterDetail.CalcQty = 0;
                    workCenterDetail.CpltQty = 0;
                    workCenterDetail.Ct = 0;
                    workCenterDetail.Oee = 0;
                    workCenterDetail.YesterdayOee = 0;

                    workUnitByWorkCenterId.TryGetValue(item.WorkCenterId, out var workUnit);
                    if (workUnit != null)
                    {
                        hostEqByWorkUnitId.TryGetValue(workUnit.WorkUnitId, out var eqUnit);
                        if (eqUnit != null)
                        {
                            // 获取图片
                            if (imageByEqId.TryGetValue(eqUnit.Eq.EqId, out var attachment))
                                workCenterDetail.WorkCenterImage = attachment.ServerPath;

                            // 获取状态
                            paramByEntityAndCode.TryGetValue((eqUnit.Eq.DigitalEntityId, "EquipmentStatus"), out var eqStatusTag);
                            if (eqStatusTag != null)
                            {
                                if (newestTagById != null && newestTagById.TryGetValue(eqStatusTag.TagId, out var statusTagResult))
                                {
                                    if (statusTagResult.RealtimeValue != "")
                                        workCenterDetail.WorkCenterStatus = Convert.ToInt32(statusTagResult.RealtimeValue);
                                }

                                // 设备状态历史
                                List<EqStatusConcatDto>? statusConcatListForDto = null;
                                if (concatByEqId.TryGetValue(eqUnit.Eq.EqId, out var ecsRows))
                                    statusConcatListForDto = ecsRows.Where(a => a.StatsDate == currentDate).Select(a => new EqStatusConcatDto { Id = a.Id, EqId = a.EqId, StatsDate = a.StatsDate, EqRunningStatus = a.EqRunningStatus, PeriodBeginDt = a.PeriodBeginDt, PeriodEndDt = a.PeriodEndDt }).ToList();
                                else
                                    statusConcatListForDto = new List<EqStatusConcatDto>();
                                workCenterDetail.EqStatusConcat = statusConcatListForDto;
                            }

                            // 班次产量：当日 EqHhrAgg 按班次时间窗汇总
                            paramByEntityAndCode.TryGetValue((eqUnit.Eq.DigitalEntityId, "CycleCount"), out var eqOutputTag);

                            hhrAggByEqId.TryGetValue(eqUnit.Eq.EqId, out var aggRows);
                            workCenterDetail.CalcQty = SumEqHhrAggOutputByShifts(aggRows, workShifts, currentDate);

                            // 理论周期Ct，取理论合模时间
                            paramByEntityAndCode.TryGetValue((eqUnit.Eq.DigitalEntityId, "CycleTime"), out var eqCycleTimeTag);
                            if (newestTagById != null)
                            {
                                if (eqCycleTimeTag != null && newestTagById.TryGetValue(eqCycleTimeTag.TagId, out var ctRtResult) && ctRtResult.RealtimeValue != "")
                                    workCenterDetail.Ct = Convert.ToDecimal(ctRtResult.RealtimeValue);

                                if (eqOutputTag != null && newestTagById.TryGetValue(eqOutputTag.TagId, out var ccRtResult) && ccRtResult.RealtimeValue != "")
                                    workCenterDetail.CycleCount = Convert.ToDecimal(ccRtResult.RealtimeValue);
                            }

                            // 计算OEE
                            if (!concatByEqId.TryGetValue(eqUnit.Eq.EqId, out var statusRowsForEq))
                                statusRowsForEq = new List<EqStatusConcat>();

                            // 计算今日OEE
                            double currentOee = 0;
                            var cStatusResults = statusRowsForEq.Where(a => a.StatsDate == currentDate).ToList();
                            double cIdlingDuration = 0;
                            double cRunningDuration = 0;
                            double cFailedDuration = 0;
                            foreach (var cStatusResult in cStatusResults)
                            {
                                if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                                {
                                    var idlingSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                    cIdlingDuration += idlingSpan.TotalSeconds;
                                }
                                else if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                                {
                                    var runningSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                    cRunningDuration += runningSpan.TotalSeconds;
                                }
                                else if (cStatusResult.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                                {
                                    var failedSpan = cStatusResult.PeriodEndDt - cStatusResult.PeriodBeginDt;
                                    cFailedDuration += failedSpan.TotalSeconds;
                                }
                            }

                            if ((cIdlingDuration + cRunningDuration + cFailedDuration) > 0)
                            {
                                currentOee = cRunningDuration / (cIdlingDuration + cRunningDuration + cFailedDuration);
                            }

                            workCenterDetail.Oee = currentOee;

                            // 计算昨日OEE
                            double yesterdayOee = 0;
                            var yStatusResults = statusRowsForEq.Where(a => a.StatsDate == currentDate.AddDays(-1)).ToList();
                            double yIdlingDuration = 0;
                            double yRunningDuration = 0;
                            double yFailedDuration = 0;
                            foreach (var yStatusResult in yStatusResults)
                            {
                                if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                                {
                                    var idlingSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                    yIdlingDuration += idlingSpan.TotalSeconds;
                                }
                                else if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                                {
                                    var runningSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                    yRunningDuration += runningSpan.TotalSeconds;
                                }
                                else if (yStatusResult.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                                {
                                    var failedSpan = yStatusResult.PeriodEndDt - yStatusResult.PeriodBeginDt;
                                    yFailedDuration += failedSpan.TotalSeconds;
                                }
                            }

                            if ((yIdlingDuration + yRunningDuration + yFailedDuration) > 0)
                            {
                                yesterdayOee = yRunningDuration / (yIdlingDuration + yRunningDuration + yFailedDuration);
                            }

                            workCenterDetail.YesterdayOee = yesterdayOee;

                            // 获取报警信息（批量查询结果字典）
                            if (alarmRowsByEqId != null && alarmRowsByEqId.TryGetValue(eqUnit.Eq.EqId, out var alarmParamRowsForEq) && alarmParamRowsForEq.Count > 0 && newestTagById != null)
                            {
                                foreach (var ap in alarmParamRowsForEq)
                                {
                                    if (!newestTagById.TryGetValue(ap.TagId, out var tagDv) || tagDv == null || tagDv.RealtimeValue == "0")
                                        continue;

                                    var classCode = ap.DigitalEntityParamClassCode;
                                    if (classCode == "Fault")
                                        workCenterDetail.HasFault = true;
                                    else if (classCode == "Alarm")
                                        workCenterDetail.HasAlarm = true;
                                    else if (classCode == "Notification")
                                        workCenterDetail.HasNotification = true;
                                }
                            }
                        }
                    }

                    workCenterDetails.Add(workCenterDetail);
                }

                return workCenterDetails;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// 按班次时间窗汇总设备当日 EqHhrAgg 产量；无班次配置时汇总自然日全量。
        /// </summary>
        private static decimal SumEqHhrAggOutputByShifts(
            List<EqHhrAgg>? aggRows,
            List<WorkShift> workShifts,
            DateOnly statsDate)
        {
            if (aggRows == null || aggRows.Count == 0)
                return 0;

            if (workShifts.Count == 0)
                return aggRows.Sum(a => a.OutputValue);

            decimal qty = 0;
            foreach (var workShift in workShifts)
            {
                DateTime begin;
                DateTime end;
                if (workShift.IsCrossDay == 1)
                {
                    begin = statsDate.ToDateTime(workShift.StartTime);
                    end = statsDate.AddDays(1).ToDateTime(workShift.EndTime);
                }
                else
                {
                    begin = statsDate.ToDateTime(workShift.StartTime);
                    end = statsDate.ToDateTime(workShift.EndTime);
                }

                foreach (var row in aggRows)
                {
                    if (row.StatsDateTime >= begin && row.StatsDateTime < end)
                        qty += row.OutputValue;
                }
            }

            return qty;
        }

        private class tagValueDto
        {
            /// <summary>
            /// 时间戳
            /// </summary>
            public DateTime timestamp { get; set; }

            /// <summary>
            /// 标记Id
            /// </summary>
            public int tagid { get; set; }

            /// <summary>
            /// 标记值
            /// </summary>
            public string tagvalue { get; set; }

            /// <summary>
            /// 与上一个值的差值
            /// </summary>
            public string pretagvalue { get; set; }
        }

        #endregion

        #region WorkUnit

        public int CreateWorkUnit(WorkUnitDto entity)
        {
            try
            {
                if (_DbContext.WorkUnit.Any(m => m.WorkUnitCode == entity.WorkUnitCode))
                    throw new BusinessException("生产单元编码重复，请检查");

                var WorkCenter = _DbContext.WorkCenter.Find(entity.WorkCenterId);
                if (WorkCenter == null)
                    throw new BusinessException("生产中心不存在，请检查");

                // 判断是否是单单元生产中心，如果是单单元，则只能创建一个生产单元
                if (WorkCenter.WorkCenterType == Core.WorkCenterType.Single.ToInt32())
                {
                    if (_DbContext.WorkUnit.Any(a => a.WorkCenterId == entity.WorkCenterId))
                        throw new BusinessException("单单元生产中心下只能创建一个生产单元，请勿重复创建");
                }

                var model = new WorkUnit()
                {
                    WorkUnitId = 0,
                    WorkCenterId = entity.WorkCenterId,
                    WorkUnitCode = entity.WorkUnitCode,
                    WorkUnitName = entity.WorkUnitName,
                    Memo = entity.Memo ?? "",
                };

                _DbContext.WorkUnit.Add(model);
                _DbContext.SaveChanges();

                return model.WorkUnitId;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateWorkUnit(WorkUnitDto entity)
        {
            try
            {
                var model = _DbContext.WorkUnit.Find(entity.WorkUnitId);
                if (model == null)
                    throw new BusinessException("生产单元不存在，请检查");

                if (_DbContext.WorkUnit.Any(m => m.WorkUnitCode == entity.WorkUnitCode && m.WorkUnitId != entity.WorkUnitId))
                    throw new BusinessException("生产单元编码重复，请检查");

                var WorkCenter = _DbContext.WorkCenter.Find(entity.WorkCenterId);
                if (WorkCenter == null)
                    throw new BusinessException("生产中心不存在，请检查");

                // 判断是否是单单元生产中心，如果是单单元，则只能创建一个生产单元
                if (WorkCenter.WorkCenterType == Core.WorkCenterType.Single.ToInt32() && model.WorkCenterId != entity.WorkCenterId)
                {
                    if (_DbContext.WorkUnit.Any(a => a.WorkCenterId == entity.WorkCenterId))
                        throw new BusinessException("单单元生产中心下只能创建一个生产单元，请勿重复创建");
                }

                model.WorkCenterId = entity.WorkCenterId;
                model.WorkUnitCode = entity.WorkUnitCode;
                model.WorkUnitName = entity.WorkUnitName;
                model.Memo = entity.Memo;

                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DeleteWorkUnitById(int id)
        {
            try
            {
                var model = _DbContext.WorkUnit.Find(id);
                if (model == null)
                    throw new BusinessException("生产单元不存在，请检查");

                if (_DbContext.EqUnitAsgmt.Any(a => a.WorkUnitId == id))
                    throw new BusinessException("生产单元下存在关联设备，不允许删除");

                _DbContext.WorkUnit.Remove(model);
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public WorkUnitDto GetWorkUnitById(int id)
        {
            try
            {
                var query = from a in _DbContext.WorkUnit.AsNoTracking()
                            join b in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals b.WorkCenterId
                            where a.WorkUnitId == id
                            select new WorkUnitDto
                            {
                                WorkUnitId = a.WorkUnitId,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterName = b.WorkCenterName,
                                WorkUnitCode = a.WorkUnitCode,
                                WorkUnitName = a.WorkUnitName,
                                Memo = a.Memo
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("生产单元不存在，请检查");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<WorkUnitDto> GetWorkUnitList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkUnit.AsNoTracking()
                            join b in _DbContext.WorkCenter.AsNoTracking() on a.WorkCenterId equals b.WorkCenterId
                            select new WorkUnitDto
                            {
                                WorkUnitId = a.WorkUnitId,
                                WorkCenterId = a.WorkCenterId,
                                WorkCenterName = b.WorkCenterName,
                                WorkUnitCode = a.WorkUnitCode,
                                WorkUnitName = a.WorkUnitName,
                                Memo = a.Memo
                            };

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void CreateWorkUnitEq(EqDto entity, int workUnitId, bool isHost)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断设备分类是否存在
                    var eqClass = _DbContext.EqClass.Find(entity.EqClassId);
                    if (eqClass == null)
                        throw new BusinessException("选择的设备分类不存在，请检查");

                    // 判断 WorkUnit 是否存在
                    var workUnit = _DbContext.WorkUnit.Find(workUnitId);
                    if (workUnit == null)
                        throw new BusinessException("选择的生产单元不存在，请检查");

                    // 判断该生产单元下是否已存在主机
                    if (isHost)
                    {
                        if (_DbContext.EqUnitAsgmt.Any(a => a.WorkUnitId == workUnitId && a.IsHost == true))
                            throw new BusinessException("选择的生产单元已存在主机，请检查");
                    }

                    // 检查设备编码是否重复
                    if (_DbContext.Eq.Any(w => w.EqCode == entity.EqCode))
                        throw new BusinessException("设备编码重复，请检查");

                    // 先创建 DigitalEntity
                    var digitalEntity = new DigitalEntity()
                    {
                        DigitalEntityId = 0,
                        DigitalEntityTypeId = entity.DigitalEntityTypeId,
                        IsEnable = entity.IsEnable,
                    };
                    _DbContext.DigitalEntity.Add(digitalEntity);
                    _DbContext.SaveChanges();

                    // 创建 Eq
                    var model = new Eq()
                    {
                        EqId = 0,
                        EqClassId = entity.EqClassId,
                        DigitalEntityId = digitalEntity.DigitalEntityId,
                        EqCode = entity.EqCode,
                        EqName = entity.EqName,
                        EqBrand = entity.EqBrand,
                        EqSpec = entity.EqSpec,
                        IsEnable = entity.IsEnable,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.Eq.Add(model);
                    _DbContext.SaveChanges();

                    // 创建 EqUnitAsgmt
                    var eqUnitAsgmt = new EqUnitAsgmt()
                    {
                        Id = 0,
                        EqId = model.EqId,
                        WorkUnitId = workUnitId,
                        IsHost = isHost
                    };
                    _DbContext.EqUnitAsgmt.Add(eqUnitAsgmt);
                    _DbContext.SaveChanges();

                    if (entity.EqImage != null && entity.EqImage.Count > 0)
                    {
                        foreach (var item in entity.EqImage)
                        {
                            if (!string.IsNullOrEmpty(item.ServerPath))
                            {
                                _DbContext.Attachment.Add(new Attachment()
                                {
                                    AttachmentId = 0,
                                    SourceType = "Eq",
                                    SourceId = model.EqId,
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
                throw;
            }
        }

        public void UpdateWorkUnitEq(EqDto entity, int workUnitId, bool isHost)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断设备是否存在
                    var model = _DbContext.Eq.FirstOrDefault(a => a.EqId == entity.EqId);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    // 判断设备分类是否存在
                    var eqClass = _DbContext.EqClass.Find(entity.EqClassId);
                    if (eqClass == null)
                        throw new BusinessException("选择的设备分类不存在，请检查");

                    // 判断 WorkUnit 是否存在
                    var workUnit = _DbContext.WorkUnit.Find(workUnitId);
                    if (workUnit == null)
                        throw new BusinessException("选择的生产单元不存在，请检查");

                    // 判断该生产单元下是否已存在主机
                    if (isHost)
                    {
                        if (_DbContext.EqUnitAsgmt.Any(a => a.WorkUnitId == workUnitId && a.IsHost == true && a.EqId != model.EqId))
                            throw new BusinessException("选择的生产单元已存在主机，请检查");
                    }

                    // 代码重复检查
                    if (_DbContext.Eq.Any(w => w.EqCode == entity.EqCode && w.EqId != entity.EqId))
                        throw new BusinessException("设备编码重复，请检查");

                    // 修改 Eq
                    model.EqClassId = entity.EqClassId;
                    model.EqCode = entity.EqCode;
                    model.EqName = entity.EqName;
                    model.EqBrand = entity.EqBrand;
                    model.EqSpec = entity.EqSpec;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    // 修改 EqUnitAsgmt
                    var eqUnitAsgmt = _DbContext.EqUnitAsgmt.FirstOrDefault(a => a.EqId == model.EqId);
                    if (eqUnitAsgmt != null)
                    {
                        eqUnitAsgmt.WorkUnitId = workUnitId;
                        eqUnitAsgmt.IsHost = isHost;
                        _DbContext.SaveChanges();
                    }

                    // 查询附件
                    var attachments = _DbContext.Attachment.Where(p => p.SourceType == "Eq" && p.SourceId == entity.EqId).ToList();

                    foreach (var itemOld in attachments)
                    {
                        if (!entity.EqImage.Any(m => m.FileName == itemOld.FileName))
                        {
                            _DbContext.Attachment.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.EqImage != null && entity.EqImage.Count > 0)
                    {
                        foreach (var item in entity.EqImage)
                        {
                            var image = attachments.FirstOrDefault(m => m.FileName == item.FileName);
                            if (image == null)
                            {
                                if (!string.IsNullOrEmpty(item.ServerPath))
                                {
                                    _DbContext.Attachment.Add(new Attachment()
                                    {
                                        AttachmentId = 0,
                                        SourceType = "Eq",
                                        SourceId = model.EqId,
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
                            else
                            {
                                image.ServerPath = item.ServerPath;
                                image.FileType = Path.GetExtension(item.ServerPath);
                                image.FileName = Path.GetFileNameWithoutExtension(item.ServerPath);
                                image.ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath);
                                image.UploadDateTime = DateTime.Now;
                                image.Memo = item.Memo;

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

        public List<EqDto> GetWorkUnitEqList(int workUnitId)
        {
            try
            {
                var query = from a in _DbContext.EqUnitAsgmt.AsNoTracking()
                            join b in _DbContext.Eq.AsNoTracking() on a.EqId equals b.EqId
                            join c in _DbContext.EqClass.AsNoTracking() on b.EqClassId equals c.EqClassId
                            join d in _DbContext.DigitalEntity.AsNoTracking() on b.DigitalEntityId equals d.DigitalEntityId
                            join e in _DbContext.DigitalEntityType.AsNoTracking() on d.DigitalEntityTypeId equals e.DigitalEntityTypeId
                            where a.WorkUnitId == workUnitId
                            select new EqDto
                            {
                                EqId = a.EqId,
                                EqClassId = b.EqClassId,
                                EqClassCode = c.EqClassCode,
                                EqClassName = c.EqClassName,
                                DigitalEntityId = b.DigitalEntityId,
                                DigitalEntityTypeId = d.DigitalEntityTypeId,
                                DigitalEntityTypeCode = e.DigitalEntityTypeCode,
                                DigitalEntityTypeName = e.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = e.DigitalEntityTypeIcon,
                                IsHost = a.IsHost,
                                EqCode = b.EqCode,
                                EqName = b.EqName,
                                EqSpec = b.EqSpec,
                                EqBrand = b.EqBrand,
                                IsEnable = b.IsEnable,
                                Memo = b.Memo,
                                EqImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                           where aa.SourceType == "Eq" && aa.SourceId == a.EqId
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


                return query.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void SaveUnitEqAsgmt(int workUnitId, List<EqDto> entities)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断 WorkUnit 是否存在
                    var workUnit = _DbContext.WorkUnit.Find(workUnitId);
                    if (workUnit == null)
                        throw new BusinessException("选择的生产单元不存在，请检查");

                    // 判断该生产单元下是否已存在主机
                    if (entities.Count(a => a.IsHost == true) > 1)
                        throw new BusinessException("选择的生产单元下只能指定一台主机，请检查");

                    // 找到这个 WorkUnit 下的对应的设备
                    var oldEqUnitAsgmts = _DbContext.EqUnitAsgmt.Include(a => a.Eq).Where(a => a.WorkUnitId == workUnitId).ToList();

                    //已旧明细为目标取得删除明细
                    foreach (var oldEqUnitAsgmt in oldEqUnitAsgmts)
                    {
                        if (!entities.Any(m => m.EqId == oldEqUnitAsgmt.EqId))
                        {
                            _DbContext.EqUnitAsgmt.Remove(oldEqUnitAsgmt);
                        }

                        _DbContext.SaveChanges();
                    }

                    foreach (var entity in entities)
                    {
                        var eqUnitAsgmt = _DbContext.EqUnitAsgmt.FirstOrDefault(a => a.EqId == entity.EqId && a.WorkUnitId == workUnitId);
                        if (eqUnitAsgmt == null)
                        {
                            // 创建 EqUnitAsgmt
                            _DbContext.EqUnitAsgmt.Add(new EqUnitAsgmt()
                            {
                                Id = 0,
                                EqId = entity.EqId,
                                WorkUnitId = workUnitId,
                                IsHost = entity.IsHost,
                            });
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            eqUnitAsgmt.WorkUnitId = workUnitId;
                            eqUnitAsgmt.IsHost = entity.IsHost;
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

        #region Eq

        public List<Core.EnumEntry<Core.EqFuncType, int>> GetEqFuncTypeList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.EqFuncType, int>();
            }
            catch
            {
                throw;
            }
        }

        public void CreateEq(EqDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断设备分类是否存在
                    var eqClass = _DbContext.EqClass.Find(entity.EqClassId);
                    if (eqClass == null)
                        throw new BusinessException("选择的设备分类不存在，请检查");

                    // 检查设备编码是否重复
                    if (_DbContext.Eq.Any(w => w.EqCode == entity.EqCode))
                        throw new BusinessException("设备编码重复，请检查");

                    // 先创建DigitalEntity
                    var digitalEntity = new DigitalEntity()
                    {
                        DigitalEntityId = 0,
                        DigitalEntityTypeId = entity.DigitalEntityTypeId,
                        IsEnable = entity.IsEnable,
                    };
                    _DbContext.DigitalEntity.Add(digitalEntity);
                    _DbContext.SaveChanges();

                    // 创建Eq
                    var model = new Eq()
                    {
                        EqId = 0,
                        EqClassId = entity.EqClassId,
                        DigitalEntityId = digitalEntity.DigitalEntityId,
                        EqCode = entity.EqCode,
                        EqName = entity.EqName,
                        EqBrand = entity.EqBrand,
                        EqSpec = entity.EqSpec,
                        IsEnable = entity.IsEnable,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.Eq.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.EqImage != null && entity.EqImage.Count > 0)
                    {
                        foreach (var item in entity.EqImage)
                        {
                            if (!string.IsNullOrEmpty(item.ServerPath))
                            {
                                _DbContext.Attachment.Add(new Attachment()
                                {
                                    AttachmentId = 0,
                                    SourceType = "Eq",
                                    SourceId = model.EqId,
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
                throw;
            }
        }

        public void UpdateEq(EqDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断设备是否存在
                    var model = _DbContext.Eq.FirstOrDefault(a => a.EqId == entity.EqId);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    // 判断设备分类是否存在
                    var eqClass = _DbContext.EqClass.Find(entity.EqClassId);
                    if (eqClass == null)
                        throw new BusinessException("选择的设备分类不存在，请检查");

                    // 代码重复检查
                    if (_DbContext.Eq.Any(w => w.EqCode == entity.EqCode && w.EqId != entity.EqId))
                        throw new BusinessException("设备编码重复，请检查");

                    // 修改Eq
                    model.EqClassId = entity.EqClassId;
                    model.EqCode = entity.EqCode;
                    model.EqName = entity.EqName;
                    model.EqBrand = entity.EqBrand;
                    model.EqSpec = entity.EqSpec;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    // 查询附件
                    var attachments = _DbContext.Attachment.Where(p => p.SourceType == "Eq" && p.SourceId == entity.EqId).ToList();

                    foreach (var itemOld in attachments)
                    {
                        if (!entity.EqImage.Any(m => m.FileName == itemOld.FileName))
                        {
                            _DbContext.Attachment.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.EqImage != null && entity.EqImage.Count > 0)
                    {
                        foreach (var item in entity.EqImage)
                        {
                            var image = attachments.FirstOrDefault(m => m.FileName == item.FileName);
                            if (image == null)
                            {
                                if (!string.IsNullOrEmpty(item.ServerPath))
                                {
                                    _DbContext.Attachment.Add(new Attachment()
                                    {
                                        AttachmentId = 0,
                                        SourceType = "Eq",
                                        SourceId = model.EqId,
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
                            else
                            {
                                image.ServerPath = item.ServerPath;
                                image.FileType = Path.GetExtension(item.ServerPath);
                                image.FileName = Path.GetFileNameWithoutExtension(item.ServerPath);
                                image.ServerFileName = Path.GetFileNameWithoutExtension(item.ServerPath);
                                image.UploadDateTime = DateTime.Now;
                                image.Memo = item.Memo;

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

        /// <summary>
        /// 删除 Eq
        /// </summary>
        /// <param name="eqId"></param>
        public void DeleteEq(int eqId)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    // 判断 Eq 是否存在
                    var eq = _DbContext.Eq.Find(eqId);
                    if (eq == null)
                        throw new BusinessException("设备不存在，请检查");

                    // 获取 Eq 对应的 DigitalEntity
                    var digitalEntityId = eq.DigitalEntityId;

                    // 删除 Eq 对应的附件（目前为图片）
                    _DbContext.Attachment.RemoveRange(_DbContext.Attachment.Where(a => a.SourceType == "Eq" && a.SourceId == eqId));
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的产量聚合
                    _DbContext.EqHhrAgg.RemoveRange(_DbContext.EqHhrAgg.Where(a => a.EqId == eqId));
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的状态聚合
                    _DbContext.EqStatusConcat.RemoveRange(_DbContext.EqStatusConcat.Where(a => a.EqId == eqId));
                    _DbContext.SaveChanges();

                    _DbContext.EqUnitAsgmt.RemoveRange(_DbContext.EqUnitAsgmt.Where(a => a.EqId == eqId));
                    _DbContext.SaveChanges();

                    // 删除 Eq
                    _DbContext.Eq.Remove(eq);
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的 DigitalEntity 的参数
                    _DbContext.DigitalEntityParamItem.RemoveRange(_DbContext.DigitalEntityParamItem.Where(a => a.DigitalEntityId == digitalEntityId));
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的 DigitalEntity 的属性
                    _DbContext.DigitalEntityPropItem.RemoveRange(_DbContext.DigitalEntityPropItem.Where(a => a.DigitalEntityId == digitalEntityId));
                    _DbContext.SaveChanges();

                    // 删除 Eq 对应的 DigitalEntity
                    _DbContext.DigitalEntity.RemoveRange(_DbContext.DigitalEntity.Where(a => a.DigitalEntityId == digitalEntityId));
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void EnableEq(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Eq.Find(id);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    var digitalEntity = _DbContext.DigitalEntity.Find(model.DigitalEntityId);
                    if (digitalEntity == null)
                        throw new BusinessException("设备不存在，请检查");

                    model.IsEnable = true;
                    _DbContext.SaveChanges();

                    digitalEntity.IsEnable = true;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void DisableEq(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.Eq.Find(id);
                    if (model == null)
                        throw new BusinessException("设备不存在，请检查");

                    var digitalEntity = _DbContext.DigitalEntity.Find(model.DigitalEntityId);
                    if (digitalEntity == null)
                        throw new BusinessException("设备不存在，请检查");

                    model.IsEnable = false;
                    _DbContext.SaveChanges();

                    digitalEntity.IsEnable = false;
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public EqDto GetEqById(int id)
        {
            try
            {
                var query = from a in _DbContext.Eq.AsNoTracking()
                            join b in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals b.EqClassId
                            join c in _DbContext.DigitalEntity.AsNoTracking() on a.DigitalEntityId equals c.DigitalEntityId
                            join d in _DbContext.DigitalEntityType.AsNoTracking() on c.DigitalEntityTypeId equals d.DigitalEntityTypeId
                            join e in _DbContext.EqUnitAsgmt.AsNoTracking() on a.EqId equals e.EqId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.WorkUnit.AsNoTracking() on es.WorkUnitId equals f.WorkUnitId into fTemp
                            from fs in fTemp.DefaultIfEmpty()
                            where a.EqId == id
                            select new EqDto
                            {
                                EqId = a.EqId,
                                EqClassId = a.EqClassId,
                                EqClassCode = b.EqClassCode,
                                EqClassName = b.EqClassName,
                                DigitalEntityId = a.DigitalEntityId,
                                DigitalEntityTypeId = c.DigitalEntityTypeId,
                                DigitalEntityTypeCode = d.DigitalEntityTypeCode,
                                DigitalEntityTypeName = d.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = d.DigitalEntityTypeIcon,
                                EqCode = a.EqCode,
                                EqName = a.EqName,
                                EqSpec = a.EqSpec,
                                EqBrand = a.EqBrand,
                                IsEnable = a.IsEnable,
                                Memo = a.Memo,
                                WorkUnitId = es == null ? 0 : es.WorkUnitId,
                                WorkUnitCode = es == null ? "" : fs.WorkUnitCode,
                                WorkUnitName = es == null ? "" : fs.WorkUnitName,
                                IsHost = es == null ? false : es.IsHost,
                                EqImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                           where aa.SourceType == "Eq" && aa.SourceId == a.EqId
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

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("设备不存在，请检查");
                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<EqDto> GetEqList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Eq.AsNoTracking()
                            join b in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals b.EqClassId
                            join c in _DbContext.DigitalEntity.AsNoTracking() on a.DigitalEntityId equals c.DigitalEntityId
                            join d in _DbContext.DigitalEntityType.AsNoTracking() on c.DigitalEntityTypeId equals d.DigitalEntityTypeId
                            join e in _DbContext.EqUnitAsgmt.AsNoTracking() on a.EqId equals e.EqId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.WorkUnit.AsNoTracking() on es.WorkUnitId equals f.WorkUnitId into fTemp
                            from fs in fTemp.DefaultIfEmpty()
                            select new EqDto
                            {
                                EqId = a.EqId,
                                EqClassId = a.EqClassId,
                                EqClassCode = b.EqClassCode,
                                EqClassName = b.EqClassName,
                                DigitalEntityId = a.DigitalEntityId,
                                DigitalEntityTypeId = c.DigitalEntityTypeId,
                                DigitalEntityTypeCode = d.DigitalEntityTypeCode,
                                DigitalEntityTypeName = d.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = d.DigitalEntityTypeIcon,
                                EqCode = a.EqCode,
                                EqName = a.EqName,
                                EqSpec = a.EqSpec,
                                EqBrand = a.EqBrand,
                                IsEnable = a.IsEnable,
                                Memo = a.Memo,
                                WorkUnitId = es == null ? 0 : es.WorkUnitId,
                                WorkUnitCode = fs == null ? "" : fs.WorkUnitCode,
                                WorkUnitName = fs == null ? "" : fs.WorkUnitName,
                                IsHost = es == null ? false : es.IsHost,
                                EqImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                           where aa.SourceType == "Eq" && aa.SourceId == a.EqId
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

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<EqDto> GetEqSummary(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.Eq.AsNoTracking()
                            join b in _DbContext.EqClass.AsNoTracking() on a.EqClassId equals b.EqClassId
                            join c in _DbContext.DigitalEntity.AsNoTracking() on a.DigitalEntityId equals c.DigitalEntityId
                            join d in _DbContext.DigitalEntityType.AsNoTracking() on c.DigitalEntityTypeId equals d.DigitalEntityTypeId
                            join e in _DbContext.EqUnitAsgmt.AsNoTracking() on a.EqId equals e.EqId into eTemp
                            from es in eTemp.DefaultIfEmpty()
                            join f in _DbContext.WorkUnit.AsNoTracking().Include(f => f.WorkCenter).Include(f => f.WorkCenter.Area) on es.WorkUnitId equals f.WorkUnitId into fTemp
                            from fs in fTemp.DefaultIfEmpty()
                            select new EqDto
                            {
                                EqId = a.EqId,
                                EqClassId = a.EqClassId,
                                EqClassCode = b.EqClassCode,
                                EqClassName = b.EqClassName,
                                DigitalEntityId = a.DigitalEntityId,
                                DigitalEntityTypeId = c.DigitalEntityTypeId,
                                DigitalEntityTypeCode = d.DigitalEntityTypeCode,
                                DigitalEntityTypeName = d.DigitalEntityTypeName,
                                DigitalEntityTypeIcon = d.DigitalEntityTypeIcon,
                                EqCode = a.EqCode,
                                EqName = a.EqName,
                                EqSpec = a.EqSpec,
                                EqBrand = a.EqBrand,
                                IsEnable = a.IsEnable,
                                Memo = a.Memo,
                                SiteId = es == null ? 0 : es.WorkUnit.WorkCenter.Area.SiteId,
                                WorkUnitId = es == null ? 0 : es.WorkUnitId,
                                WorkUnitCode = fs == null ? "" : fs.WorkUnitCode,
                                WorkUnitName = fs == null ? "" : fs.WorkUnitName,
                                IsHost = es == null ? false : es.IsHost,
                                EqImage = (from aa in _DbContext.Attachment.AsNoTracking()
                                           where aa.SourceType == "Eq" && aa.SourceId == a.EqId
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

                if (_httpContext.HttpContext.Request.Headers.Keys.Contains("Site"))
                {
                    var value = _httpContext.HttpContext.Request.Headers["Site"].ToString();
                    if (!string.IsNullOrEmpty(value))
                    {
                        int siteId = Convert.ToInt32(value);
                        query = query.Where(m => m.SiteId == siteId);
                    }
                }

                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #region EqParam

        public List<EqParamItemDto> GetEqParamRealTimeData(int eqId, int eqParamTypeId)
        {
            try
            {
                // 根据设备ID以及参数类型ID获取设备参数列表
                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  join e in _DbContext.DigitalEntityParamClass.AsNoTracking() on b.DigitalEntityParamClassId equals e.DigitalEntityParamClassId
                                  where d.EqId == eqId && b.DigitalEntityParamTypeId == eqParamTypeId
                                  select new
                                  {
                                      d.EqId,
                                      a.DigitalEntityId,
                                      e.DigitalEntityParamClassCode,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                // 存在性检查
                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                var paramItemsByParamId = paramItems.GroupBy(a => a.ParamId).Select(a => a.First()).ToList();
                var tagIds = paramItemsByParamId.Select(a => a.TagId).Distinct().ToList();

                var newestList = IIoT.DataPool.Instance.NewestTagList;
                Dictionary<int, TagDto>? newestByTagId = null;
                if (newestList != null)
                {
                    newestByTagId = newestList
                        .Where(a => tagIds.Contains(a.TagId))
                        .GroupBy(a => a.TagId)
                        .ToDictionary(g => g.Key, g => g.First());
                }

                List<EqParamItemDto> eqParamItems = new List<EqParamItemDto>();
                foreach (var paramItem in paramItemsByParamId)
                {
                    if (newestByTagId == null || !newestByTagId.TryGetValue(paramItem.TagId, out var paramTag))
                        continue;

                    eqParamItems.Add(new EqParamItemDto()
                    {
                        EqId = eqId,
                        ParamId = paramItem.ParamId,
                        ParamCode = paramItem.ParamCode,
                        ParamName = paramItem.ParamName,
                        ClassCode = paramItem.DigitalEntityParamClassCode,
                        TagId = paramItem.TagId,
                        TagName = "",
                        TagFullName = "",
                        TagValue = paramTag.RealtimeValue,
                        LastUpdateTime = paramTag.LastUpdateTime.ToLocalTime(),
                    });
                }

                return eqParamItems;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<EqParamItemDto> GetEqParamHistoricalData(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  where d.EqId == eqId && b.DigitalEntityParamTypeId == eqParamTypeId
                                  select new
                                  {
                                      d.EqId,
                                      a.DigitalEntityId,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                // 与原逻辑保持一致：同一 ParamId 仅取首个参数配置对应的 TagId。
                var paramItemsByParamId = paramItems
                    .GroupBy(a => a.ParamId)
                    .Select(a => a.First())
                    .ToList();
                var tagIds = paramItemsByParamId.Select(a => a.TagId).Distinct().ToList();

                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => a.timestamp >= beginDateTime && a.timestamp <= endDateTime && tagIds.Contains(a.tagid))
                    .OrderBy(a => a.timestamp)
                    .ToList();

                var resultsByTagId = results
                    .GroupBy(a => a.tagid)
                    .ToDictionary(a => a.Key, a => a.ToList());

                List<EqParamItemDto> eqParamItems = new List<EqParamItemDto>();
                foreach (var paramItem in paramItemsByParamId)
                {
                    if (!resultsByTagId.TryGetValue(paramItem.TagId, out var paramTags) || paramTags.Count <= 0)
                        continue;

                    foreach (var paramTag in paramTags)
                    {
                        eqParamItems.Add(new EqParamItemDto()
                        {
                            EqId = eqId,
                            ParamId = paramItem.ParamId,
                            ParamCode = paramItem.ParamCode,
                            ParamName = paramItem.ParamName,
                            TagId = paramItem.TagId,
                            TagName = "",
                            TagFullName = "",
                            TagValue = paramTag.tagvalue,
                            LastUpdateTime = paramTag.timestamp.ToLocalTime(),
                        });
                    }
                }

                return eqParamItems;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<EqParamItemDto> GetEqParamChangedData(int eqId, int paramId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var paramItem = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                 join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                 join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                 join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                 where d.EqId == eqId && a.ParamId == paramId
                                 select new
                                 {
                                     d.EqId,
                                     d.EqCode,
                                     d.EqName,
                                     a.DigitalEntityId,
                                     a.ParamId,
                                     c.ParamCode,
                                     c.ParamName,
                                     a.TagId
                                 }).FirstOrDefault();

                if (paramItem == null)
                    return null;

                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => a.tagid == paramItem.TagId && a.timestamp > beginDateTime && a.timestamp < endDateTime)
                    .OrderBy(a => a.timestamp)
                    .ToList();

                List<EqParamItemDto> eqParamItems = new List<EqParamItemDto>();
                var seenValues = new HashSet<string>();
                foreach (var result in results)
                {
                    if (!seenValues.Add(result.tagvalue))
                        continue;

                    eqParamItems.Add(new EqParamItemDto()
                    {
                        EqId = eqId,
                        EqCode = paramItem.EqCode,
                        EqName = paramItem.EqName,
                        ParamId = paramItem.ParamId,
                        ParamCode = paramItem.ParamCode,
                        ParamName = paramItem.ParamName,
                        TagId = paramItem.TagId,
                        TagName = "",
                        TagFullName = "",
                        TagValue = result.tagvalue,
                        LastUpdateTime = result.timestamp.ToLocalTime(),
                    });
                }

                return eqParamItems;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<TagValueDto> GetEqParamTimeSeriesData(int eqId, int paramId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var paramItem = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                 join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                 join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                 join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                 where d.EqId == eqId && a.ParamId == paramId
                                 select new
                                 {
                                     d.EqId,
                                     a.DigitalEntityId,
                                     a.ParamId,
                                     c.ParamCode,
                                     c.ParamName,
                                     a.TagId
                                 }).FirstOrDefault();

                if (paramItem == null)
                    return null;

                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                return _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => a.tagid == paramItem.TagId && a.timestamp >= beginDateTime && a.timestamp <= endDateTime)
                    .OrderBy(a => a.timestamp)
                    .Select(a => new TagValueDto
                    {
                        TagId = a.tagid,
                        TagValue = a.tagvalue,
                        Timestamp = a.timestamp.ToLocalTime(),
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<TagValueToCountDto> GetEqParamToCountData(int eqId, int eqParamTypeId, string targetParamValue, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var eqQuery = eqId == 0
                    ? _DbContext.Eq.AsNoTracking().Where(a => a.IsEnable == true)
                    : _DbContext.Eq.AsNoTracking().Where(a => a.EqId == eqId && a.IsEnable == true);

                var eqs = eqQuery.ToList();

                var eqIDs = eqs.Select(a => a.EqId).ToList();
                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  where eqIDs.Contains(d.EqId) && b.DigitalEntityParamTypeId == eqParamTypeId && d.IsEnable == true
                                  select new
                                  {
                                      d.EqId,
                                      a.DigitalEntityId,
                                      d.EqCode,
                                      d.EqName,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                var tagIds = paramItems.Select(a => a.TagId).Distinct().ToList();
                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => tagIds.Contains(a.tagid) && a.timestamp >= beginDateTime && a.timestamp <= endDateTime && a.tagvalue == targetParamValue)
                    .Select(a => new TagValueDto
                    {
                        TagId = a.tagid,
                        TagValue = a.tagvalue,
                        Timestamp = a.timestamp,
                    })
                    .ToList();

                var countsByTagId = results
                    .GroupBy(a => a.TagId)
                    .ToDictionary(g => g.Key, g => g.Count());

                var tagValueToCounts = new List<TagValueToCountDto>(countsByTagId.Count);
                foreach (var kv in countsByTagId)
                {
                    tagValueToCounts.Add(new TagValueToCountDto
                    {
                        TagId = kv.Key,
                        TagValue = targetParamValue,
                        Count = kv.Value,
                    });
                }

                return tagValueToCounts;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<TagValueToTimeDto> GetEqParamToTimeData(int eqId, int eqParamTypeId, string targetParamValue, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var eqQuery = eqId == 0
                    ? _DbContext.Eq.AsNoTracking().Where(a => a.IsEnable == true)
                    : _DbContext.Eq.AsNoTracking().Where(a => a.EqId == eqId && a.IsEnable == true);

                var eqs = eqQuery.ToList();
                var eqIds = eqs.Select(a => a.EqId).ToList();

                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  where eqIds.Contains(d.EqId) && b.DigitalEntityParamTypeId == eqParamTypeId && d.IsEnable == true
                                  select new
                                  {
                                      d.EqId,
                                      a.DigitalEntityId,
                                      d.EqCode,
                                      d.EqName,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                var tagIds = paramItems.Select(a => a.TagId).Distinct().ToList();
                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => tagIds.Contains(a.tagid) && a.timestamp >= beginDateTime && a.timestamp <= endDateTime)
                    .Select(a => new TagValueDto
                    {
                        TagId = a.tagid,
                        TagValue = a.tagvalue,
                        Timestamp = a.timestamp,
                    })
                    .ToList();

                var sortedByTag = results
                    .GroupBy(a => a.TagId)
                    .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Timestamp).ToList());

                var tagValueToTimes = new List<TagValueToTimeDto>();
                foreach (var eq in eqs)
                {
                    var eqTagIds = paramItems.Where(p => p.EqId == eq.EqId).Select(p => p.TagId).ToHashSet();
                    foreach (var tagId in eqTagIds)
                    {
                        if (!sortedByTag.TryGetValue(tagId, out var rows))
                            continue;

                        for (var i = 0; i < rows.Count; i++)
                        {
                            var row = rows[i];
                            if (row.TagValue != targetParamValue)
                                continue;

                            DateTime? endtime = null;
                            for (var j = i + 1; j < rows.Count; j++)
                            {
                                if (rows[j].TagValue != row.TagValue)
                                {
                                    endtime = rows[j].Timestamp;
                                    break;
                                }
                            }

                            tagValueToTimes.Add(new TagValueToTimeDto
                            {
                                TagId = row.TagId,
                                TagValue = row.TagValue,
                                BeginTime = row.Timestamp.ToLocalTime(),
                                EndTime = endtime,
                            });
                        }
                    }
                }

                return tagValueToTimes;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<EqStatusConcatDto> GetEqStatusConcatList(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var statsBegin = DateOnly.FromDateTime(beginDateTime);
                var statsEnd = DateOnly.FromDateTime(endDateTime);
                var query = from a in _DbContext.EqStatusConcat.AsNoTracking()
                            where a.EqId == eqId && a.StatsDate >= statsBegin && a.StatsDate <= statsEnd
                            select new EqStatusConcatDto
                            {
                                Id = a.Id,
                                EqId = a.EqId,
                                StatsDate = a.StatsDate,
                                EqRunningStatus = a.EqRunningStatus,
                                PeriodBeginDt = a.PeriodBeginDt,
                                PeriodEndDt = a.PeriodEndDt
                            };

                return query.ToList();
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<EqParamItemDto> GetEqParamsChangedData(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var eqQuery = eqId <= 0
                    ? _DbContext.Eq.AsNoTracking().Where(a => a.IsEnable == true)
                    : _DbContext.Eq.AsNoTracking().Where(a => a.IsEnable == true && a.EqId == eqId);

                var eqs = eqQuery.ToList();
                var eqIds = eqs.Select(a => a.EqId).ToHashSet();

                var paramItems = (from a in _DbContext.DigitalEntityParamItem.AsNoTracking()
                                  join b in _DbContext.DigitalEntityParamTmpl.AsNoTracking() on a.ParamId equals b.ParamId
                                  join c in _DbContext.Param.AsNoTracking() on a.ParamId equals c.ParamId
                                  join d in _DbContext.Eq.AsNoTracking() on a.DigitalEntityId equals d.DigitalEntityId
                                  where eqIds.Contains(d.EqId) && b.DigitalEntityParamTypeId == eqParamTypeId && d.IsEnable == true
                                  select new
                                  {
                                      d.EqId,
                                      d.EqCode,
                                      d.EqName,
                                      a.DigitalEntityId,
                                      a.ParamId,
                                      c.ParamCode,
                                      c.ParamName,
                                      a.TagId
                                  }).ToList();

                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                var tagIds = paramItems.Select(a => a.TagId).Distinct().ToList();
                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();

                var paramByTag = paramItems.ToLookup(p => p.TagId);

                var results = _DbContext.ts_tag_orig
                    .AsNoTracking()
                    .Where(a => tagIds.Contains(a.tagid) && a.timestamp > beginDateTime && a.timestamp < endDateTime)
                    .OrderBy(a => a.timestamp)
                    .ToList();

                var eqParamItems = new List<EqParamItemDto>();
                var seen = new HashSet<(int EqId, int TagId, string TagValue)>();
                foreach (var result in results)
                {
                    foreach (var param in paramByTag[result.tagid])
                    {
                        if (!eqIds.Contains(param.EqId))
                            continue;

                        var key = (param.EqId, result.tagid, result.tagvalue ?? string.Empty);
                        if (!seen.Add(key))
                            continue;

                        eqParamItems.Add(new EqParamItemDto()
                        {
                            EqId = param.EqId,
                            EqCode = param.EqCode,
                            EqName = param.EqName,
                            ParamId = param.ParamId,
                            ParamCode = param.ParamCode,
                            ParamName = param.ParamName,
                            TagId = param.TagId,
                            TagName = "",
                            TagFullName = "",
                            TagValue = result.tagvalue,
                            LastUpdateTime = result.timestamp.ToLocalTime(),
                        });
                    }
                }

                return eqParamItems;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        #endregion

        #endregion

        #region StorageZone

        public void CreateStorageZone(StorageZoneDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = new StorageZone()
                    {
                        StorageZoneId = 0,
                        AreaId = entity.AreaId,
                        StorageZoneCode = entity.StorageZoneCode,
                        StorageZoneName = entity.StorageZoneName,
                        HasStorageUnit = entity.HasStorageUnit,
                        Memo = entity.Memo ?? "",
                    };
                    _DbContext.StorageZone.Add(model);
                    _DbContext.SaveChanges();

                    if (entity.HasStorageUnit == false)
                    {
                        var unit = new StorageUnit()
                        {
                            StorageUnitId = 0,
                            StorageZoneId = model.StorageZoneId,
                            StorageUnitCode = "",
                            StorageUnitName = "",
                            StorageRowCount = 1,
                            StorageColCount = 1,
                            Depth = 0,
                            Width = 0,
                            Height = 0,
                            Memo = "",
                        };

                        var storageRow = new StorageRow()
                        {
                            StorageRowId = 0,
                            StorageUnitId = unit.StorageUnitId,
                            StorageRowName = "",
                            StorageRowIndex = 1,
                        };
                        unit.StorageRow.Add(storageRow);

                        var storageCol = new StorageCol()
                        {
                            StorageColId = 0,
                            StorageUnitId = unit.StorageUnitId,
                            StorageColName = "",
                            StorageColIndex = 1,
                        };
                        unit.StorageCol.Add(storageCol);

                        var storageCell = new StorageCell()
                        {
                            StorageCellId = 0,
                            StorageUnitId = unit.StorageUnitId,
                            StorageCellName = "",
                            StorageRowIndexBegin = 1,
                            StorageColIndexBegin = 1,
                            StorageRowIndexEnd = 1,
                            StorageColIndexEnd = 1,
                        };
                        unit.StorageCell.Add(storageCell);

                        _DbContext.StorageUnit.Add(unit);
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

        public void UpdateStorageZone(StorageZoneDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.StorageZone.FirstOrDefault(a => a.StorageZoneId == entity.StorageZoneId);
                    if (model == null)
                        throw new BusinessException("存储区域不存在，请检查");

                    model.AreaId = entity.AreaId;
                    model.StorageZoneCode = entity.StorageZoneCode;
                    model.StorageZoneName = entity.StorageZoneName;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    if (model.HasStorageUnit == true)
                    {
                        if (entity.HasStorageUnit == false)
                        {
                            model.HasStorageUnit = entity.HasStorageUnit;
                            _DbContext.SaveChanges();

                            if (_DbContext.StorageUnit.Any(x => x.StorageZoneId == entity.StorageZoneId))
                                throw new BusinessException("存储单元不存在，请检查");

                            var unit = new StorageUnit()
                            {
                                StorageUnitId = 0,
                                StorageZoneId = entity.StorageZoneId,
                                StorageUnitCode = "",
                                StorageUnitName = "",
                                StorageRowCount = 1,
                                StorageColCount = 1,
                                Depth = 0,
                                Width = 0,
                                Height = 0,
                                Memo = "",
                            };

                            var storageRow = new StorageRow()
                            {
                                StorageRowId = 0,
                                StorageUnitId = unit.StorageUnitId,
                                StorageRowName = "",
                                StorageRowIndex = 1,
                            };
                            unit.StorageRow.Add(storageRow);

                            var storageCol = new StorageCol()
                            {
                                StorageColId = 0,
                                StorageUnitId = unit.StorageUnitId,
                                StorageColName = "",
                                StorageColIndex = 1,
                            };
                            unit.StorageCol.Add(storageCol);

                            var storageCell = new StorageCell()
                            {
                                StorageCellId = 0,
                                StorageUnitId = unit.StorageUnitId,
                                StorageCellName = "",
                                StorageRowIndexBegin = 1,
                                StorageColIndexBegin = 1,
                                StorageRowIndexEnd = 1,
                                StorageColIndexEnd = 1,
                            };
                            unit.StorageCell.Add(storageCell);

                            _DbContext.StorageUnit.Add(unit);
                            _DbContext.SaveChanges();
                        }
                    }
                    else
                    {
                        if (entity.HasStorageUnit == true)
                        {
                            model.HasStorageUnit = entity.HasStorageUnit;
                            _DbContext.SaveChanges();

                            var storageUnitIDs = _DbContext.StorageUnit.Where(x => x.StorageZoneId == entity.StorageZoneId).Select(x => x.StorageUnitId).ToList();

                            _DbContext.StorageCell.RemoveRange(_DbContext.StorageCell.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                            _DbContext.SaveChanges();
                            _DbContext.StorageCol.RemoveRange(_DbContext.StorageCol.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                            _DbContext.SaveChanges();
                            _DbContext.StorageRow.RemoveRange(_DbContext.StorageRow.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                            _DbContext.SaveChanges();
                            _DbContext.StorageUnit.RemoveRange(_DbContext.StorageUnit.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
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

        public void DeleteStorageZoneById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.StorageZone.Find(id);
                    if (model == null)
                        throw new BusinessException("存储区域不存在，请检查");

                    if (model.HasStorageUnit == false)
                    {
                        var storageUnitIDs = _DbContext.StorageUnit.Where(x => x.StorageZoneId == id).Select(x => x.StorageUnitId).ToList();

                        _DbContext.StorageCell.RemoveRange(_DbContext.StorageCell.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                        _DbContext.SaveChanges();
                        _DbContext.StorageCol.RemoveRange(_DbContext.StorageCol.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                        _DbContext.SaveChanges();
                        _DbContext.StorageRow.RemoveRange(_DbContext.StorageRow.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                        _DbContext.SaveChanges();
                        _DbContext.StorageUnit.RemoveRange(_DbContext.StorageUnit.Where(x => storageUnitIDs.Contains(x.StorageUnitId)));
                        _DbContext.SaveChanges();
                    }
                    else
                    {
                        if (_DbContext.StorageUnit.Any(x => x.StorageZoneId == id))
                            throw new BusinessException("ģ�ֿ߲����Ѵ��ڻ�λ������ɾ����λ��");
                    }

                    _DbContext.StorageZone.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public StorageZoneDto GetStorageZoneById(int id)
        {
            try
            {
                var query = from a in _DbContext.StorageZone.Include(m => m.Area)
                            where a.StorageZoneId == id
                            select new StorageZoneDto
                            {
                                StorageZoneId = a.StorageZoneId,
                                AreaId = a.AreaId,
                                AreaName = a.Area.AreaName,
                                StorageZoneCode = a.StorageZoneCode,
                                StorageZoneName = a.StorageZoneName,
                                HasStorageUnit = a.HasStorageUnit,
                                Memo = a.Memo,
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.Mold_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<StorageZoneDto> GetStorageZoneList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.StorageZone.Include(m => m.Area)
                            select new StorageZoneDto
                            {
                                StorageZoneId = a.StorageZoneId,
                                AreaId = a.AreaId,
                                AreaName = a.Area.AreaName,
                                StorageZoneCode = a.StorageZoneCode,
                                StorageZoneName = a.StorageZoneName,
                                HasStorageUnit = a.HasStorageUnit,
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

        #region StorageUnit

        public void CreateStorageUnit(StorageUnitDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    if (_DbContext.StorageUnit.Any(m => m.StorageUnitCode == entity.StorageUnitCode && m.StorageZoneId == entity.StorageZoneId))
                        throw new BusinessException("ģ�߻�λ���벻���ظ���");

                    var model = new StorageUnit()
                    {
                        StorageUnitId = 0,
                        StorageZoneId = entity.StorageZoneId,
                        StorageUnitCode = entity.StorageUnitCode,
                        StorageUnitName = entity.StorageUnitName,
                        StorageRowCount = entity.StorageRowCount,
                        StorageColCount = entity.StorageColCount,
                        Depth = entity.Depth,
                        Width = entity.Width,
                        Height = entity.Height,
                        Memo = entity.Memo ?? "",
                    };

                    if (entity.StorageRow != null && entity.StorageRow.Count > 0)
                    {
                        foreach (var item in entity.StorageRow)
                        {
                            var storageRow = new StorageRow()
                            {
                                StorageRowId = 0,
                                StorageUnitId = model.StorageUnitId,
                                StorageRowName = item.StorageRowName,
                                StorageRowIndex = item.StorageRowIndex,
                            };

                            model.StorageRow.Add(storageRow);
                        }
                    }

                    if (entity.StorageCol != null && entity.StorageCol.Count > 0)
                    {
                        foreach (var item in entity.StorageCol)
                        {
                            var storageCol = new StorageCol()
                            {
                                StorageColId = 0,
                                StorageUnitId = model.StorageUnitId,
                                StorageColName = item.StorageColName,
                                StorageColIndex = item.StorageColIndex,
                            };

                            model.StorageCol.Add(storageCol);
                        }
                    }

                    if (entity.StorageCell != null && entity.StorageCell.Count > 0)
                    {
                        foreach (var item in entity.StorageCell)
                        {
                            var storageCell = new StorageCell()
                            {
                                StorageCellId = 0,
                                StorageUnitId = model.StorageUnitId,
                                StorageCellName = item.StorageCellName,
                                StorageRowIndexBegin = item.StorageRowIndexBegin,
                                StorageRowIndexEnd = item.StorageRowIndexEnd,
                                StorageColIndexBegin = item.StorageColIndexBegin,
                                StorageColIndexEnd = item.StorageColIndexEnd
                            };

                            model.StorageCell.Add(storageCell);
                        }
                    }

                    _DbContext.StorageUnit.Add(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public void UpdateStorageUnit(StorageUnitDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.StorageUnit
                        .Include(a => a.StorageRow)
                        .Include(a => a.StorageCol)
                        .Include(a => a.StorageCell)
                        .FirstOrDefault(a => a.StorageUnitId == entity.StorageUnitId);
                    if (model == null)
                        throw new BusinessException("Service.Mold_RecordNotExist");

                    if (_DbContext.StorageUnit.Any(m => m.StorageUnitCode == entity.StorageUnitCode && m.StorageUnitId != entity.StorageUnitId))
                        throw new BusinessException("ģ�߱��벻���ظ���");

                    model.StorageZoneId = entity.StorageZoneId;
                    model.StorageUnitCode = entity.StorageUnitCode;
                    model.StorageUnitName = entity.StorageUnitName;
                    model.StorageRowCount = entity.StorageRowCount;
                    model.StorageColCount = entity.StorageColCount;
                    model.Width = entity.Width;
                    model.Depth = entity.Depth;
                    model.Height = entity.Height;
                    model.Memo = entity.Memo;
                    _DbContext.SaveChanges();

                    foreach (var itemOld in model.StorageRow)
                    {
                        if (!entity.StorageRow.Any(m => m.StorageRowId == itemOld.StorageRowId))
                        {
                            _DbContext.StorageRow.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.StorageRow != null && entity.StorageRow.Count > 0)
                    {
                        foreach (var item in entity.StorageRow)
                        {
                            var storageRow = model.StorageRow.FirstOrDefault(m => m.StorageRowId == item.StorageRowId);
                            if (storageRow == null)
                            {
                                var row = new StorageRow()
                                {
                                    StorageRowId = 0,
                                    StorageUnitId = model.StorageUnitId,
                                    StorageRowName = item.StorageRowName,
                                    StorageRowIndex = item.StorageRowIndex,
                                };

                                model.StorageRow.Add(row);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                storageRow.StorageRowName = item.StorageRowName;
                                storageRow.StorageRowIndex = item.StorageRowIndex;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    foreach (var itemOld in model.StorageCol)
                    {
                        if (!entity.StorageCol.Any(m => m.StorageColId == itemOld.StorageColId))
                        {
                            _DbContext.StorageCol.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.StorageCol != null && entity.StorageCol.Count > 0)
                    {
                        foreach (var item in entity.StorageCol)
                        {
                            var storageCol = model.StorageCol.FirstOrDefault(m => m.StorageColId == item.StorageColId);
                            if (storageCol == null)
                            {
                                var col = new StorageCol()
                                {
                                    StorageColId = 0,
                                    StorageUnitId = model.StorageUnitId,
                                    StorageColName = item.StorageColName,
                                    StorageColIndex = item.StorageColIndex,
                                };

                                model.StorageCol.Add(col);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                storageCol.StorageColName = item.StorageColName;
                                storageCol.StorageColIndex = item.StorageColIndex;
                                _DbContext.SaveChanges();
                            }
                        }
                    }

                    foreach (var itemOld in model.StorageCell)
                    {
                        if (!entity.StorageCell.Any(m => m.StorageCellId == itemOld.StorageCellId))
                        {
                            _DbContext.StorageCell.Remove(itemOld);
                        }
                    }
                    _DbContext.SaveChanges();

                    if (entity.StorageCell != null && entity.StorageCell.Count > 0)
                    {
                        foreach (var item in entity.StorageCell)
                        {
                            var storageCell = model.StorageCell.FirstOrDefault(m => m.StorageCellId == item.StorageCellId);
                            if (storageCell == null)
                            {
                                var cell = new StorageCell()
                                {
                                    StorageCellId = 0,
                                    StorageUnitId = model.StorageUnitId,
                                    StorageCellName = item.StorageCellName,
                                    StorageRowIndexBegin = item.StorageRowIndexBegin,
                                    StorageRowIndexEnd = item.StorageRowIndexEnd,
                                    StorageColIndexBegin = item.StorageColIndexBegin,
                                    StorageColIndexEnd = item.StorageColIndexEnd
                                };

                                model.StorageCell.Add(cell);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                storageCell.StorageCellName = item.StorageCellName;
                                storageCell.StorageRowIndexBegin = item.StorageRowIndexBegin;
                                storageCell.StorageRowIndexEnd = item.StorageRowIndexEnd;
                                storageCell.StorageColIndexBegin = item.StorageColIndexBegin;
                                storageCell.StorageColIndexEnd = item.StorageColIndexEnd;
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

        public void DeleteStorageUnitById(int id)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var model = _DbContext.StorageUnit.Find(id);
                    if (model == null)
                        throw new BusinessException("�设备不存在������");

                    _DbContext.StorageCell.RemoveRange(_DbContext.StorageCell.Where(a => a.StorageUnitId == model.StorageUnitId));
                    _DbContext.SaveChanges();

                    _DbContext.StorageCol.RemoveRange(_DbContext.StorageCol.Where(a => a.StorageUnitId == model.StorageUnitId));
                    _DbContext.SaveChanges();

                    _DbContext.StorageRow.RemoveRange(_DbContext.StorageRow.Where(a => a.StorageUnitId == model.StorageUnitId));
                    _DbContext.SaveChanges();

                    _DbContext.StorageUnit.Remove(model);
                    _DbContext.SaveChanges();

                    ts.Commit();
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public StorageUnitDto GetStorageUnitById(int id)
        {
            try
            {
                var query = from a in _DbContext.StorageUnit
                            where a.StorageUnitId == id
                            select new StorageUnitDto
                            {
                                StorageUnitId = a.StorageUnitId,
                                StorageZoneId = a.StorageZoneId,
                                StorageUnitCode = a.StorageUnitCode,
                                StorageUnitName = a.StorageUnitName,
                                StorageRowCount = a.StorageRowCount,
                                StorageColCount = a.StorageColCount,
                                Depth = a.Depth,
                                Width = a.Width,
                                Height = a.Height,
                                Memo = a.Memo,
                                StorageRow = (from aa in _DbContext.StorageRow
                                              where aa.StorageUnitId == a.StorageUnitId
                                              select new StorageRowDto
                                              {
                                                  StorageRowId = aa.StorageRowId,
                                                  StorageUnitId = aa.StorageUnitId,
                                                  StorageRowName = aa.StorageRowName,
                                                  StorageRowIndex = aa.StorageRowIndex,
                                              }).ToList(),
                                StorageCol = (from ba in _DbContext.StorageCol
                                              where ba.StorageUnitId == a.StorageUnitId
                                              select new StorageColDto
                                              {
                                                  StorageColId = ba.StorageColId,
                                                  StorageUnitId = ba.StorageUnitId,
                                                  StorageColName = ba.StorageColName,
                                                  StorageColIndex = ba.StorageColIndex,
                                              }).ToList(),
                                StorageCell = (from ca in _DbContext.StorageCell
                                               where ca.StorageUnitId == a.StorageUnitId
                                               select new StorageCellDto
                                               {
                                                   StorageCellId = ca.StorageCellId,
                                                   StorageUnitId = ca.StorageUnitId,
                                                   StorageCellName = ca.StorageCellName,
                                                   StorageRowIndexBegin = ca.StorageRowIndexBegin,
                                                   StorageColIndexBegin = ca.StorageColIndexBegin,
                                                   StorageRowIndexEnd = ca.StorageRowIndexEnd,
                                                   StorageColIndexEnd = ca.StorageColIndexEnd,
                                               }).ToList(),
                            };

                var model = query.FirstOrDefault();
                if (model == null)
                    throw new BusinessException("Service.Mold_RecordNotExist");

                return model;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public QueryResult<StorageUnitDto> GetStorageUnitList(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.StorageUnit
                            select new StorageUnitDto
                            {
                                StorageUnitId = a.StorageUnitId,
                                StorageZoneId = a.StorageZoneId,
                                StorageUnitCode = a.StorageUnitCode,
                                StorageUnitName = a.StorageUnitName,
                                StorageRowCount = a.StorageRowCount,
                                StorageColCount = a.StorageColCount,
                                Depth = a.Depth,
                                Width = a.Width,
                                Height = a.Height,
                                Memo = a.Memo,
                                StorageRow = (from aa in _DbContext.StorageRow
                                              where aa.StorageUnitId == a.StorageUnitId
                                              select new StorageRowDto
                                              {
                                                  StorageRowId = aa.StorageRowId,
                                                  StorageUnitId = aa.StorageUnitId,
                                                  StorageRowName = aa.StorageRowName,
                                                  StorageRowIndex = aa.StorageRowIndex,
                                              }).ToList(),
                                StorageCol = (from ba in _DbContext.StorageCol
                                              where ba.StorageUnitId == a.StorageUnitId
                                              select new StorageColDto
                                              {
                                                  StorageColId = ba.StorageColId,
                                                  StorageUnitId = ba.StorageUnitId,
                                                  StorageColName = ba.StorageColName,
                                                  StorageColIndex = ba.StorageColIndex,
                                              }).ToList(),
                                StorageCell = (from ca in _DbContext.StorageCell
                                               where ca.StorageUnitId == a.StorageUnitId
                                               select new StorageCellDto
                                               {
                                                   StorageCellId = ca.StorageCellId,
                                                   StorageUnitId = ca.StorageUnitId,
                                                   StorageCellName = ca.StorageCellName,
                                                   StorageRowIndexBegin = ca.StorageRowIndexBegin,
                                                   StorageColIndexBegin = ca.StorageColIndexEnd,
                                                   StorageRowIndexEnd = ca.StorageRowIndexEnd,
                                                   StorageColIndexEnd = ca.StorageColIndexEnd,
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
    }
}
