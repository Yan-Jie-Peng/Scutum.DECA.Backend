using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Scutum.Alarming;

namespace Scutum.Api.HostedService
{
    public class AlarmHostedService : IHostedService
    {
        private readonly IConfiguration _configuration;
        private readonly AlarmSupervisor _alarmSupervisor;

        public AlarmHostedService(IConfiguration configuration, AlarmSupervisor alarmSupervisor)
        {
            _configuration = configuration;
            _alarmSupervisor = alarmSupervisor;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            AlarmMsgCommitter.Instance.Configure(_configuration);
            _alarmSupervisor.Startup();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _alarmSupervisor.Shutdown();
            return Task.CompletedTask;
        }
    }
}
