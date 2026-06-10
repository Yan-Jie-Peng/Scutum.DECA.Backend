using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.IIoT;

namespace Scutum.Api.HostedService
{
    public class DaqHostedService : IHostedService
    {
        private readonly IOptions<AppSettingArgs> _appsetting;
        private readonly DataSupervisor _dataSupervisor;

        public DaqHostedService(IOptions<AppSettingArgs> appsetting, DataSupervisor dataSupervisor)
        {
            _appsetting = appsetting;
            _dataSupervisor = dataSupervisor;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            var settings = _appsetting.Value;
            DataAcqArgs.AppSettings = settings;
            DataCommitter.Instance.PoolSize = settings.PoolSize <= 0 ? 300 : settings.PoolSize;
            _dataSupervisor.Startup();
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _dataSupervisor.Shutdown();
            return Task.CompletedTask;
        }
    }
}
