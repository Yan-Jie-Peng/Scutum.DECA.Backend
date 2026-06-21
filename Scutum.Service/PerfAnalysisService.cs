using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;
using Scutum.IService;

namespace Scutum.Service
{
    public class PerfAnalysisService : IPerfAnalysisService
    {
        private readonly ScutumContext _DbContext;
        private readonly IOptions<AppSettingArgs> _Appsetting;
        private readonly IHttpContextAccessor _HttpContext;

        public PerfAnalysisService(ScutumContext context, IOptions<AppSettingArgs> settings, IHttpContextAccessor httpContext)
        {
            _DbContext = context;
            _Appsetting = settings;
            _HttpContext = httpContext;
        }

        #region 设备相关

        public List<DailyOeeDto> GetWorkCenterOeeRate(int workCenterId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                List<DailyOeeDto> dailyOees = new List<DailyOeeDto>();

                var workUnit = _DbContext.WorkUnit.Where(a => a.WorkCenterId == workCenterId).OrderByDescending(a => a.WorkUnitCode).FirstOrDefault();
                if (workUnit != null)
                {
                    var eqUnit = _DbContext.EqUnitAsgmt.Where(a => a.IsHost == true && a.WorkUnitId == workUnit.WorkUnitId).FirstOrDefault();
                    if (eqUnit != null)
                    {
                        var statusResults = _DbContext.EqStatusConcat.Where(a => a.StatsDate >= DateOnly.FromDateTime(beginDateTime) && a.StatsDate <= DateOnly.FromDateTime(endDateTime) && a.EqId == eqUnit.EqId).ToList();
                        for (DateTime current = beginDateTime; current <= endDateTime; current = current.AddDays(1))
                        {
                            DateOnly currentDate = DateOnly.FromDateTime(current);
                            double currentOee = 0;
                            double idlingDuration = 0;
                            double runningDuration = 0;
                            double failedDuration = 0;
                            var results = statusResults.Where(a => a.StatsDate == currentDate && a.EqId == eqUnit.EqId).ToList();
                            foreach (var result in results)
                            {
                                if (result.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                                {
                                    var idlingSpan = result.PeriodEndDt - result.PeriodBeginDt;
                                    idlingDuration += idlingSpan.TotalSeconds;
                                }
                                else if (result.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                                {
                                    var runningSpan = result.PeriodEndDt - result.PeriodBeginDt;
                                    runningDuration += runningSpan.TotalSeconds;
                                }
                                else if (result.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                                {
                                    var failedSpan = result.PeriodEndDt - result.PeriodBeginDt;
                                    failedDuration += failedSpan.TotalSeconds;
                                }
                            }

                            if ((idlingDuration + runningDuration + failedDuration) > 0)
                            {
                                currentOee = runningDuration / (idlingDuration + runningDuration + failedDuration);
                            }

                            dailyOees.Add(new DailyOeeDto()
                            {
                                Day = currentDate,
                                OeeRate = currentOee,
                            });
                        }
                    }
                }

                return dailyOees;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<DailyOeeDto> GetEqOeeRate(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                List<DailyOeeDto> dailyOees = new List<DailyOeeDto>();

                var eq = _DbContext.Eq.Find(eqId);
                if (eq == null)
                    throw new Exception("设备不存在，请检查");

                var statusResults = _DbContext.EqStatusConcat.Where(a => a.StatsDate >= DateOnly.FromDateTime(beginDateTime) && a.StatsDate <= DateOnly.FromDateTime(endDateTime) && a.EqId == eq.EqId).ToList();
                for (DateTime current = beginDateTime; current <= endDateTime; current = current.AddDays(1))
                {
                    DateOnly currentDate = DateOnly.FromDateTime(current);
                    double currentOee = 0;
                    double idlingDuration = 0;
                    double runningDuration = 0;
                    double failedDuration = 0;
                    var results = statusResults.Where(a => a.StatsDate == currentDate && a.EqId == eq.EqId).ToList();
                    foreach (var result in results)
                    {
                        if (result.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                        {
                            var idlingSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            idlingDuration += idlingSpan.TotalSeconds;
                        }
                        else if (result.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                        {
                            var runningSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            runningDuration += runningSpan.TotalSeconds;
                        }
                        else if (result.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                        {
                            var failedSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            failedDuration += failedSpan.TotalSeconds;
                        }
                    }

                    if ((idlingDuration + runningDuration + failedDuration) > 0)
                    {
                        currentOee = runningDuration / (idlingDuration + runningDuration + failedDuration);
                    }

                    dailyOees.Add(new DailyOeeDto()
                    {
                        Day = currentDate,
                        OeeRate = currentOee,
                    });
                }

                return dailyOees;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<OutputAndCtDto> GetWorkCenterOutputAndCtRate(int workCenterId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                List<OutputAndCtDto> outputAndCtDtos = new List<OutputAndCtDto>();

                var workUnit = _DbContext.WorkUnit.Where(a => a.WorkCenterId == workCenterId).OrderByDescending(a => a.WorkUnitCode).FirstOrDefault();
                if (workUnit != null)
                {
                    var eqUnit = _DbContext.EqUnitAsgmt.Where(a => a.IsHost == true && a.WorkUnitId == workUnit.WorkUnitId).FirstOrDefault();
                    if (eqUnit != null)
                    {
                        var workShifts = _DbContext.WorkShift.ToList();

                        var results = _DbContext.EqHhrAgg.Where(a => a.EqId == eqUnit.EqId && a.StatsDate >= DateOnly.FromDateTime(beginDateTime) && a.StatsDate < DateOnly.FromDateTime(endDateTime)).ToList();
                        for (DateTime current = beginDateTime; current <= endDateTime; current = current.AddDays(1))
                        {
                            DateTime begin = current;
                            DateTime end = current.AddDays(1);

                            if (workShifts != null && workShifts.Count > 0)
                            {
                                var qty = 0m;
                                var ct = 0m;

                                // 按照班次进行汇总
                                foreach (var workShift in workShifts)
                                {
                                    // 如果跨天了，则结束时间为第二天
                                    if (workShift.IsCrossDay == 1)
                                    {
                                        begin = DateOnly.FromDateTime(current).ToDateTime(workShift.StartTime);
                                        end = DateOnly.FromDateTime(current.AddDays(1)).ToDateTime(workShift.EndTime);
                                    }
                                    else
                                    {
                                        begin = DateOnly.FromDateTime(current).ToDateTime(workShift.StartTime);
                                        end = DateOnly.FromDateTime(current).ToDateTime(workShift.EndTime);
                                    }

                                    var cycleCount = results.Where(x => x.EqId == eqUnit.EqId && x.StatsDateTime >= begin && x.StatsDateTime < end).Sum(a => a.OutputValue);
                                    var cycleTime = results.Where(x => x.EqId == eqUnit.EqId && x.StatsDateTime >= begin && x.StatsDateTime < end).Sum(a => a.CycleTime);
                                    qty += cycleCount;
                                    ct += cycleTime;
                                }

                                var outputAndCtDto = new OutputAndCtDto();
                                outputAndCtDto.Day = DateOnly.FromDateTime(begin);
                                outputAndCtDto.CycleCount = qty;
                                outputAndCtDto.Ct = qty == 0 ? 0 : (ct / qty);

                                outputAndCtDtos.Add(outputAndCtDto);
                            }
                            else
                            {
                                var outputResults = results.Where(x => x.StatsDate == DateOnly.FromDateTime(begin)).ToList();
                                if (outputResults != null && outputResults.Count > 0)
                                {
                                    // 产量
                                    var qty = outputResults.Sum(a => a.OutputValue);

                                    // CT
                                    var ct = outputResults.Sum(a => a.CycleTime) / outputResults.Count;

                                    var outputAndCtDto = new OutputAndCtDto();
                                    outputAndCtDto.Day = DateOnly.FromDateTime(begin);
                                    outputAndCtDto.CycleCount = qty;
                                    outputAndCtDto.Ct = ct;

                                    outputAndCtDtos.Add(outputAndCtDto);
                                }
                            }
                        }
                    }
                }

                return outputAndCtDtos;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public List<OutputAndCtDto> GetEqOutputAndCtRate(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                List<OutputAndCtDto> outputAndCtDtos = new List<OutputAndCtDto>();

                var results = _DbContext.EqHhrAgg.Where(a => a.EqId == eqId && a.StatsDate >= DateOnly.FromDateTime(beginDateTime) && a.StatsDate < DateOnly.FromDateTime(endDateTime)).ToList();

                if (results != null && results.Count > 0)
                {
                    for (DateTime current = beginDateTime; current <= endDateTime; current = current.AddDays(1))
                    {
                        DateOnly currentDate = DateOnly.FromDateTime(current);

                        var outputResults = results.Where(x => x.StatsDate == currentDate).ToList();
                        if (outputResults != null && outputResults.Count > 0)
                        {
                            // 产量
                            var qty = outputResults.Sum(a => a.OutputValue);

                            // CT
                            var ct = outputResults.Sum(a => a.CycleTime) / outputResults.Count;

                            var outputAndCtDto = new OutputAndCtDto();
                            outputAndCtDto.Day = currentDate;
                            outputAndCtDto.CycleCount = qty;
                            outputAndCtDto.Ct = ct;

                            outputAndCtDtos.Add(outputAndCtDto);
                        }
                    }
                }

                return outputAndCtDtos;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<EqCrossSectionalDataDto> GetEqCrossSectionalDataList(int eqId, int eqParamTypeId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var eq = _DbContext.Eq.AsNoTracking().FirstOrDefault(a => a.EqId == eqId);
                if (eq == null)
                    return null;

                // 根据设备ID以及参数类型ID获取设备参数列表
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

                // 存在性检查
                if (paramItems == null || paramItems.Count <= 0)
                    return null;

                // 判断是否存在CycleCount的参数
                // 获取设备的产量参数
                var eqOutputTag = _DbContext.DigitalEntityParamItem.Include(a => a.Param).Where(a => a.DigitalEntityId == eq.DigitalEntityId && a.Param.ParamCode == "CycleCount").FirstOrDefault();
                if (eqOutputTag == null)
                    return null;

                // 获取时间段内的产量数据
                beginDateTime = beginDateTime.ToUniversalTime();
                endDateTime = endDateTime.ToUniversalTime();
                var cycleCounts = _DbContext.ts_tag_orig.Where(a => a.tagid == eqOutputTag.TagId && a.timestamp >= beginDateTime && a.timestamp <= endDateTime).OrderByDescending(a => a.timestamp).Take(100).Select(a => new { a.timestamp, a.tagvalue }).ToList();

                // 准备批量查询所需的参数
                var targetTagIds = paramItems.Select(a => a.TagId).Distinct().ToList();

                // 3. 构造批量查询参数
                // 我们需要查询的组合：每个 cycleCount 的时间点 * 每个目标 TagId
                var queryInputs = cycleCounts.SelectMany(c => targetTagIds.Select(t => new
                {
                    AnchorTime = c.timestamp,
                    TargetTagId = t
                })).ToList();

                // 将输入数据序列化为 JSON，传递给 PostgreSQL
                // 结构示例：[{"AnchorTime":"2023-01-01T10:00:00Z", "TargetTagId":101}, ...]
                var jsonInput = System.Text.Json.JsonSerializer.Serialize(queryInputs);

                // 4. 编写针对 TimescaleDB/PostgreSQL 的高效 SQL
                // 核心逻辑：
                // 1. 使用 jsonb_to_recordset 将 JSON 字符串转换为临时表 (input_data)
                // 2. 使用 LATERAL JOIN 对 input_data 的每一行，去 ts_tag_orig 查找 < AnchorTime 的最新记录
                string sql = @"
                            SELECT 
                                input.""AnchorTime"" AS ""AnchorTime"",   -- 输入列名匹配 JSON，输出别名匹配 C#
                                input.""TargetTagId"" AS ""TagId"",       -- 输入列名匹配 JSON，输出别名匹配 C#
                                data.tagvalue,
                                data.timestamp
                            FROM jsonb_to_recordset(@p0::jsonb) AS input(""AnchorTime"" timestamptz, ""TargetTagId"" int)
                            LEFT JOIN LATERAL (
                                SELECT tagvalue, timestamp
                                FROM ts_tag_orig
                                WHERE tagid = input.""TargetTagId""       -- 引用时也要用双引号
                                    AND timestamp <= input.""AnchorTime""    -- 引用时也要用双引号
                                    ORDER BY timestamp DESC
                                LIMIT 1
                            ) data ON true;";

                // 执行查询
                // 注意：SqlQueryRaw 需要映射到具体的 DTO 类
                var rawData = _DbContext.Database.SqlQueryRaw<TagValueBatchDto>(sql, jsonInput).ToList();

                // 5. 内存组装
                // 建立字典加速查找：Key = (AnchorTime, TagId)
                var dataMap = rawData.ToDictionary(
                    x => new { Time = x.AnchorTime, TagId = x.TagId },
                    x => x
                );

                var result = new List<EqCrossSectionalDataDto>();

                foreach (var cycle in cycleCounts)
                {
                    var dto = new EqCrossSectionalDataDto
                    {
                        CycleCount = Convert.ToDecimal(cycle.tagvalue),
                        Timestamp = cycle.timestamp.ToLocalTime(),
                        EqParamItem = new List<EqParamItemDto>()
                    };

                    // 处理返回结果
                    foreach (var param in paramItems)
                    {
                        var key = new { Time = cycle.timestamp, TagId = param.TagId };

                        if (dataMap.TryGetValue(key, out var val))
                        {
                            var paramItem = dto.EqParamItem.FirstOrDefault(a => a.ParamId == param.ParamId);
                            if (paramItem == null)
                            {
                                dto.EqParamItem.Add(new EqParamItemDto
                                {
                                    EqId = eqId,
                                    ParamId = param.ParamId,
                                    ParamCode = param.ParamCode,
                                    ParamName = param.ParamName,
                                    TagId = param.TagId,
                                    TagValue = val.tagvalue,
                                    LastUpdateTime = val.timestamp.HasValue
                                        ? val.timestamp.Value.ToLocalTime()
                                        : cycle.timestamp.ToLocalTime()
                                });
                            }
                        }
                    }
                    result.Add(dto);
                }

                return result;
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        public List<DailyOutputDto> GetEqOutputStatistic(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                List<DailyOutputDto> dailyOutputs = new List<DailyOutputDto>();

                List<Eq> eqs = new List<Eq>();
                if (eqId <= 0)
                {
                    eqs = _DbContext.Eq.Where(a => a.IsEnable == true).ToList();

                    if (_HttpContext.HttpContext.Request.Headers.Keys.Contains("Site"))
                    {
                        var value = _HttpContext.HttpContext.Request.Headers["Site"].ToString();
                        if (!string.IsNullOrEmpty(value))
                        {
                            var siteId = Convert.ToInt32(value);
                            var eqsFilter = _DbContext.EqUnitAsgmt
                                .Include(m => m.WorkUnit)
                                .Include(m => m.WorkUnit.WorkCenter)
                                .Include(m => m.WorkUnit.WorkCenter.Area)
                                .Where(m => m.WorkUnit.WorkCenter.Area.SiteId == siteId).Select(m => m.EqId).ToList();
                            eqs = eqs.Where(m => eqsFilter.Contains(m.EqId)).ToList();
                        }
                    }
                }
                else
                {
                    eqs = _DbContext.Eq.Where(a => a.EqId == eqId && a.IsEnable == true).ToList();
                }

                var eqIds = eqs.Select(a => a.EqId).ToList();
                var results = _DbContext.EqHhrAgg.Where(a => eqIds.Contains(a.EqId) && a.StatsDate >= DateOnly.FromDateTime(beginDateTime) && a.StatsDate <= DateOnly.FromDateTime(endDateTime)).ToList();

                var workShifts = _DbContext.WorkShift.ToList();

                // 开始聚合汇总
                if (results != null && results.Count > 0)
                {
                    // 按照时间汇总
                    for (DateTime current = beginDateTime; current <= endDateTime; current = current.AddDays(1))
                    {
                        DateTime begin = current;
                        DateTime end = current.AddDays(1);

                        // 如果建立了班次信息则按照班次进行汇总，没有则按照自然日进行汇总
                        if (workShifts != null && workShifts.Count > 0)
                        {
                            List<EqWorkShiftOutputDto> eqWorkShiftOutputs = new List<EqWorkShiftOutputDto>();

                            // 按照班次进行汇总
                            foreach (var workShift in workShifts)
                            {
                                // 如果跨天了，则结束时间为第二天
                                if (workShift.IsCrossDay == 1)
                                {
                                    begin = DateOnly.FromDateTime(current).ToDateTime(workShift.StartTime);
                                    end = DateOnly.FromDateTime(current.AddDays(1)).ToDateTime(workShift.EndTime);
                                }
                                else
                                {
                                    begin = DateOnly.FromDateTime(current).ToDateTime(workShift.StartTime);
                                    end = DateOnly.FromDateTime(current).ToDateTime(workShift.EndTime);
                                }

                                // 在班次的基础上，按照设备进行汇总
                                List<EqOutputDto> eqOutputs = new List<EqOutputDto>();
                                foreach (var eq in eqs)
                                {
                                    var cycleCount = results.Where(x => x.EqId == eq.EqId && x.StatsDateTime >= begin && x.StatsDateTime < end).Sum(a => a.OutputValue);

                                    eqOutputs.Add(new EqOutputDto()
                                    {
                                        EqId = eq.EqId,
                                        EqCode = eq.EqCode,
                                        EqName = eq.EqName,
                                        CycleCount = cycleCount,
                                    });
                                }

                                // 按照班次进行汇总
                                eqWorkShiftOutputs.Add(new EqWorkShiftOutputDto()
                                {
                                    WorkShiftId = workShift.WorkShiftId,
                                    WorkShiftCode = workShift.WorkShiftCode,
                                    WorkShiftName = workShift.WorkShiftName,
                                    CycleCount = eqOutputs.Sum(a => a.CycleCount),
                                    EqOutput = eqOutputs,
                                });
                            }

                            dailyOutputs.Add(new DailyOutputDto()
                            {
                                Day = DateOnly.FromDateTime(current),
                                CycleCount = eqWorkShiftOutputs.Sum(a => a.CycleCount),
                                EqWorkShiftOutput = eqWorkShiftOutputs,
                            });
                        }
                        else
                        {
                            List<EqWorkShiftOutputDto> eqWorkShiftOutputs = new List<EqWorkShiftOutputDto>();

                            // 在班次的基础上，按照设备进行汇总
                            List<EqOutputDto> eqOutputs = new List<EqOutputDto>();
                            foreach (var eq in eqs)
                            {
                                var cycleCount = results.Where(x => x.EqId == eq.EqId && x.StatsDateTime >= begin && x.StatsDateTime < end).Sum(a => a.OutputValue);

                                eqOutputs.Add(new EqOutputDto()
                                {
                                    EqId = eq.EqId,
                                    EqCode = eq.EqCode,
                                    EqName = eq.EqName,
                                    CycleCount = cycleCount,
                                });
                            }

                            // 按照班次进行汇总
                            eqWorkShiftOutputs.Add(new EqWorkShiftOutputDto()
                            {
                                WorkShiftId = 0,
                                WorkShiftCode = "NaturalDay",
                                WorkShiftName = "自然日",
                                CycleCount = eqOutputs.Sum(a => a.CycleCount),
                                EqOutput = eqOutputs,
                            });
                        }
                    }
                }

                return dailyOutputs;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public OeeDto GetEqOeeStatistic(int eqId, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                List<Eq> eqs = new List<Eq>();
                if (eqId <= 0)
                {
                    eqs = _DbContext.Eq.Where(a => a.IsEnable == true).ToList();
                }
                else
                {
                    eqs = _DbContext.Eq.Where(a => a.EqId == eqId && a.IsEnable == true).ToList();
                }

                var eqIds = eqs.Select(a => a.EqId).ToList();
                var statusResults = _DbContext.EqStatusConcat.Where(a => a.StatsDate >= DateOnly.FromDateTime(beginDateTime) && a.StatsDate <= DateOnly.FromDateTime(endDateTime) && eqIds.Contains(a.EqId)).ToList();

                // 按照时间聚合
                List<DailyOeeDto> dailyOees = new List<DailyOeeDto>();
                for (DateTime current = beginDateTime; current <= endDateTime; current = current.AddDays(1))
                {
                    DateOnly currentDate = DateOnly.FromDateTime(current);
                    double currentOee = 0;
                    double idlingDuration = 0;
                    double runningDuration = 0;
                    double failedDuration = 0;

                    var results = statusResults.Where(a => a.StatsDate == currentDate).ToList();
                    foreach (var result in results)
                    {
                        if (result.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                        {
                            var idlingSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            idlingDuration += idlingSpan.TotalSeconds;
                        }
                        else if (result.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                        {
                            var runningSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            runningDuration += runningSpan.TotalSeconds;
                        }
                        else if (result.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                        {
                            var failedSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            failedDuration += failedSpan.TotalSeconds;
                        }
                    }

                    if ((idlingDuration + runningDuration + failedDuration) > 0)
                    {
                        currentOee = runningDuration / (idlingDuration + runningDuration + failedDuration);
                    }

                    dailyOees.Add(new DailyOeeDto()
                    {
                        Day = currentDate,
                        OeeRate = currentOee,
                    });
                }

                // 按照设备聚合一下
                List<EqOeeDto> eqOees = new List<EqOeeDto>();
                foreach (var eq in eqs)
                {
                    double currentOee = 0;
                    double idlingDuration = 0;
                    double runningDuration = 0;
                    double failedDuration = 0;

                    var results = statusResults.Where(a => a.EqId == eq.EqId).ToList();
                    foreach (var result in results)
                    {
                        if (result.EqRunningStatus == Core.EquipmentStatus.Idling.ToInt32()) // 空闲
                        {
                            var idlingSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            idlingDuration += idlingSpan.TotalSeconds;
                        }
                        else if (result.EqRunningStatus == Core.EquipmentStatus.Running.ToInt32()) // 运行
                        {
                            var runningSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            runningDuration += runningSpan.TotalSeconds;
                        }
                        else if (result.EqRunningStatus == Core.EquipmentStatus.Failed.ToInt32()) // 故障
                        {
                            var failedSpan = result.PeriodEndDt - result.PeriodBeginDt;
                            failedDuration += failedSpan.TotalSeconds;
                        }
                    }

                    if ((idlingDuration + runningDuration + failedDuration) > 0)
                    {
                        currentOee = runningDuration / (idlingDuration + runningDuration + failedDuration);
                    }

                    eqOees.Add(new EqOeeDto()
                    {
                        EqId = eq.EqId,
                        EqCode = eq.EqCode,
                        EqName = eq.EqName,
                        OeeRate = currentOee
                    });
                }

                var oee = new OeeDto()
                {
                    DailyOee = dailyOees,
                    EqOee = eqOees
                };

                return oee;
            }
            catch (Exception)
            {
                throw;
            }
        }

        private class TagValueBatchDto
        {
            public DateTime AnchorTime { get; set; }
            public int TagId { get; set; }
            public string tagvalue { get; set; }
            public DateTime? timestamp { get; set; }
        }

        #endregion

        #region 工单相关

        /// <summary>
        /// 工单产出：时间来自 WorkOrderOpRcd（启动）及工单关闭审计字段；机台来自 WorkOrderAsgmt（支持多条按 RcdTimestamp 切换工作中心/机台）；
        /// 产量来自 ts_tag_orig 的 CycleCount 差分；按自然日、班次汇总，班次下按机台拆分。
        /// </summary>
        public WorkOrderOutputResultDto GetWoOutputById(int workOrderId)
        {
            var wo = _DbContext.WorkOrder.AsNoTracking().FirstOrDefault(w => w.WorkOrderId == workOrderId);
            if (wo == null)
                return null;

            var opRcds = _DbContext.WorkOrderOpRcd.AsNoTracking()
                .Where(t => t.WorkOrderId == workOrderId)
                .ToList();

            var startOp = opRcds
                .Where(t => t.OpType == (int)WorkOrderOpType.Start)
                .OrderBy(t => t.OpDateTime)
                .FirstOrDefault();
            if (startOp == null)
                return null;

            var woStart = startOp.OpDateTime;
            DateTime woEnd;
            bool isRunning;
            if (wo.ClosedAt.HasValue)
            {
                woEnd = wo.ClosedAt.Value;
                isRunning = false;
            }
            else if (wo.WorkOrderStatus == (int)WorkOrderStatus.Closed)
            {
                var closeOp = opRcds
                    .Where(t => t.OpType == (int)WorkOrderOpType.Close)
                    .OrderBy(t => t.OpDateTime)
                    .FirstOrDefault();
                woEnd = closeOp?.OpDateTime ?? DateTime.Now;
                isRunning = false;
            }
            else
            {
                woEnd = DateTime.Now;
                isRunning = true;
            }

            var assignments = _DbContext.WorkOrderCenterAsgmt.AsNoTracking()
                .Where(a => a.WorkOrderId == workOrderId && a.RcdStatus != (int)RcdStatus.Deleted)
                .OrderBy(a => a.RcdTimestamp)
                .ToList();
            if (assignments.Count == 0)
                return null;

            var centerToEqTag = new Dictionary<int, (Eq Eq, int TagId)>();
            foreach (var cid in assignments.Select(a => a.WorkCenterId).Distinct())
            {
                if (!TryResolveHostEqAndCycleTag(cid, out var eq, out var tagId))
                    return null;
                centerToEqTag[cid] = (eq, tagId);
            }

            var tagIds = centerToEqTag.Values.Select(v => v.TagId).Distinct().ToList();
            var tagIdCondition = string.Join(", ", tagIds);

            var woStartUtc = woStart.ToUniversalTime();
            var woEndUtc = woEnd.ToUniversalTime();
            var queryStartUtc = woStartUtc.AddHours(-1);

            var sql = @"
select
    ""timestamp"",
    tagid,
    tagvalue,
    lag(tagvalue) over (partition by tagid order by ""timestamp"") as pretagvalue
from ts_tag_orig
where tagid in (" + tagIdCondition + @")
and tagvalue <> '0'
and ""timestamp"" > {0}
and ""timestamp"" <= {1}
order by ""timestamp""";

            var dataResults = _DbContext.Database.SqlQueryRaw<tagValueDto>(sql, queryStartUtc, woEndUtc).ToList();

            var workShifts = _DbContext.WorkShift.AsNoTracking().OrderBy(s => s.StartTime).ThenBy(s => s.WorkShiftId).ToList();

            var buckets = new Dictionary<(DateOnly Day, int WorkShiftId, int EqId), decimal>();

            var scanDayFrom = DateOnly.FromDateTime(woStart).AddDays(-1);
            var scanDayTo = DateOnly.FromDateTime(woEnd).AddDays(1);

            foreach (var row in dataResults)
            {
                if (row.pretagvalue == null)
                    continue;
                if (!int.TryParse(row.tagvalue, out var cur) || !int.TryParse(row.pretagvalue, out var prev))
                    continue;
                if (cur - prev <= 0)
                    continue;

                var delta = (decimal)(cur - prev);
                var tLocal = row.timestamp.ToLocalTime();
                if (tLocal < woStart || tLocal > woEnd)
                    continue;

                var asgmtAtT = GetWorkOrderAsgmtAt(assignments, tLocal);
                if (asgmtAtT == null)
                    continue;
                if (!centerToEqTag.TryGetValue(asgmtAtT.WorkCenterId, out var eqTag))
                    continue;
                if (row.tagid != eqTag.TagId)
                    continue;

                var eqId = eqTag.Eq.EqId;

                if (workShifts.Count == 0)
                {
                    // 无班次：按本地时区自然日（日历日）汇总
                    var dOnly = DateOnly.FromDateTime(tLocal);
                    var key0 = (dOnly, 0, eqId);
                    buckets.TryGetValue(key0, out var acc);
                    buckets[key0] = acc + delta;
                    continue;
                }

                for (var day = scanDayFrom; day <= scanDayTo; day = day.AddDays(1))
                {
                    foreach (var shift in workShifts)
                    {
                        var (ws, we) = GetShiftWindowLocal(day, shift);
                        if (tLocal >= ws && tLocal < we && tLocal >= woStart && tLocal <= woEnd)
                        {
                            var key = (day, shift.WorkShiftId, eqId);
                            buckets.TryGetValue(key, out var sum);
                            buckets[key] = sum + delta;
                            goto NextRow;
                        }
                    }
                }

                NextRow:
                ;
            }

            var endEq = centerToEqTag[GetWorkOrderAsgmtAt(assignments, woEnd).WorkCenterId].Eq;

            var result = new WorkOrderOutputResultDto
            {
                WorkOrderId = wo.WorkOrderId,
                WorkOrderNo = wo.WorkOrderNo,
                WorkStart = woStart,
                WorkEnd = woEnd,
                IsRunning = isRunning,
                EqId = endEq.EqId,
                EqCode = endEq.EqCode,
                EqName = endEq.EqName,
            };

            var dayFrom = DateOnly.FromDateTime(woStart);
            var dayTo = DateOnly.FromDateTime(woEnd);

            if (workShifts.Count == 0)
            {
                for (var d = dayFrom; d <= dayTo; d = d.AddDays(1))
                {
                    var dayQty = 0m;
                    var eqOutputs = new List<EqOutputDto>();
                    foreach (var kv in centerToEqTag.Values.Select(v => v.Eq).DistinctBy(e => e.EqId))
                    {
                        buckets.TryGetValue((d, 0, kv.EqId), out var q);
                        if (q > 0)
                        {
                            eqOutputs.Add(new EqOutputDto
                            {
                                EqId = kv.EqId,
                                EqCode = kv.EqCode,
                                EqName = kv.EqName,
                                CycleCount = q,
                            });
                            dayQty += q;
                        }
                    }

                    result.DailyWoOutput.Add(new DailyWoOutputDto
                    {
                        Day = d.ToDateTime(TimeOnly.MinValue),
                        Qty = dayQty,
                        WorkShiftOutput = new List<WorkShiftOutputDto>
                        {
                            new WorkShiftOutputDto
                            {
                                WorkShiftId = 0,
                                WorkShiftCode = "NaturalDay",
                                WorkShiftName = "自然日",
                                Qty = dayQty,
                                EqOutput = eqOutputs,
                            },
                        },
                    });
                }

                return result;
            }

            var eqById = centerToEqTag.Values.Select(v => v.Eq).DistinctBy(e => e.EqId).ToDictionary(e => e.EqId, e => e);

            for (var d = dayFrom; d <= dayTo; d = d.AddDays(1))
            {
                var daily = new DailyWoOutputDto
                {
                    Day = d.ToDateTime(TimeOnly.MinValue),
                    WorkShiftOutput = new List<WorkShiftOutputDto>(),
                };
                foreach (var shift in workShifts)
                {
                    var shiftEqOutputs = new List<EqOutputDto>();
                    decimal shiftQty = 0;
                    foreach (var eqId in eqById.Keys.OrderBy(x => x))
                    {
                        buckets.TryGetValue((d, shift.WorkShiftId, eqId), out var q);
                        if (q <= 0)
                            continue;
                        var e = eqById[eqId];
                        shiftEqOutputs.Add(new EqOutputDto
                        {
                            EqId = e.EqId,
                            EqCode = e.EqCode,
                            EqName = e.EqName,
                            CycleCount = q,
                        });
                        shiftQty += q;
                    }

                    daily.WorkShiftOutput.Add(new WorkShiftOutputDto
                    {
                        WorkShiftId = shift.WorkShiftId,
                        WorkShiftCode = shift.WorkShiftCode,
                        WorkShiftName = shift.WorkShiftName,
                        Qty = shiftQty,
                        EqOutput = shiftEqOutputs,
                    });
                }

                daily.Qty = daily.WorkShiftOutput.Sum(s => s.Qty);
                result.DailyWoOutput.Add(daily);
            }

            return result;
        }

        /// <summary>
        /// 取时刻 t 生效的工单分配：RcdTimestamp 不大于 t 的最近一条；若均晚于 t，则取时间最早的一条。
        /// </summary>
        private static WorkOrderCenterAsgmt GetWorkOrderAsgmtAt(List<WorkOrderCenterAsgmt> orderedByTime, DateTime t)
        {
            if (orderedByTime == null || orderedByTime.Count == 0)
                return null;
            WorkOrderCenterAsgmt current = orderedByTime[0];
            foreach (var a in orderedByTime)
            {
                if (a.RcdTimestamp <= t)
                    current = a;
                else
                    break;
            }

            return current;
        }

        private bool TryResolveHostEqAndCycleTag(int workCenterId, out Eq eq, out int tagId)
        {
            eq = null;
            tagId = 0;
            var wc = _DbContext.WorkCenter.AsNoTracking().FirstOrDefault(a => a.WorkCenterId == workCenterId);
            if (wc == null)
                return false;

            var workUnits = _DbContext.WorkUnit.AsNoTracking()
                .Where(u => u.WorkCenterId == wc.WorkCenterId)
                .OrderBy(u => u.WorkUnitCode)
                .ToList();

            WorkUnit workUnit;
            if (wc.WorkCenterType == (int)WorkCenterType.Single)
                workUnit = workUnits.FirstOrDefault();
            else if (wc.WorkCenterType == (int)WorkCenterType.Multiple)
                workUnit = workUnits.LastOrDefault();
            else
                workUnit = workUnits.FirstOrDefault();

            if (workUnit == null)
                return false;

            var eqUnit = _DbContext.EqUnitAsgmt.AsNoTracking()
                .FirstOrDefault(a => a.WorkUnitId == workUnit.WorkUnitId && a.IsHost);
            if (eqUnit == null)
                return false;

            eq = _DbContext.Eq.AsNoTracking().FirstOrDefault(e => e.EqId == eqUnit.EqId);
            if (eq == null)
                return false;

            var digitalEntityId = eq.DigitalEntityId;
            var cycleItem = _DbContext.DigitalEntityParamItem
                .Include(a => a.Param)
                .AsNoTracking()
                .FirstOrDefault(a => a.DigitalEntityId == digitalEntityId && a.Param.ParamCode == "CycleCount");
            if (cycleItem == null)
                return false;

            tagId = cycleItem.TagId;
            return true;
        }

        /// <summary>
        /// 班次在本地日历日下的时间窗 [start, end)，与 EqMgmtStatisticService 一致。
        /// </summary>
        private static (DateTime Start, DateTime End) GetShiftWindowLocal(DateOnly day, WorkShift workShift)
        {
            if (workShift.IsCrossDay == 1)
            {
                var start = day.ToDateTime(workShift.StartTime);
                var end = day.AddDays(1).ToDateTime(workShift.EndTime);
                return (start, end);
            }

            return (
                day.ToDateTime(workShift.StartTime),
                day.ToDateTime(workShift.EndTime));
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

        #region 生产相关

        public AreaDayAggDto GetAreaDailyKpi(List<int> areaIds, DateTime statsDateTime)
        {
            try
            {
                var day = Convert.ToInt32((statsDateTime - Convert.ToDateTime("2026-05-18")).TotalDays);

                var statsDate = DateOnly.FromDateTime(statsDateTime).AddDays(day * -1);

                var query = from a in _DbContext.AreaDayAgg.AsNoTracking()
                            where areaIds.Contains(a.AreaId) && a.StatsDate == statsDate
                            select new AreaDayAggDto
                            {
                                Id = 0,
                                AreaId = a.AreaId,
                                StatsDate = a.StatsDate.AddDays(day),
                                PlanQty = a.PlanQty,
                                RealQty = a.RealQty,
                                GoodQty = a.GoodQty,
                                TargetQty = a.TargetQty,
                                PlanHours = a.PlanHours,
                                FailureHours = a.FailureHours,
                                TargetCt = a.TargetCt,
                                RealCt = a.RealCt,
                                AvailabilityRate = a.AvailabilityRate,
                                PerformanceRate = a.PerformanceRate,
                                QualityRate = a.QualityRate,
                                Oee = a.Oee,
                                Ope = a.Ope,
                                AttainmentRate = a.AttainmentRate,
                                Uph = a.Uph,
                                Mtbf = a.Mtbf,
                                Mttr = a.Mttr
                            };

                var list = query.ToList();

                var model = new AreaDayAggDto();
                if (list != null && list.Count > 0)
                {
                    model = new AreaDayAggDto()
                    {
                        Id = 0,
                        AreaId = list[0].AreaId,
                        StatsDate = list[0].StatsDate.AddDays(day),
                        PlanQty = list.Sum(a => a.PlanQty) / list.Count,
                        RealQty = list.Sum(a => a.RealQty) / list.Count,
                        GoodQty = list.Sum(a => a.GoodQty) / list.Count,
                        TargetQty = list.Sum(a => a.TargetQty) / list.Count,
                        PlanHours = list.Sum(a => a.PlanHours) / list.Count,
                        FailureHours = list.Sum(a => a.FailureHours) / list.Count,
                        TargetCt = list.Sum(a => a.TargetCt) / list.Count,
                        RealCt = list.Sum(a => a.RealCt) / list.Count,
                        AvailabilityRate = list.Sum(a => a.AvailabilityRate) / list.Count,
                        PerformanceRate = list.Sum(a => a.PerformanceRate) / list.Count,
                        QualityRate = list.Sum(a => a.QualityRate) / list.Count,
                        Oee = list.Sum(a => a.Oee) / list.Count,
                        Ope = list.Sum(a => a.Ope) / list.Count,
                        AttainmentRate = list.Sum(a => a.AttainmentRate) / list.Count,
                        Uph = list.Sum(a => a.Uph) / list.Count,
                        Mtbf = list.Sum(a => a.Mtbf) / list.Count,
                        Mttr = list.Sum(a => a.Mttr) / list.Count,
                    };
                }

                return model;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public IList<AreaDayAggDto> GetAreaPeriodKpi(List<int> areaIds, DateTime beginDateTime, DateTime endDateTime)
        {
            try
            {
                var day = Convert.ToInt32((endDateTime - Convert.ToDateTime("2026-05-18")).TotalDays);

                var beginDate = DateOnly.FromDateTime(beginDateTime).AddDays(day * -1);
                var endDate = DateOnly.FromDateTime(endDateTime).AddDays(day * -1);

                var query = from a in _DbContext.AreaDayAgg.AsNoTracking()
                            where areaIds.Contains(a.AreaId) && a.StatsDate >= beginDate && a.StatsDate <= endDate
                            select new AreaDayAggDto
                            {
                                Id = 0,
                                AreaId = a.AreaId,
                                StatsDate = a.StatsDate,
                                PlanQty = a.PlanQty,
                                RealQty = a.RealQty,
                                GoodQty = a.GoodQty,
                                TargetQty = a.TargetQty,
                                PlanHours = a.PlanHours,
                                FailureHours = a.FailureHours,
                                TargetCt = a.TargetCt,
                                RealCt = a.RealCt,
                                AvailabilityRate = a.AvailabilityRate,
                                PerformanceRate = a.PerformanceRate,
                                QualityRate = a.QualityRate,
                                Oee = a.Oee,
                                Ope = a.Ope,
                                AttainmentRate = a.AttainmentRate,
                                Uph = a.Uph,
                                Mtbf = a.Mtbf,
                                Mttr = a.Mttr
                            };

                var list = query.ToList();

                var result = new List<AreaDayAggDto>();

                if (list != null && list.Count > 0)
                {
                    for (DateOnly current = beginDate; current <= endDate; current = current.AddDays(1))
                    {
                        var results = list.Where(a => a.StatsDate == current).ToList();

                        if (results != null && results.Count > 0)
                        {
                            var model = new AreaDayAggDto()
                            {
                                Id = 0,
                                AreaId = results[0].AreaId,
                                StatsDate = results[0].StatsDate.AddDays(day),
                                PlanQty = results.Sum(a => a.PlanQty) / results.Count,
                                RealQty = results.Sum(a => a.RealQty) / results.Count,
                                GoodQty = results.Sum(a => a.GoodQty) / results.Count,
                                TargetQty = results.Sum(a => a.TargetQty) / results.Count,
                                PlanHours = results.Sum(a => a.PlanHours) / results.Count,
                                FailureHours = results.Sum(a => a.FailureHours) / results.Count,
                                TargetCt = results.Sum(a => a.TargetCt) / results.Count,
                                RealCt = results.Sum(a => a.RealCt) / results.Count,
                                AvailabilityRate = results.Sum(a => a.AvailabilityRate) / results.Count,
                                PerformanceRate = results.Sum(a => a.PerformanceRate) / results.Count,
                                QualityRate = results.Sum(a => a.QualityRate) / results.Count,
                                Oee = results.Sum(a => a.Oee) / results.Count,
                                Ope = results.Sum(a => a.Ope) / results.Count,
                                AttainmentRate = results.Sum(a => a.AttainmentRate) / results.Count,
                                Uph = results.Sum(a => a.Uph) / results.Count,
                                Mtbf = results.Sum(a => a.Mtbf) / results.Count,
                                Mttr = results.Sum(a => a.Mttr) / results.Count,
                            };

                            result.Add(model);
                        }
                    } 
                }

                return result;
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}
