using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Scutum.Alarming;

namespace Scutum.Api.HostedService
{
    /// <summary>告警后台托管服务。</summary>
    public class AlarmHostedService : IHostedService
    {
        private readonly IConfiguration _configuration;
        private readonly AlarmSupervisor _alarmSupervisor;

        /// <summary>初始化告警托管服务。</summary>
        /// <param name="configuration">应用配置。</param>
        /// <param name="alarmSupervisor">告警监督器。</param>
        public AlarmHostedService(IConfiguration configuration, AlarmSupervisor alarmSupervisor)
        {
            _configuration = configuration;
            _alarmSupervisor = alarmSupervisor;
        }

        /// <inheritdoc />
        public Task StartAsync(CancellationToken cancellationToken)
        {
            AlarmMsgCommitter.Instance.Configure(_configuration);
            _alarmSupervisor.Startup();
            return Task.CompletedTask;
        }

        /// <inheritdoc />
        public Task StopAsync(CancellationToken cancellationToken)
        {
            _alarmSupervisor.Shutdown();
            return Task.CompletedTask;
        }
    }
}
