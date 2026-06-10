using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Scutum.Alarming;
using Scutum.Core;

namespace Scutum.Api.HostedService
{
    public class AlarmHostedService : IHostedService
    {
        private readonly IOptions<AppSettingArgs> _appsetting;
        private readonly DataSupervisor _alarmSupervisor;

        public AlarmHostedService(IOptions<AppSettingArgs> appsetting, DataSupervisor alarmSupervisor)
        {
            _appsetting = appsetting;
            _alarmSupervisor = alarmSupervisor;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            var settings = _appsetting.Value;
            DataAlarmArgs.AppSettings = settings;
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
