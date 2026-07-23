using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Quartz;
using Scutum.Core;

namespace Scutum.Api.Tasks
{
    /// <summary>清理过期日志文件的定时任务。</summary>
    [DisallowConcurrentExecution]
    public class CleanLogTask : IJob
    {
        private readonly ILogger<CleanLogTask> _logger;
        private readonly IConfiguration _configuration;

        /// <summary>初始化日志清理任务。</summary>
        public CleanLogTask(ILogger<CleanLogTask> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        /// <inheritdoc />
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                await LogDelete(context.CancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CleanLogTask 执行异常：{Message}", ex.Message);
            }
        }

        private async Task LogDelete(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested)
                return;

            int retainDays = _configuration.GetLogRetainDays();
            DateTime cutoffDate = DateTime.Today.AddDays(-retainDays);
            string[] logTypeNames = Enum.GetNames<LogType>();

            await Parallel.ForEachAsync(logTypeNames, cancellationToken, (name, ct) =>
            {
                string path = Path.Combine(AppContext.BaseDirectory, "Log", name);
                if (!Directory.Exists(path))
                    return ValueTask.CompletedTask;

                foreach (string filePath in Directory.GetFiles(path))
                {
                    if (ct.IsCancellationRequested)
                        return ValueTask.FromCanceled(ct);

                    string fileName = Path.GetFileNameWithoutExtension(filePath);
                    if (!DateTime.TryParse(fileName, out DateTime fileDate))
                        continue;

                    if (fileDate.Date >= cutoffDate)
                        continue;

                    try
                    {
                        File.Delete(filePath);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "CleanLogTask 删除文件失败：{FilePath}", filePath);
                    }
                }

                return ValueTask.CompletedTask;
            });
        }
    }
}
