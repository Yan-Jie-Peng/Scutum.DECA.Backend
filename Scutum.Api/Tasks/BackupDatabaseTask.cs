using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Scutum.Api.Tasks
{
    public class BackupDatabaseTask : IJob
    {
        private readonly ILogger<BackupDatabaseTask> _logger;

        public Task Execute(IJobExecutionContext context)
        {
            try
            {
                //_BackupDatabaseService.BackupDatabaseInLinuxBySSH();
                //����ҵ�񷽷�
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                //_logger.LogError("BackupDatabaseTask ִ���쳣��Message(" + ex.Message + "),InnerMessage(" + ex.InnerException == null ? "" : ex.InnerException.Message + ")");
                return Task.CompletedTask;
            }
        }
    }
}
