using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.IService;

namespace Scutum.Api.Tasks
{
    [DisallowConcurrentExecution]
    public class BackupDatabaseTask : IJob
    {
        private readonly ILogger<BackupDatabaseTask> _logger;
        private readonly IServerService _serverService;

        public BackupDatabaseTask(ILogger<BackupDatabaseTask> logger, IServerService serverService)
        {
            _logger = logger;
            _serverService = serverService;
        }

        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                await _serverService.ExecuteScheduledDatabaseBackup();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "BackupDatabaseTask 执行异常：{Message}", ex.Message);
            }
        }
    }
}
