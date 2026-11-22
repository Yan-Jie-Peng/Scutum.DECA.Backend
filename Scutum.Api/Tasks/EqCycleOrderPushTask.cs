using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.IService;

namespace Scutum.Api.Tasks
{
    /// <summary>
    /// 按点检规程、保养规程的周期时间点，生成创建待作业的点检单和保养单。
    /// 每分钟执行一次，只处理当前这一分钟命中的时间点；设备须已维护部门，且该部门当日为工作日。
    /// 维修单未完成的设备不生成点检单和保养单，错过的时间点不补推。
    /// </summary>
    [DisallowConcurrentExecution]
    public class EqCycleOrderPushTask : IJob
    {
        private readonly ILogger<EqCycleOrderPushTask> _Logger;
        private readonly IMaintMgmtService _MaintMgmtService;

        public EqCycleOrderPushTask(ILogger<EqCycleOrderPushTask> logger, IMaintMgmtService maintMgmtService)
        {
            _Logger = logger;
            _MaintMgmtService = maintMgmtService;
        }

        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                var created = _MaintMgmtService.PushEqCycleOrders();
                if (created > 0)
                    _Logger.LogInformation("EqCycleOrderPushTask created {Count} equipment cycle order(s)", created);
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _Logger.LogError(ex, "EqCycleOrderPushTask Fail Message ({Message})", ex.Message);
                return Task.CompletedTask;
            }
        }
    }
}
