using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.Data.Dtos;
using Scutum.Data.Models;

namespace Scutum.Api.Tasks
{
    [DisallowConcurrentExecution]
    public class AggEnergyConsTask : IJob
    {
        private readonly ILogger<AggEnergyConsTask> _Logger;
        private readonly ScutumContext _DbContext;

        public AggEnergyConsTask(ILogger<AggEnergyConsTask> logger, ScutumContext context)
        {
            _Logger = logger;
            _DbContext = context;
        }

        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                //AggregateEnergyConsumptionDaily();
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError("HandleEnergyConsSummaryTask ִ���쳣��Message(" + ex.Message + "),InnerMessage(" + ex.InnerException == null ? "" : ex.InnerException.Message + ")");
                return Task.CompletedTask;
            }
        }

        //private void AggregateEnergyConsumptionDaily()
        //{
        //    try
        //    {
        //        var currentDateTime = DateTime.Now.ToLocalTime();
        //        var currentDate = FloorToHalfHour(currentDateTime);

        //        //获取所有启用的电表（并关联数字实体）
        //        var meters = (from a in _DbContext.Meter.AsNoTracking()
        //                      join b in _DbContext.MeterToDe.AsNoTracking() on a.MeterId equals b.MeterId
        //                      where a.IsEnable == true
        //                      select new
        //                      {
        //                          a.MeterId,
        //                          b.DigitalEntityId,
        //                      }).ToList();

        //        //遍历电表，如果当天没有Summary记录则创建
        //        var currentDateOnly = DateOnly.FromDateTime(currentDate);
        //        foreach (var meter in meters)
        //        {
        //            if (!_DbContext.DagEnergyConsHhr.Any(m => m.MeterId == meter.MeterId && m.StatsDate == currentDateOnly))
        //            {
        //                var energyCons = new DagEnergyConsHhr()
        //                {
        //                    Id = 0,
        //                    MeterId = meter.MeterId,
        //                    StatsDate = currentDateOnly,
        //                    StatsPeriodSt = currentDate,
        //                    StatsPeriodEt = currentDate,
        //                    StatsValue = 0
        //                };
        //                _DbContext.DagEnergyConsHhr.Add(energyCons);
        //                _DbContext.SaveChanges();
        //            }
        //        }

        //        //获取电表关联的能耗采集参数
        //        var digitalIDs = meters.Select(a => a.DigitalEntityId).Distinct().ToList();
        //        var meterTags = _DbContext.DigitalEntityParamItem.Include(a => a.Param).Where(a => digitalIDs.Contains(a.DigitalEntityId) && a.Param.ParamCode == "ElectricEnergy").ToList();

        //        if (meterTags == null || meterTags.Count <= 0)
        //            return;

        //        var start = currentDateTime.AddDays(-1).ToString("O");
        //        var end = currentDateTime.ToString("O");

        //        //构建SQL查询采集数据
        //        var sql = "";
        //        var tagIds = meterTags.Select(a => a.TagId).ToList();
        //        if (tagIds != null && tagIds.Count > 0)
        //        {
        //            var condition = "(";
        //            foreach (var tagId in tagIds)
        //            {
        //                condition += tagId + ",";
        //            }
        //            condition = condition.TrimEnd(',');
        //            condition += ")";

        //            //根据Tag获取时间范围内的采集数据
        //            sql = @"select
        //                        ""timestamp"" AT TIME ZONE 'Asia/Shanghai' AS ""timestamp"",
        //                        tagId,
        //                        tagvalue, 
        //           	            lag(tagvalue) over (partition by tagid order by ""timestamp"") as pretagvalue
        //                    from ts_tag_original
        //                    where tagid in " + condition + @" and ""timestamp"" > '" + start + @"' and ""timestamp"" < '" + end + @"'
        //                    order by ""timestamp""";
        //        }

        //        if (sql == "")
        //            return;

        //        var dataResults = _DbContext.Database.SqlQueryRaw<TagValueDto>(sql).ToList();

        //        //获取上一天的Summary
        //        var preDateOnly = DateOnly.FromDateTime(currentDate.AddDays(-1));
        //        var preSummarys = _DbContext.DagEnergyConsHhr.Where(m => m.StatsDate == preDateOnly).ToList();
        //        foreach (var preSummary in preSummarys)
        //        {
        //            var digital = meters.FirstOrDefault(a => a.MeterId == preSummary.MeterId);
        //            if (digital != null)
        //            {
        //                var meterTag = meterTags.FirstOrDefault(a => a.DigitalEntityId == digital.DigitalEntityId);
        //                if (meterTag != null)
        //                {
        //                    var lastUpdateDateTime = preSummary.StatsPeriodEt;
        //                    var records = dataResults.Where(a => a.TagId == meterTag.TagId && a.Timestamp > lastUpdateDateTime && a.Timestamp < currentDate).OrderBy(a => a.timestamp).ToList();

        //                    foreach (var record in records)
        //                    {
        //                        if (record.PreTagValue == null)
        //                            continue;

        //                        if (record.PreTagValue != null && (Convert.ToDecimal(record.TagValue) - Convert.ToDecimal(record.PreTagValue)) <= 0)
        //                            continue;

        //                        preSummary.StatsValue += (Convert.ToDecimal(record.TagValue) - Convert.ToDecimal(record.PreTagValue));
        //                        preSummary.StatsPeriodEt = record.timestamp;
        //                        _DbContext.SaveChanges();
        //                    }
        //                }
        //            }
        //        }

        //        //获取当前日期的Summary
        //        var summarys = _DbContext.DagEnergyConsHhr.Where(m => m.StatsDate == currentDateOnly).ToList();
        //        foreach (var summary in summarys)
        //        {
        //            var digital = meters.FirstOrDefault(a => a.MeterId == summary.MeterId);
        //            if (digital != null)
        //            {
        //                var meterTag = meterTags.FirstOrDefault(a => a.DigitalEntityId == digital.DigitalEntityId);
        //                if (meterTag != null)
        //                {
        //                    var lastUpdateDateTime = summary.StatsPeriodEt;
        //                    var records = dataResults.Where(a => a.TagId == meterTag.TagId && a.Timestamp > lastUpdateDateTime).OrderBy(a => a.timestamp).ToList();

        //                    foreach (var record in records)
        //                    {
        //                        if (record.PreTagValue == null)
        //                            continue;

        //                        if (record.PreTagValue != null && (Convert.ToDecimal(record.TagValue) - Convert.ToDecimal(record.PreTagValue)) <= 0)
        //                            continue;

        //                        summary.StatsValue += (Convert.ToDecimal(record.TagValue) - Convert.ToDecimal(record.PreTagValue));
        //                        summary.StatsPeriodEt = record.timestamp;
        //                        _DbContext.SaveChanges();
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw;
        //    }
        //}

        private DateTime FloorToHalfHour(DateTime dt)
        {
            // 计算从00:00开始的总分钟数
            int totalMinutes = dt.Hour * 60 + dt.Minute;

            // 向下取整到最近的30分钟
            int flooredMinutes = (totalMinutes / 30) * 30; // 整除后乘以30得到向下取整的分钟数

            // 构造新的DateTime，秒数设为0
            return new DateTime(dt.Year, dt.Month, dt.Day, flooredMinutes / 60, flooredMinutes % 60, 0);
        }
    }
}
