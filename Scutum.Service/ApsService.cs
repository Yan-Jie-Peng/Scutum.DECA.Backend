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
                                WorkOrderType = a.WorkOrderType,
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

        public void SetWorkingCalendar(WorkingCalendarDto dto)
        {
            try
            {
                if (dto == null) throw new BusinessException("工作日历数据不能为空");
                if (dto.TargetDate == default) throw new BusinessException("日期不能为空");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    WorkingCalendar calendar;
                    if (dto.WorkingCalendarId > 0)
                    {
                        calendar = _DbContext.WorkingCalendar
                            .Include(x => x.LaborSchedule)
                            .Include(x => x.ShiftSchedule)
                            .FirstOrDefault(x => x.WorkingCalendarId == dto.WorkingCalendarId);
                        if (calendar == null) throw new BusinessException("工作日历不存在");
                    }
                    else
                    {
                        calendar = _DbContext.WorkingCalendar
                            .Include(x => x.LaborSchedule)
                            .Include(x => x.ShiftSchedule)
                            .FirstOrDefault(x => x.TargetDate == dto.TargetDate);
                    }

                    if (calendar == null)
                    {
                        calendar = new WorkingCalendar
                        {
                            TargetDate = dto.TargetDate,
                            IsWorkDay = dto.IsWorkDay,
                            IsLegalHoliday = dto.IsLegalHoliday
                        };
                        _DbContext.WorkingCalendar.Add(calendar);
                        _DbContext.SaveChanges();
                    }
                    else
                    {
                        if (calendar.TargetDate != dto.TargetDate &&
                            _DbContext.WorkingCalendar.Any(x =>
                                x.TargetDate == dto.TargetDate &&
                                x.WorkingCalendarId != calendar.WorkingCalendarId))
                            throw new BusinessException("该日期已存在工作日历");

                        calendar.TargetDate = dto.TargetDate;
                        calendar.IsWorkDay = dto.IsWorkDay;
                        calendar.IsLegalHoliday = dto.IsLegalHoliday;
                    }

                    foreach (var old in calendar.LaborSchedule.ToList())
                    {
                        if (dto.LaborSchedule == null ||
                            !dto.LaborSchedule.Any(x => x.LaborScheduleId == old.LaborScheduleId && old.LaborScheduleId > 0))
                            _DbContext.LaborSchedule.Remove(old);
                    }

                    if (dto.LaborSchedule != null)
                    {
                        foreach (var item in dto.LaborSchedule)
                        {
                            if (item == null) continue;
                            if (item.SiteId <= 0) throw new BusinessException("工厂不能为空");
                            if (item.WorkShiftId <= 0) throw new BusinessException("班次不能为空");
                            if (item.LaborCount < 0) throw new BusinessException("人员数量不能为负数");
                            if (!_DbContext.Site.Any(x => x.SiteId == item.SiteId))
                                throw new BusinessException("工厂不存在");
                            if (!_DbContext.WorkShift.Any(x => x.WorkShiftId == item.WorkShiftId))
                                throw new BusinessException("班次不存在");

                            var existing = item.LaborScheduleId > 0
                                ? calendar.LaborSchedule.FirstOrDefault(x => x.LaborScheduleId == item.LaborScheduleId)
                                : null;
                            if (existing == null)
                            {
                                _DbContext.LaborSchedule.Add(new LaborSchedule
                                {
                                    WorkingCalendarId = calendar.WorkingCalendarId,
                                    SiteId = item.SiteId,
                                    WorkShiftId = item.WorkShiftId,
                                    LaborCount = item.LaborCount
                                });
                            }
                            else
                            {
                                existing.SiteId = item.SiteId;
                                existing.WorkShiftId = item.WorkShiftId;
                                existing.LaborCount = item.LaborCount;
                            }
                        }
                    }

                    foreach (var old in calendar.ShiftSchedule.ToList())
                    {
                        if (dto.ShiftSchedule == null ||
                            !dto.ShiftSchedule.Any(x => x.ShiftScheduleId == old.ShiftScheduleId && old.ShiftScheduleId > 0))
                            _DbContext.ShiftSchedule.Remove(old);
                    }

                    if (dto.ShiftSchedule != null)
                    {
                        foreach (var item in dto.ShiftSchedule)
                        {
                            if (item == null) continue;
                            if (item.SiteId <= 0) throw new BusinessException("工厂不能为空");
                            if (item.WorkShiftId <= 0) throw new BusinessException("班次不能为空");
                            if (!_DbContext.Site.Any(x => x.SiteId == item.SiteId))
                                throw new BusinessException("工厂不存在");
                            if (!_DbContext.WorkShift.Any(x => x.WorkShiftId == item.WorkShiftId))
                                throw new BusinessException("班次不存在");

                            var existing = item.ShiftScheduleId > 0
                                ? calendar.ShiftSchedule.FirstOrDefault(x => x.ShiftScheduleId == item.ShiftScheduleId)
                                : null;
                            if (existing == null)
                            {
                                _DbContext.ShiftSchedule.Add(new ShiftSchedule
                                {
                                    WorkingCalendarId = calendar.WorkingCalendarId,
                                    SiteId = item.SiteId,
                                    WorkShiftId = item.WorkShiftId,
                                    IsExclusion = item.IsExclusion
                                });
                            }
                            else
                            {
                                existing.SiteId = item.SiteId;
                                existing.WorkShiftId = item.WorkShiftId;
                                existing.IsExclusion = item.IsExclusion;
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
