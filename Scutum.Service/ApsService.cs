using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.Exceptions;
using Scutum.IService;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Scutum.Service
{
    /// <summary>
    /// 排产服务：根据生产计划输入项与排产因子拆分并排布工单
    /// </summary>
    public class ApsService : IApsService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly IHttpContextAccessor _httpContext;

        public ApsService(ScutumContext context, IOptions<AppSettingArgs> settings, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _Appsetting = settings;
            _httpContext = httpContext;
        }

        #region ProdPlan

        /// <summary>
        /// 生成排产计划：按工艺路线拆分工单并按时段排布，考虑已存在工单与休息日
        /// </summary>
        public int GenerateProdPlan(ProdPlanDto prodPlanDto)
        {
            throw new BusinessException("排产计划功能已下线。");
        }
        public void CleanUpProdPlan(int prodPlanId)
        {
            throw new BusinessException("排产计划功能已下线。");
        }
        public ProdPlanDto GetProdPlanById(int prodPlanId)
        {
            throw new BusinessException("排产计划功能已下线。");
        }
        public List<Core.EnumEntry<Core.ApsFactor, int>> GetApsFactorList()
        {
            try
            {
                return Core.EnumHelper.ConvertEnumToEntryList<Core.ApsFactor, int>();
            }
            catch
            {
                throw;
            }
        }

        public QueryResult<ProdPlanDto> GetProdPlanList(QueryCondition queryCondition)
        {
            throw new BusinessException("排产计划功能已下线。");
        }

        public List<MfgOrderUnscheduledDto> GetUnscheduledMfgOrder(QueryCondition queryCondition)
        {
            try
            {
                List<MfgOrderUnscheduledDto> result = new List<MfgOrderUnscheduledDto>();
                var mfgOrderQuery = from a in _DbContext.MfgOrder.AsNoTracking()
                                    where a.MfgOrderStatus != (int)MfgOrderStatus.Created && a.MfgOrderStatus != (int)MfgOrderStatus.Closed && a.MfgOrderStatus != (int)MfgOrderStatus.Completed
                                    select new MfgOrderUnscheduledDto()
                                    {
                                        MfgOrderId = a.MfgOrderId,
                                        MfgOrderNo = a.MfgOrderNo,
                                        MfgOrderDate = a.MfgOrderDate,
                                        MfgOrderStatus = a.MfgOrderStatus,
                                        MfgOrderTypeId = a.MfgOrderTypeId,
                                        MfgOrderTypeCode = a.MfgOrderType.MfgOrderTypeCode,
                                        MfgOrderTypeName = a.MfgOrderType.MfgOrderTypeName,
                                        ProductId = a.ProductId,
                                        ProductCode = a.Product.InventoryCode,
                                        ProductName = a.Product.InventoryName,
                                        ProductModelNo = a.Product.InventoryModelNo,
                                        ProductUnitName = a.Product.MainUnit.UnitName,
                                        Qty = a.Qty,
                                        SiteId = a.SiteId,
                                        SiteCode = a.Site.SiteCode,
                                        SiteName = a.Site.SiteName,
                                        StartDateTime = a.StartDateTime,
                                        EndDateTime = a.EndDateTime,
                                        Memo = "",
                                        OpUserId = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpUserId : 0,
                                        OpUserName = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.User.First(m => m.UserId == _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpUserId).UserName : "",
                                        OpDateTime = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpDateTime : DateTime.MinValue,
                                        MfgOrderPropItem = (from b in _DbContext.MfgOrderPropItem.AsNoTracking()
                                                            where b.MfgOrderId == a.MfgOrderId
                                                            select new MfgOrderPropItemDto()
                                                            {
                                                                MfgOrderId = b.MfgOrderId,
                                                                MfgOrderPropItemId = b.MfgOrderPropItemId,
                                                                PropId = b.PropId,
                                                                PropName = b.Prop.PropName,
                                                                PropValue = b.PropValue
                                                            }).ToList()
                                    };

                if (queryCondition != null && queryCondition.FilterConditions != null && queryCondition.FilterConditions.Count > 0)
                {
                    mfgOrderQuery = mfgOrderQuery.AddFilterCondition(queryCondition.FilterConditions);
                }
                var mfgOrderList = mfgOrderQuery.OrderBy(m => m.MfgOrderDate).ToList();
                foreach (var item in mfgOrderList)
                {
                    // 根据产品找到对应的工艺路线的ID
                    item.RoutingId = 0;
                    var routing = _DbContext.Routing.AsNoTracking().FirstOrDefault(m => m.ProductId == item.ProductId && m.RoutingStatus == RoutingStatus.Review.ToInt32());
                    if (routing != null)
                        item.RoutingId = routing.RoutingId;

                    var bom = _DbContext.Bom.AsNoTracking()
                        .Include(b => b.BomOutput).ThenInclude(o => o.Product)
                        .FirstOrDefault(m => m.ProductId == item.ProductId && m.BomStatus == BomStatus.Release.ToInt32());
                    var bomOutput = bom?.BomOutput.FirstOrDefault(o => o.ProductId == item.ProductId) ?? bom?.BomOutput.FirstOrDefault();

                    var routingOperations = _DbContext.RoutingOperation.AsNoTracking().Where(m => m.RoutingId == item.RoutingId).OrderBy(m => m.OperationSn).ToList();
                    if (routingOperations != null && routingOperations.Count > 0)
                    {
                        foreach (var operation in routingOperations)
                        {
                            if (bomOutput != null)
                            {
                                var unscheduledQty = (item.Qty * (bomOutput.NQuantity / bomOutput.DQuantity)) - (_DbContext.WorkOrder.Where(m => m.MfgOrderId == item.MfgOrderId && m.OperationId == operation.OperationId).Sum(m => m.Qty));
                                item.WorkOrderUnscheduledList.Add(new WorkOrderUnscheduledDto()
                                {
                                    OperationId = operation.OperationId,
                                    OperationName = operation.OperationName,
                                    OperationSn = operation.OperationSn,
                                    ProductId = bomOutput.ProductId,
                                    ProductCode = bomOutput.Product.InventoryCode,
                                    ProductModelNo = bomOutput.Product.InventoryModelNo,
                                    ProductName = bomOutput.Product.InventoryName,
                                    UnscheduledQty = unscheduledQty,
                                    SetupTime = operation.SetupTime,
                                    TeardownTime = operation.TeardownTime,
                                    LaborTime = operation.LaborTime,
                                    StandardTime = operation.StandardTime
                                });
                            }
                            else
                            {
                                var unscheduledQty = item.Qty - (_DbContext.WorkOrder.Where(m => m.MfgOrderId == item.MfgOrderId && m.OperationId == operation.OperationId).Sum(m => m.Qty));
                                item.WorkOrderUnscheduledList.Add(new WorkOrderUnscheduledDto()
                                {
                                    OperationId = operation.OperationId,
                                    OperationName = operation.OperationName,
                                    OperationSn = operation.OperationSn,
                                    ProductId = item.ProductId,
                                    ProductCode = item.ProductCode,
                                    ProductModelNo = item.ProductModelNo,
                                    ProductName = item.ProductName,
                                    UnscheduledQty = unscheduledQty,
                                    SetupTime = operation.SetupTime,
                                    TeardownTime = operation.TeardownTime,
                                    LaborTime = operation.LaborTime,
                                    StandardTime = operation.StandardTime
                                });
                            }
                        }
                        result.Add(item);
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<WorkOrderUnscheduledDto> GetUnscheduledWorkOrder()
        {
            try
            {
                List<WorkOrderUnscheduledDto> result = new List<WorkOrderUnscheduledDto>();
                var query = from a in _DbContext.WorkOrder.AsNoTracking()
                            join b in _DbContext.MfgOrder.Include(m => m.Site).AsNoTracking() on a.MfgOrderId equals b.MfgOrderId
                            join d in _DbContext.RoutingOperation.AsNoTracking() on a.OperationId equals d.OperationId into dGrp
                            from d in dGrp.DefaultIfEmpty()
                            where a.WorkOrderStatus == (int)WorkOrderStatus.Suspended || a.WorkOrderStatus == (int)WorkOrderStatus.Created
                            select new WorkOrderDto
                            {
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = b.MfgOrderNo,
                                WorkOrderTypeId = a.WorkOrderTypeId,
                                OperationId = a.OperationId,
                                OperationName = d != null ? d.OperationName : "",
                                OperationSn = d != null ? d.OperationSn : 0,
                                ProductId = a.Product.InventoryId,
                                ProductCode = a.Product.InventoryCode,
                                ProductName = a.Product.InventoryName,
                                UnitName = a.Product.MainUnit.UnitName,
                                ProductModelNo = a.Product.InventoryModelNo,
                                SiteId = b.Site.SiteId,
                                SiteCode = b.Site.SiteCode,
                                SiteName = b.Site.SiteName,
                                WorkOrderDate = a.WorkOrderDate,
                                WorkOrderStatus = a.WorkOrderStatus,
                                WorkOrderNo = a.WorkOrderNo,
                                Qty = a.Qty,
                                CpltQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId).Sum(m => m.Qty),
                                CpltBadQty = _DbContext.WorkCpltOrder.Where(m => m.WorkOrderId == a.WorkOrderId).Sum(m => m.BadQty),
                                StartDateTime = a.StartDateTime,
                                EndDateTime = a.EndDateTime,
                                Memo = a.Memo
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

                var list = query.ToList();
                foreach (var item in list)
                {
                    var asgmt = _DbContext.WorkOrderCenterAsgmt.Where(m => m.WorkOrderId == item.WorkOrderId).OrderByDescending(m => m.RcdTimestamp).FirstOrDefault();
                    if (asgmt == null || (asgmt != null && asgmt.RcdStatus == (int)RcdStatus.Inactive))
                    {
                        var operation = _DbContext.RoutingOperation.AsNoTracking().Where(m => m.OperationId == item.OperationId).FirstOrDefault();
                        result.Add(new WorkOrderUnscheduledDto()
                        {
                            WorkOrderId = item.WorkOrderId,
                            WorkOrderNo = item.WorkOrderNo,
                            WorkOrderStatus = item.WorkOrderStatus,
                            OperationId = operation == null ? 0 : operation.OperationId,
                            OperationName = operation == null ? "" : operation.OperationName,
                            OperationSn = operation == null ? 0 : operation.OperationSn,
                            ProductId = item.ProductId,
                            ProductCode = item.ProductCode,
                            ProductModelNo = item.ProductModelNo,
                            ProductName = item.ProductName,
                            UnscheduledQty = item.Qty - item.CpltQty,
                            SetupTime = operation == null ? 0 : operation.SetupTime,
                            TeardownTime = operation == null ? 0 : operation.TeardownTime,
                            LaborTime = operation == null ? 0 : operation.LaborTime,
                            StandardTime = operation == null ? 0 : operation.StandardTime,
                            StartDateTime = item.StartDateTime,
                            EndDateTime = item.EndDateTime
                        });
                    }
                }
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #endregion

        #region WorkingSchedule

        public QueryResult<WorkingCalendarDto> GetWorkingCalendar(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkingCalendar
                            select new WorkingCalendarDto()
                            {
                                WorkingCalendarId = a.WorkingCalendarId,
                                TargetDate = a.TargetDate,
                                IsWorkDay = a.IsWorkDay,
                                IsLegalHoliday = a.IsLegalHoliday,
                                LaborSchedule = (from b in _DbContext.LaborSchedule
                                                 where b.WorkingCalendarId == a.WorkingCalendarId
                                                 select new LaborScheduleDto()
                                                 {
                                                     LaborScheduleId = b.LaborScheduleId,
                                                     WorkingCalendarId = b.WorkingCalendarId,
                                                     SiteId = b.SiteId,
                                                     WorkShiftId = b.WorkShiftId,
                                                     LaborCount = b.LaborCount
                                                 }).ToList(),
                                ShiftSchedule = (from c in _DbContext.ShiftSchedule
                                                 where c.WorkingCalendarId == a.WorkingCalendarId
                                                 select new ShiftScheduleDto()
                                                 {
                                                     ShiftScheduleId = c.ShiftScheduleId,
                                                     WorkingCalendarId = c.WorkingCalendarId,
                                                     SiteId = c.SiteId,
                                                     WorkShiftId = c.WorkShiftId,
                                                     IsExclusion = c.IsExclusion
                                                 }).ToList()
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveWorkingSchedule(WorkingCalendarDto entity)
        {
            try
            {
                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var isExclusion = false;
                    var siteId = 0;
                    var workShiftId = 0;
                    if (entity.ShiftSchedule != null && entity.ShiftSchedule.Count > 0)
                    {
                        var item = entity.ShiftSchedule.First();
                        var shiftSchedule = _DbContext.ShiftSchedule.Where(m => m.WorkingCalendarId == entity.WorkingCalendarId && m.SiteId == item.SiteId && m.WorkShiftId == item.WorkShiftId).FirstOrDefault();
                        if (shiftSchedule == null)
                        {
                            shiftSchedule = new ShiftSchedule()
                            {
                                WorkingCalendarId = entity.WorkingCalendarId,
                                ShiftScheduleId = 0,
                                IsExclusion = item.IsExclusion,
                                SiteId = item.SiteId,
                                WorkShiftId = item.WorkShiftId
                            };
                            _DbContext.ShiftSchedule.Add(shiftSchedule);
                            _DbContext.SaveChanges();
                        }
                        else
                        {
                            shiftSchedule.IsExclusion = item.IsExclusion;
                            _DbContext.SaveChanges();
                        }
                        isExclusion = item.IsExclusion;
                        siteId = item.SiteId;
                        workShiftId = item.WorkShiftId;
                    }
                    if (isExclusion)
                    {
                        _DbContext.LaborSchedule.RemoveRange(_DbContext.LaborSchedule.Where(m => m.WorkingCalendarId == entity.WorkingCalendarId && m.SiteId == siteId && m.WorkShiftId == workShiftId));
                        _DbContext.SaveChanges();
                    }
                    else
                    {
                        if (entity.LaborSchedule != null && entity.LaborSchedule.Count > 0)
                        {
                            var item = entity.LaborSchedule.First();
                            var LaborSchedule = _DbContext.LaborSchedule.Where(m => m.WorkingCalendarId == entity.WorkingCalendarId && m.SiteId == item.SiteId && m.WorkShiftId == item.WorkShiftId).FirstOrDefault();
                            if (LaborSchedule == null)
                            {
                                LaborSchedule = new LaborSchedule()
                                {
                                    WorkingCalendarId = entity.WorkingCalendarId,
                                    LaborScheduleId = 0,
                                    LaborCount = item.LaborCount,
                                    SiteId = item.SiteId,
                                    WorkShiftId = item.WorkShiftId
                                };
                                _DbContext.LaborSchedule.Add(LaborSchedule);
                                _DbContext.SaveChanges();
                            }
                            else
                            {
                                LaborSchedule.LaborCount = item.LaborCount;
                                _DbContext.SaveChanges();
                            }
                        }
                    }
                    ts.Commit();
                }
            }
            catch (Exception ex) { throw; }
        }

        public void SaveWorkingCalendarDef(WorkingCalendarDefDto entity)
        {
            try
            {
                if (entity.WorkingCalendarDefId > 0)
                {
                    var model = _DbContext.WorkingCalendarDef.Find(entity.WorkingCalendarDefId);
                    model.SiteId = entity.SiteId;
                    model.WorkShiftId = entity.WorkShiftId;
                    model.EffectiveDate = entity.EffectiveDate;
                    model.LaborCount = entity.LaborCount;
                    _DbContext.SaveChanges();
                }
                else
                {
                    var model = _DbContext.WorkingCalendarDef.Where(m => m.SiteId == entity.SiteId && m.WorkShiftId == entity.WorkShiftId && m.EffectiveDate == entity.EffectiveDate).FirstOrDefault();
                    if (model != null)
                    {
                        throw new Exception("未查询到相关信息");
                    }
                    else
                    {
                        model = new WorkingCalendarDef()
                        {
                            WorkingCalendarDefId = 0,
                            SiteId = entity.SiteId,
                            WorkShiftId = entity.WorkShiftId,
                            EffectiveDate = entity.EffectiveDate,
                            LaborCount = entity.LaborCount
                        };
                        _DbContext.WorkingCalendarDef.Add(model);
                        _DbContext.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public QueryResult<WorkingCalendarDefDto> GetWorkingCalendarDef(QueryCondition queryCondition)
        {
            try
            {
                var query = from a in _DbContext.WorkingCalendarDef.Include(m => m.WorkShift)
                            select new WorkingCalendarDefDto()
                            {
                                WorkingCalendarDefId = a.WorkingCalendarDefId,
                                WorkShiftId = a.WorkShiftId,
                                WorkShiftName = a.WorkShift.WorkShiftName,
                                EffectiveDate = a.EffectiveDate,
                                SiteId = a.SiteId,
                                LaborCount = a.LaborCount
                            };
                return query.ToQueryResultByCondition(queryCondition);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SyncCalendar(int year)
        {
            try
            {
                //获取Calendar Todo
                CalendarResponse calendarDays = new CalendarResponse();

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    List<WorkingCalendar> list = new List<WorkingCalendar>();
                    foreach (var item in calendarDays.data.list)
                    {
                        var mYear = item.date.ToString().Substring(0, 4);
                        var mMonth = item.date.ToString().Substring(4, 2);
                        var mDay = item.date.ToString().Substring(6, 2);
                        var mDate = DateOnly.FromDateTime(Convert.ToDateTime(mYear + "-" + mMonth + "-" + mDay));
                        var calendar = _DbContext.WorkingCalendar.Where(m => m.TargetDate == mDate).FirstOrDefault();
                        if (calendar == null)
                        {
                            list.Add(new WorkingCalendar()
                            {
                                WorkingCalendarId = 0,
                                TargetDate = mDate,
                                IsLegalHoliday = item.holiday_recess == 1 ? true : false,
                                IsWorkDay = item.workday == 1 ? true : false
                            });
                        }
                        else
                        {
                            calendar.IsLegalHoliday = item.holiday_recess == 1 ? true : false;
                            calendar.IsWorkDay = item.workday == 1 ? true : false;
                            _DbContext.SaveChanges();
                        }
                    }
                    if (list.Count > 0)
                    {
                        _DbContext.WorkingCalendar.AddRange(list);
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

        public void ClearLaborSchedule(int workingCalendarId, int siteId)
        {
            try
            {
                _DbContext.LaborSchedule.RemoveRange(_DbContext.LaborSchedule.Where(m => m.WorkingCalendarId == workingCalendarId && m.SiteId == siteId));
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteWorkingCalendarDef(int workingCalendarDefId, int siteId)
        {
            try
            {
                _DbContext.WorkingCalendarDef.RemoveRange(_DbContext.WorkingCalendarDef.Where(m => m.WorkingCalendarDefId == workingCalendarDefId && m.SiteId == siteId));
                _DbContext.SaveChanges();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private class CalendarResponse
        {
            public CalendarResponse()
            {
                data = new CalendarData();
            }
            public int code { get; set; }
            public string msg { get; set; }
            public CalendarData data { get; set; }
        }

        private class CalendarData
        {
            public CalendarData()
            {
                list = new List<CalendarDay>();
            }
            public List<CalendarDay> list { get; set; }
            public int page { get; set; }
            public int size { get; set; }
            public int total { get; set; }
        }

        private class CalendarDay
        {
            public int year { get; set; }
            public int month { get; set; }
            public int date { get; set; }
            public int yearweek { get; set; }
            public int yearday { get; set; }
            public int lunar_year { get; set; }
            public int lunar_month { get; set; }
            public int lunar_date { get; set; }
            public int lunar_yearday { get; set; }
            public int week { get; set; }
            public int weekend { get; set; }
            public int workday { get; set; }
            public int holiday { get; set; }
            public int holiday_or { get; set; }
            public int holiday_overtime { get; set; }
            public int holiday_today { get; set; }
            public int holiday_legal { get; set; }
            public int holiday_recess { get; set; }
        }

        #endregion
    }
}
