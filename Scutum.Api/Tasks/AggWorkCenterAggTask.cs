using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.IService;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 工作中心日级 KPI 快照：写入 WorkCenterAgg
    /// </summary>
    [DisallowConcurrentExecution]
    public class AggWorkCenterAggTask : IJob
    {
        private readonly ILogger<AggWorkCenterAggTask> _Logger;
        private readonly IPerfAnalysisService _PerfAnalysisService;

        public AggWorkCenterAggTask(ILogger<AggWorkCenterAggTask> logger, IPerfAnalysisService perfAnalysisService)
        {
            _Logger = logger;
            _PerfAnalysisService = perfAnalysisService;
        }

        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now.ToLocalTime());
                var from = today.AddDays(-1);
                _PerfAnalysisService.AggregateWorkCenterAgg(from, today);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError("AggWorkCenterAggTask Fail Message (" + ex.Message + ") , InnerMessage (" + (ex.InnerException == null ? "" : ex.InnerException.Message) + ")");
                return Task.CompletedTask;
            }
        }
    }
}
