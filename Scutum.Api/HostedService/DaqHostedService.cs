using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Scutum.IIoT;
using Scutum.IIoT.Events;

namespace Scutum.Api.HostedService
{
    public class DaqHostedService : IHostedService
    {
        private readonly IConfiguration _configuration;
        private readonly DataSupervisor _dataSupervisor;
        private readonly ITagChangePublisher _tagChangePublisher;

        public DaqHostedService(
            IConfiguration configuration,
            DataSupervisor dataSupervisor,
            ITagChangePublisher tagChangePublisher)
        {
            _configuration = configuration;
            _dataSupervisor = dataSupervisor;
            _tagChangePublisher = tagChangePublisher;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            DataCommitter.Instance.Configure(_configuration);
            DataProcessor.Instance.Configure(_tagChangePublisher);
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
