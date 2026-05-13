using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.Data.Models;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 设备产出的聚合任务
    /// </summary>
    [DisallowConcurrentExecution]
    public class AggEqOutputTask : IJob
    {
        private readonly ILogger<AggEqOutputTask> _Logger;
        private readonly ScutumContext _DbContext;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="context"></param>
        public AggEqOutputTask(ILogger<AggEqOutputTask> logger, ScutumContext context)
        {
            _Logger = logger;
            _DbContext = context;
        }

        /// <summary>
        /// 使用 Quartz.NET 框架的任务（Job）执行方法
        /// </summary>
        /// <param name="context">Quartz.NET 提供的任务执行上下文</param>
        /// <returns></returns>
        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                AggregateEqOutputDaily();
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError("AggEqOutputTask Fail Message (" + ex.Message + ") , InnerMessage (" + (ex.InnerException == null ? "" : ex.InnerException.Message) + ")");
                return Task.CompletedTask;
            }
        }

        private void AggregateEqOutputDaily()
        {
            try
            {
                var currentDateTime = DateTime.Now.ToLocalTime();
                var currentDate = FloorToHalfHour(currentDateTime);

                // 获取当前启用的所有设备
                var eqs = (from a in _DbContext.Eq.AsNoTracking()
                           where a.IsEnable == true
                           select new
                           {
                               a.EqId,
                               a.DigitalEntityId,
                           }).ToList();

                // 如果设备不存在，则退出
                if (eqs == null || eqs.Count <= 0)
                    return;

                // 在聚合表里面查看当前时间节点的设备记录是否存在
                foreach (var eq in eqs)
                {
                    if (!_DbContext.EqHhrAgg.Any(m => m.EqId == eq.EqId && m.StatsDateTime == currentDate))
                    {
                        var eqOutput = new EqHhrAgg()
                        {
                            Id = 0,
                            EqId = eq.EqId,
                            StatsDate = DateOnly.FromDateTime(currentDate),
                            StatsDateTime = currentDate,
                            OutputValue = 0,
                            CycleTime = 0,
                            LastUpdateDateTime = currentDate,
                        };
                        _DbContext.EqHhrAgg.Add(eqOutput);
                        _DbContext.SaveChanges();
                    }
                }

                // 获取设备的产量参数
                var digitalIds = eqs.Select(a => a.DigitalEntityId).Distinct().ToList();
                var eqOutputTags = _DbContext.DigitalEntityParamItem.Include(a => a.Param).Where(a => digitalIds.Contains(a.DigitalEntityId) && a.Param.ParamCode == "CycleCount").ToList();

                // 如果设备产出参数不存在，则退出
                if (eqOutputTags == null || eqOutputTags.Count <= 0)
                    return;

                // 去实时数据库获取产量的记录
                var sql = "";
                var tagIds = eqOutputTags.Select(a => a.TagId).Distinct().ToList();
                var start = currentDateTime.AddDays(-1).ToUniversalTime();
                var end = currentDateTime.ToUniversalTime();

                // 拼接Sql语句
                if (tagIds != null && tagIds.Count > 0)
                {
                    // 在 tagIds 完全受控且为数字时使用
                    var condition = "(" + string.Join(", ", tagIds) + ")";

                    // 直接使用sql语句查询，直接计算出与上一条记录的差值
                    sql = @"select
                                ""timestamp"",
                                tagid,
                                tagvalue, 
                                lag(tagvalue) over (partition by tagid order by ""timestamp"") as pretagvalue
                            from ts_tag_orig
                            where tagid in " + condition + @"
                            and tagvalue <> '0'
                            and ""timestamp"" > {0}
                            and ""timestamp"" < {1}
                            order by ""timestamp""";
                }

                // 查询结果集
                var dataResults = _DbContext.Database.SqlQueryRaw<tagValueDto>(sql, start, end).ToList();

                // 如果查询结果集不存在，则退出
                if (dataResults == null || dataResults.Count <= 0)
                    return;

                // 定时任务，每5分钟执行一次，避免出现上条记录最后一条记录丢失的问题
                var preSummarys = _DbContext.EqHhrAgg.Where(m => m.StatsDateTime == currentDate.AddMinutes(-30)).ToList();
                foreach (var preSummary in preSummarys)
                {
                    var digital = eqs.FirstOrDefault(a => a.EqId == preSummary.EqId);
                    if (digital != null)
                    {
                        var eqOutputTag = eqOutputTags.FirstOrDefault(a => a.DigitalEntityId == digital.DigitalEntityId);
                        if (eqOutputTag != null)
                        {
                            var lastUpdateDateTime = preSummary.LastUpdateDateTime;
                            var records = dataResults.Where(a => a.tagid == eqOutputTag.TagId && a.timestamp > lastUpdateDateTime.ToUniversalTime() && a.timestamp < currentDate.ToUniversalTime()).OrderBy(a => a.timestamp).ToList();

                            decimal outputValue = 0;
                            foreach (var record in records)
                            {
                                if (record.pretagvalue == null)
                                    continue;

                                if (record.pretagvalue != null && Convert.ToInt32(record.tagvalue) - Convert.ToInt32(record.pretagvalue) <= 0)
                                    continue;

                                outputValue += (Convert.ToInt32(record.tagvalue) - Convert.ToInt32(record.pretagvalue));

                                preSummary.LastUpdateDateTime = record.timestamp.ToLocalTime();
                            }

                            TimeSpan diff = preSummary.LastUpdateDateTime - preSummary.StatsDateTime;
                            decimal totalSeconds = (decimal)diff.TotalSeconds;

                            // 为0表示没有生产
                            preSummary.OutputValue = preSummary.OutputValue + outputValue;
                            preSummary.CycleTime = preSummary.OutputValue == 0 ? 0 : totalSeconds / preSummary.OutputValue;
                            _DbContext.SaveChanges();
                        }
                    }
                }

                // 插入新一条时间的记录
                var summarys = _DbContext.EqHhrAgg.Where(m => m.StatsDateTime == currentDate).ToList();
                foreach (var summary in summarys)
                {
                    var digital = eqs.FirstOrDefault(a => a.EqId == summary.EqId);
                    if (digital != null)
                    {
                        var eqOutputTag = eqOutputTags.FirstOrDefault(a => a.DigitalEntityId == digital.DigitalEntityId);
                        if (eqOutputTag != null)
                        {
                            var lastUpdateDateTime = summary.LastUpdateDateTime;
                            var records = dataResults.Where(a => a.tagid == eqOutputTag.TagId && a.timestamp > lastUpdateDateTime.ToUniversalTime()).OrderBy(a => a.timestamp).ToList();

                            decimal outputValue = 0;
                            foreach (var record in records)
                            {
                                if (record.pretagvalue == null)
                                    continue;

                                if (record.pretagvalue != null && Convert.ToInt32(record.tagvalue) - Convert.ToInt32(record.pretagvalue) <= 0)
                                    continue;

                                outputValue += (Convert.ToInt32(record.tagvalue) - Convert.ToInt32(record.pretagvalue));

                                summary.LastUpdateDateTime = record.timestamp.ToLocalTime();
                            }

                            TimeSpan diff = summary.LastUpdateDateTime - summary.StatsDateTime;
                            decimal totalSeconds = (decimal)diff.TotalSeconds;

                            // 为0表示没有生产
                            summary.OutputValue = summary.OutputValue + outputValue;
                            summary.CycleTime = summary.OutputValue == 0 ? 0 : totalSeconds / summary.OutputValue;
                            _DbContext.SaveChanges();
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        private DateTime FloorToHalfHour(DateTime dt)
        {
            int totalMinutes = dt.Hour * 60 + dt.Minute;
            int flooredMinutes = totalMinutes / 30 * 30;
            return new DateTime(dt.Year, dt.Month, dt.Day, flooredMinutes / 60, flooredMinutes % 60, 0);
        }

        /// <summary>
        /// 设备产出的映射对象
        /// </summary>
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
    }
}
