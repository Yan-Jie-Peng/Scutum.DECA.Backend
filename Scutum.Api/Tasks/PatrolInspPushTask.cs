using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.IService;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 巡检单定时推送：运行中工单在首件检合格审核后按 2 小时槽位生成待检巡检单；
    /// 并清理已完工/已关闭工单上仍待检的巡检单。
    /// </summary>
    [DisallowConcurrentExecution]
    public class PatrolInspPushTask : IJob
    {
        private readonly ILogger<PatrolInspPushTask> _Logger;
        private readonly IQualityMgmtService _QualityMgmtService;

        public PatrolInspPushTask(ILogger<PatrolInspPushTask> logger, IQualityMgmtService qualityMgmtService)
        {
            _Logger = logger;
            _QualityMgmtService = qualityMgmtService;
        }

        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                var pushed = _QualityMgmtService.PushPatrolInspOrders();
                if (pushed > 0)
                    _Logger.LogInformation("PatrolInspPushTask created {Count} patrol insp order(s)", pushed);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError("PatrolInspPushTask Fail Message (" + ex.Message + ") , InnerMessage (" + (ex.InnerException == null ? "" : ex.InnerException.Message) + ")");
                return Task.CompletedTask;
            }
        }
    }
}
