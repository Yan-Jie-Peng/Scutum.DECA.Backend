using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Scutum.Core;
using Scutum.Data.Models;
using Scutum.IIoT;

namespace Scutum.Api.HostedService
{
    public class DaqHostedService : IHostedService
    {
        private readonly DataSupervisor _dataSupervisor;

        public DaqHostedService(IOptions<AppSettingArgs> appsetting, ScutumContext context, DataSupervisor dataSupervisor)
        {
            IIoT.DataAcqArgs.AppSettings = appsetting.Value;
            IIoT.DataCommitter.Instance.PoolSize = appsetting.Value.PoolSize <= 0 ? 300 : appsetting.Value.PoolSize;
            IIoT.DataAcqArgs.DbContext = context;
            _dataSupervisor = dataSupervisor;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            _dataSupervisor.Startup();
            await Task.FromResult("Daq Host is Started.");
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _dataSupervisor.Shutdown();
            await Task.FromResult("Daq Host is Stopped.");
        }
    }
}
