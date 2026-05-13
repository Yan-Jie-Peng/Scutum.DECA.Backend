using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Scutum.Alarming;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.Api.HostedService
{
    public class AlarmHostedService : IHostedService
    {
        private readonly DataSupervisor _alarmSupervisor;

        public AlarmHostedService(IOptions<AppSettingArgs> appsetting, ScutumContext context, DataSupervisor alarmSupervisor)
        {
            IIoT.DataAcqArgs.AppSettings = appsetting.Value;
            IIoT.DataCommitter.Instance.PoolSize = appsetting.Value.PoolSize <= 0 ? 300 : appsetting.Value.PoolSize;
            IIoT.DataAcqArgs.DbContext = context;
            _alarmSupervisor = alarmSupervisor;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _alarmSupervisor.Startup();
            await Task.FromResult("Alarm Host is Started.");
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _alarmSupervisor.Shutdown();
            await Task.FromResult("Alarm Host is Stopped.");
        }
    }
}
