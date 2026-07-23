using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.IService;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 事实表聚合任务：写入 FactProd / FactEq / FactLabor
    /// </summary>
    [DisallowConcurrentExecution]
    public class AggFactTask : IJob
    {
        private readonly ILogger<AggFactTask> _Logger;
        private readonly IPerfAnalysisService _PerfAnalysisService;

        public AggFactTask(ILogger<AggFactTask> logger, IPerfAnalysisService perfAnalysisService)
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
                _PerfAnalysisService.AggregateFacts(from, today);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError("AggFactTask Fail Message (" + ex.Message + ") , InnerMessage (" + (ex.InnerException == null ? "" : ex.InnerException.Message) + ")");
                return Task.CompletedTask;
            }
        }
    }
}
