using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.IService;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 指标立方上卷任务：根据生效 IndicatorDef 与 Fact* 写入 IndicatorCube
    /// </summary>
    [DisallowConcurrentExecution]
    public class AggIndicatorCubeTask : IJob
    {
        private readonly ILogger<AggIndicatorCubeTask> _Logger;
        private readonly IPerfAnalysisService _PerfAnalysisService;

        public AggIndicatorCubeTask(ILogger<AggIndicatorCubeTask> logger, IPerfAnalysisService perfAnalysisService)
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
                _PerfAnalysisService.AggregateIndicatorCube(from, today);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError("AggIndicatorCubeTask Fail Message (" + ex.Message + ") , InnerMessage (" + (ex.InnerException == null ? "" : ex.InnerException.Message) + ")");
                return Task.CompletedTask;
            }
        }
    }
}
