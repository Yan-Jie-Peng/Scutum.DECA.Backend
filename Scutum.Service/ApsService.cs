using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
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
                                        PlanStartAt = a.PlanStartAt,
                                        PlanEndAt = a.PlanEndAt,
                                        Memo = "",
                                        OpUserId = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpUserId : 0,
                                        OpUserName = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.User.First(m => m.UserId == _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpUserId).UserName : "",
                                        OpDateTime = _DbContext.MfgOrderTransRcd.Any(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created) ?
                                        _DbContext.MfgOrderTransRcd.Where(m => m.MfgOrderId == a.MfgOrderId && m.MfgOrderStatus == (int)MfgOrderStatus.Created).First().OpDateTime : DateTime.MinValue,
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
                            select new
                            {
                                WorkOrderId = a.WorkOrderId,
                                MfgOrderId = a.MfgOrderId,
                                MfgOrderNo = b.MfgOrderNo,
                                MfgOrderStatus = b.MfgOrderStatus,
                                MfgOrderDate = b.MfgOrderDate,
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
                                PlanStartAt = a.PlanStartAt,
                                PlanEndAt = a.PlanEndAt,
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
                            MfgOrderId = item.MfgOrderId,
                            MfgOrderNo = item.MfgOrderNo,
                            MfgOrderStatus = item.MfgOrderStatus,
                            MfgOrderDate = item.MfgOrderDate,
                            SiteId = item.SiteId,
                            SiteCode = item.SiteCode,
                            SiteName = item.SiteName,
                            WorkOrderNo = item.WorkOrderNo,
                            WorkOrderStatus = item.WorkOrderStatus,
                            WorkOrderType = item.WorkOrderType,
                            WorkOrderDate = item.WorkOrderDate,
                            OperationId = operation == null ? 0 : operation.OperationId,
                            OperationName = operation == null ? "" : operation.OperationName,
                            OperationSn = operation == null ? 0 : operation.OperationSn,
                            ProductId = item.ProductId,
                            ProductCode = item.ProductCode,
                            ProductModelNo = item.ProductModelNo,
                            ProductName = item.ProductName,
                            UnitName = item.UnitName,
                            Qty = item.Qty,
                            UnscheduledQty = item.Qty - item.CpltQty,
                            SetupTime = operation == null ? 0 : operation.SetupTime,
                            TeardownTime = operation == null ? 0 : operation.TeardownTime,
                            LaborTime = operation == null ? 0 : operation.LaborTime,
                            StandardTime = operation == null ? 0 : operation.StandardTime,
                            PlanStartAt = item.PlanStartAt,
                            PlanEndAt = item.PlanEndAt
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
                var query = from a in _DbContext.WorkingCalendar.AsNoTracking()
                            join site in _DbContext.Site.AsNoTracking() on a.SiteId equals site.SiteId
                            select new WorkingCalendarDto
                            {
                                WorkingCalendarId = a.WorkingCalendarId,
                                SiteId = a.SiteId,
                                SiteCode = site.SiteCode,
                                SiteName = site.SiteName,
                                TargetDate = a.TargetDate,
                                IsWorkDay = a.IsWorkDay,
                                IsLegalHoliday = a.IsLegalHoliday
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
                if (dto == null) throw new BusinessException("工作日历数据不能为空，请检查。");
                if (dto.SiteId <= 0) throw new BusinessException("工厂不能为空，请检查。");
                if (dto.TargetDate == default) throw new BusinessException("日期不能为空，请检查。");
                if (!_DbContext.Site.Any(x => x.SiteId == dto.SiteId))
                    throw new BusinessException("所选工厂不存在，请检查。");

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    WorkingCalendar calendar;
                    if (dto.WorkingCalendarId > 0)
                    {
                        calendar = _DbContext.WorkingCalendar.Find(dto.WorkingCalendarId)
                            ?? throw new BusinessException("工作日历不存在，请检查。");
                    }
                    else
                    {
                        calendar = _DbContext.WorkingCalendar
                            .FirstOrDefault(x => x.SiteId == dto.SiteId && x.TargetDate == dto.TargetDate);
                    }

                    if (calendar == null)
                    {
                        calendar = new WorkingCalendar
                        {
                            SiteId = dto.SiteId,
                            TargetDate = dto.TargetDate,
                            IsWorkDay = dto.IsWorkDay,
                            IsLegalHoliday = dto.IsLegalHoliday
                        };
                        _DbContext.WorkingCalendar.Add(calendar);
                    }
                    else
                    {
                        if ((calendar.SiteId != dto.SiteId || calendar.TargetDate != dto.TargetDate) &&
                            _DbContext.WorkingCalendar.Any(x =>
                                x.SiteId == dto.SiteId &&
                                x.TargetDate == dto.TargetDate &&
                                x.WorkingCalendarId != calendar.WorkingCalendarId))
                            throw new BusinessException("该工厂下该日期已存在工作日历，请检查。");

                        calendar.SiteId = dto.SiteId;
                        calendar.TargetDate = dto.TargetDate;
                        calendar.IsWorkDay = dto.IsWorkDay;
                        calendar.IsLegalHoliday = dto.IsLegalHoliday;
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

        public void SyncCalendar(int year, int siteId)
        {
            try
            {
                if (year < 2000 || year > 2100)
                    throw new BusinessException("年份无效，请检查。");
                if (siteId <= 0) throw new BusinessException("工厂不能为空，请检查。");
                if (!_DbContext.Site.Any(x => x.SiteId == siteId))
                    throw new BusinessException("所选工厂不存在，请检查。");

                var holidayMap = FetchTimorHolidayMap(year);
                var startDate = new DateOnly(year, 1, 1);
                var endDate = new DateOnly(year, 12, 31);

                using (var ts = _DbContext.Database.BeginTransaction())
                {
                    var existingByDate = _DbContext.WorkingCalendar
                        .Where(m => m.SiteId == siteId && m.TargetDate >= startDate && m.TargetDate <= endDate)
                        .ToDictionary(m => m.TargetDate);

                    var toAdd = new List<WorkingCalendar>();
                    for (var date = startDate; date <= endDate; date = date.AddDays(1))
                    {
                        var (isWorkDay, isLegalHoliday) = ResolveCalendarFlags(date, holidayMap);

                        if (existingByDate.TryGetValue(date, out var calendar))
                        {
                            calendar.IsWorkDay = isWorkDay;
                            calendar.IsLegalHoliday = isLegalHoliday;
                        }
                        else
                        {
                            toAdd.Add(new WorkingCalendar
                            {
                                SiteId = siteId,
                                TargetDate = date,
                                IsWorkDay = isWorkDay,
                                IsLegalHoliday = isLegalHoliday
                            });
                        }
                    }

                    if (toAdd.Count > 0)
                        _DbContext.WorkingCalendar.AddRange(toAdd);

                    _DbContext.SaveChanges();
                    ts.Commit();
                }
            }
            catch (BusinessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new BusinessException($"同步工作日历失败：{ex.Message}");
            }
        }

        private static Dictionary<string, TimorHolidayDay> FetchTimorHolidayMap(int year)
        {
            using var client = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Scutum.DECA/1.0");

            var url = $"https://timor.tech/api/holiday/year/{year}";
            var json = client.GetStringAsync(url).GetAwaiter().GetResult();

            var response = JsonSerializer.Deserialize<TimorYearResponse>(json, JsonOptions);
            if (response == null)
                throw new BusinessException("节假日接口返回为空，请检查。");
            if (response.code != 0)
                throw new BusinessException($"节假日接口返回错误（code={response.code}）。");

            return response.holiday ?? new Dictionary<string, TimorHolidayDay>();
        }

        private static (bool IsWorkDay, bool IsLegalHoliday) ResolveCalendarFlags(
            DateOnly date,
            Dictionary<string, TimorHolidayDay> holidayMap)
        {
            var key = date.ToString("MM-dd");
            if (holidayMap.TryGetValue(key, out var special))
                return (!special.holiday, special.holiday);

            var isWeekend = date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday;
            return (!isWeekend, false);
        }

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private class TimorYearResponse
        {
            public int code { get; set; }
            public Dictionary<string, TimorHolidayDay> holiday { get; set; }
        }

        private class TimorHolidayDay
        {
            public bool holiday { get; set; }
            public string name { get; set; }
            public string date { get; set; }
        }

        #endregion
    }
}
