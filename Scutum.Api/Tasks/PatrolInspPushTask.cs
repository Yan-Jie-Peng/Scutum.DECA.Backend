using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.IService;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 巡检单定时推送：运行中工单在首件检合格判定后开始计时；
    /// 首张按判定时间 + 2 小时，后续按上一张巡检推送时间 + 2 小时生成待检巡检单；
    /// 进入当前班次后，将上一班遗留的待检巡检 GeneratedAt 刷新为当前时间；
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
