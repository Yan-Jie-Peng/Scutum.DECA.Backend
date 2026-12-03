using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.IService;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 设备状态聚合：按采集点 3010/3020/3040 重写近两日的 EqStatusConcat，并刷新当前状态。
    /// </summary>
    [DisallowConcurrentExecution]
    public class AggEqStatusTask : IJob
    {
        private readonly ILogger<AggEqStatusTask> _Logger;
        private readonly IEqStatusTimelineService _EqStatusTimeline;

        public AggEqStatusTask(ILogger<AggEqStatusTask> logger, IEqStatusTimelineService eqStatusTimeline)
        {
            _Logger = logger;
            _EqStatusTimeline = eqStatusTimeline;
        }

        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                var today = DateOnly.FromDateTime(DateTime.Now);
                _EqStatusTimeline.RebuildRange(today.AddDays(-1), today);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError(
                    "AggEqStatusTask Fail Message (" + ex.Message + ") , InnerMessage (" +
                    (ex.InnerException == null ? "" : ex.InnerException.Message) + ")");
                return Task.CompletedTask;
            }
        }
    }
}
