using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 设备状态聚合任务
    /// </summary>
    [DisallowConcurrentExecution]
    public class AggEqStatusTask : IJob
    {
        private readonly ILogger<AggEqStatusTask> _Logger;
        private readonly ScutumContext _DbContext;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="context"></param>
        public AggEqStatusTask(ILogger<AggEqStatusTask> logger, ScutumContext context)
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
                AggregateEqStatusDaily();
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError("AggEqStatusTask Fail Message (" + ex.Message + ") , InnerMessage (" + (ex.InnerException == null ? "" : ex.InnerException.Message) + ")");
                return Task.CompletedTask;
            }
        }

        private void AggregateEqStatusDaily()
        {
            try
            {
                var currentDateTime = DateTime.Now.ToLocalTime();
                var currentDate = DateOnly.FromDateTime(currentDateTime);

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

                // 获取设备的状态参数
                var digitalIds = eqs.Select(a => a.DigitalEntityId).Distinct().ToList();
                var eqStatusTags = _DbContext.DigitalEntityParamItem.Include(a => a.Param).Where(a => digitalIds.Contains(a.DigitalEntityId) && a.Param.ParamCode == "EquipmentStatus").ToList();

                // 如果设备状态参数不存在，则退出
                if (eqStatusTags == null || eqStatusTags.Count <= 0)
                    return;

                // 去实时数据库获取状态的记录
                var start = currentDateTime.AddDays(-1).ToUniversalTime();
                var end = currentDateTime.ToUniversalTime();
                var eqStatusTagIds = eqStatusTags.Select(a => a.TagId).Distinct().ToList();

                var dataResults = (from a in _DbContext.ts_tag_orig.AsNoTracking()
                                   where a.timestamp > start && a.timestamp <= end && eqStatusTagIds.Contains(a.tagid)
                                   orderby a.timestamp
                                   select new
                                   {
                                       a.timestamp,
                                       a.tagid,
                                       a.tagvalue
                                   }).ToList();

                // 如果查询结果集不存在，则退出
                if (dataResults == null || dataResults.Count <= 0)
                    return;

                // 获取每个设备在聚合表的最新的一条记录
                foreach (var eq in eqs)
                {
                    var eqStatusTag = eqStatusTags.FirstOrDefault(a => a.DigitalEntityId == eq.DigitalEntityId);
                    if (eqStatusTag != null)
                    {
                        var last = _DbContext.EqStatusConcat.Where(a => a.EqId == eq.EqId).OrderByDescending(a => a.Id).FirstOrDefault();
                        // 如果不存在，则插入当前的查到的第一条状态
                        if (last == null)
                        {
                            // 获取该设备在实时数据库里的最新的一条状态数据
                            var record = dataResults.Where(a => a.tagid == eqStatusTag.TagId).OrderByDescending(a => a.timestamp).FirstOrDefault();
                            if (record != null)
                            {
                                var eqStatus = new EqStatusConcat()
                                {
                                    Id = 0,
                                    EqId = eq.EqId,
                                    StatsDate = currentDate,
                                    EqRunningStatus = Convert.ToInt32(record.tagvalue),
                                    PeriodBeginDt = currentDateTime,
                                    PeriodEndDt = currentDateTime,
                                };
                                _DbContext.EqStatusConcat.Add(eqStatus);
                                _DbContext.SaveChanges();
                            }
                        }
                        else
                        {
                            var records = dataResults.Where(a => a.tagid == eqStatusTag.TagId && a.timestamp > last.PeriodEndDt.ToUniversalTime()).OrderBy(a => a.timestamp).ToList();
                            if (records == null || records.Count <= 0)
                            {
                                // 没有新的记录产生，表示状态相同，修改记录的结束时间为当前时间
                                // 判断当前是否跨天
                                if (currentDate > last.StatsDate)
                                {
                                    last.PeriodEndDt = last.StatsDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).AddDays(1).AddTicks(-1);
                                    _DbContext.SaveChanges();

                                    var eqStatus = new EqStatusConcat()
                                    {
                                        Id = 0,
                                        EqId = eq.EqId,
                                        StatsDate = last.StatsDate.AddDays(1),
                                        EqRunningStatus = last.EqRunningStatus,
                                        PeriodBeginDt = last.StatsDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).AddDays(1),
                                        PeriodEndDt = currentDateTime,
                                    };
                                    _DbContext.EqStatusConcat.Add(eqStatus);
                                    _DbContext.SaveChanges();
                                }
                                else
                                {
                                    last.PeriodEndDt = currentDateTime;
                                    _DbContext.SaveChanges();
                                }
                            }
                            else
                            {
                                foreach (var record in records)
                                {
                                    if (last.EqRunningStatus == Convert.ToInt32(record.tagvalue))
                                    {
                                        // 判断时间有没有跨天，如果时间跨天了，则先修改当前最新一条记录的结束时间，再创建新日期的一条记录
                                        if (DateOnly.FromDateTime(record.timestamp.ToLocalTime()) > last.StatsDate)
                                        {
                                            // 状态相同，修改记录的结束时间
                                            last.PeriodEndDt = last.StatsDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).AddDays(1).AddTicks(-1);
                                            _DbContext.SaveChanges();

                                            var eqStatus = new EqStatusConcat()
                                            {
                                                Id = 0,
                                                EqId = eq.EqId,
                                                StatsDate = last.StatsDate.AddDays(1),
                                                EqRunningStatus = Convert.ToInt32(record.tagvalue),
                                                PeriodBeginDt = last.StatsDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).AddDays(1),
                                                PeriodEndDt = record.timestamp.ToLocalTime(),
                                            };
                                            _DbContext.EqStatusConcat.Add(eqStatus);
                                            _DbContext.SaveChanges();

                                            last = eqStatus;
                                        }
                                        else
                                        {
                                            // 状态相同，修改记录的结束时间为当前时间
                                            last.PeriodEndDt = currentDateTime;
                                            _DbContext.SaveChanges();
                                        }
                                    }
                                    else
                                    {
                                        // 如果时间跨天了，则再创建新的一条记录
                                        if (DateOnly.FromDateTime(record.timestamp.ToLocalTime()) > last.StatsDate)
                                        {
                                            // 状态不相同，修改记录结束时间的同时，插入一条新的记录，并将Last修改为新增的记录
                                            last.PeriodEndDt = last.StatsDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).AddDays(1).AddTicks(-1);
                                            _DbContext.SaveChanges();

                                            var eqStatus1 = new EqStatusConcat()
                                            {
                                                Id = 0,
                                                EqId = eq.EqId,
                                                StatsDate = last.StatsDate.AddDays(1),
                                                EqRunningStatus = last.EqRunningStatus,
                                                PeriodBeginDt = last.StatsDate.ToDateTime(TimeOnly.MinValue, DateTimeKind.Local).AddDays(1),
                                                PeriodEndDt = record.timestamp.ToLocalTime(),
                                            };
                                            _DbContext.EqStatusConcat.Add(eqStatus1);
                                            _DbContext.SaveChanges();

                                            var eqStatus2 = new EqStatusConcat()
                                            {
                                                Id = 0,
                                                EqId = eq.EqId,
                                                StatsDate = last.StatsDate.AddDays(1),
                                                EqRunningStatus = Convert.ToInt32(record.tagvalue),
                                                PeriodBeginDt = record.timestamp.ToLocalTime(),
                                                PeriodEndDt = record.timestamp.ToLocalTime(),
                                            };
                                            _DbContext.EqStatusConcat.Add(eqStatus2);
                                            _DbContext.SaveChanges();

                                            last = eqStatus2;
                                        }
                                        else
                                        {
                                            // 状态不相同，修改记录结束时间的同时，插入一条新的记录，并将Last修改为新增的记录
                                            last.PeriodEndDt = record.timestamp.ToLocalTime();
                                            _DbContext.SaveChanges();

                                            var eqStatus = new EqStatusConcat()
                                            {
                                                Id = 0,
                                                EqId = eq.EqId,
                                                StatsDate = last.StatsDate,
                                                EqRunningStatus = Convert.ToInt32(record.tagvalue),
                                                PeriodBeginDt = record.timestamp.ToLocalTime(),
                                                PeriodEndDt = record.timestamp.ToLocalTime(),
                                            };
                                            _DbContext.EqStatusConcat.Add(eqStatus);
                                            _DbContext.SaveChanges();

                                            last = eqStatus;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
