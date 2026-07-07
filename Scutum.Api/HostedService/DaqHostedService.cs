using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Scutum.IIoT;

namespace Scutum.Api.HostedService
{
    public class DaqHostedService : IHostedService
    {
        private readonly IConfiguration _configuration;
        private readonly DataSupervisor _dataSupervisor;

        public DaqHostedService(IConfiguration configuration, DataSupervisor dataSupervisor)
        {
            _configuration = configuration;
            _dataSupervisor = dataSupervisor;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            DataCommitter.Instance.Configure(_configuration);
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
