using System;
using System.IO;
using System.Linq;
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

        /// <summary>初始化日志清理任务。</summary>
        /// <param name="logger">日志记录器。</param>
        public CleanLogTask(ILogger<CleanLogTask> logger)
        {
            _logger = logger;
        }

        /// <inheritdoc />
        public async Task Execute(IJobExecutionContext context)
        {
            try
            {
                //await LogDelete(context.CancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError("LogDeleteTask ִ���쳣��Message(" + ex.Message + "),InnerMessage(" + ex.InnerException == null ? "" : ex.InnerException.Message + ")");
            }
        }

        private async Task LogDelete(CancellationToken cancellationToken)
        {
            if (cancellationToken.IsCancellationRequested) return;

            string[] logTypeNames = Enum.GetNames<LogType>();
            await Parallel.ForEachAsync(logTypeNames, (name, cancellationToken) =>
            {
                var configuration = new ConfigurationBuilder()
                               .SetBasePath(Directory.GetCurrentDirectory())
                               .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                               .Build();

                int days = configuration.GetLogRetainDays();

                string path = $"{AppContext.BaseDirectory}Log/{name.Substring(3)}";
                string[] deleteFilePaths = Directory.GetFiles(path).Where(path => DateTime.Parse(Path.GetFileNameWithoutExtension(path)) < DateTime.Now.Date.AddDays(days)).ToArray();

                if (cancellationToken.IsCancellationRequested)
                    return ValueTask.FromCanceled(cancellationToken);

                foreach (string deleteFilePath in deleteFilePaths)
                {
                    if (cancellationToken.IsCancellationRequested)
                        return ValueTask.FromCanceled(cancellationToken);

                    File.Delete(deleteFilePath);
                }
                return ValueTask.CompletedTask;
            });
        }

    }
}
