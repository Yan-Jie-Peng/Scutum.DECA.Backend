using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Quartz;
using Quartz.Impl;
using Scutum.Api.Tasks;

namespace Scutum.Api.HostedService
{
    public class TaskHostedService : IHostedService
    {
        private readonly IConfiguration _configuration;
        private IScheduler _scheduler;
        private ISchedulerFactory _schedulerFactory;

        public TaskHostedService(IConfiguration configuration, ISchedulerFactory schedulerFactory)
        {
            _configuration = configuration;
            _schedulerFactory = schedulerFactory;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            if (_schedulerFactory == null) { _schedulerFactory = new StdSchedulerFactory(); }
            if (_scheduler == null) { _scheduler = await _schedulerFactory.GetScheduler(cancellationToken); }

            string sBackupDatabaseTaskExp = _configuration["ScheduledTask:BackupDatabaseTask"];
            if (!string.IsNullOrEmpty(sBackupDatabaseTaskExp))
            {
                //Create Job
                var job = JobBuilder
                    .Create(typeof(BackupDatabaseTask))
                    .WithIdentity("BackupDatabaseTask")
                    .Build();
                //Create Trigger
                var trigger = TriggerBuilder
                .Create()
                .WithIdentity("BackupDatabaseTask.Trigger")
                .WithCronSchedule(sBackupDatabaseTaskExp)
                .Build();
                //计划执行
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            string sCleanLogTaskExp = _configuration["ScheduledTask:CleanLogTask"];
            if (!string.IsNullOrEmpty(sCleanLogTaskExp))
            {
                //Create Job
                var job = JobBuilder
                    .Create(typeof(CleanLogTask))
                    .WithIdentity("CleanLogTask")
                    .Build();
                //Create Trigger
                var trigger = TriggerBuilder
                .Create()
                .WithIdentity("CleanLogTask.Trigger")
                .WithCronSchedule(sCleanLogTaskExp)
                .Build();
                //计划执行
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            string sAggEqStatusTaskExp = _configuration["ScheduledTask:AggEqStatusTask"];
            if (!string.IsNullOrEmpty(sAggEqStatusTaskExp))
            {
                //Create Job
                var job = JobBuilder
                    .Create(typeof(AggEqStatusTask))
                    .WithIdentity("AggEqStatusTask")
                    .Build();
                //Create Trigger
                var trigger = TriggerBuilder
                .Create()
                .WithIdentity("AggEqStatusTask.Trigger")
                .WithCronSchedule(sAggEqStatusTaskExp)
                .Build();
                //计划执行
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            string sAggEqOutputTaskExp = _configuration["ScheduledTask:AggEqOutputTask"];
            if (!string.IsNullOrEmpty(sAggEqOutputTaskExp))
            {
                //Create Job
                var job = JobBuilder
                    .Create(typeof(AggEqOutputTask))
                    .WithIdentity("AggEqOutputTask")
                    .Build();
                //Create Trigger
                var trigger = TriggerBuilder
                .Create()
                .WithIdentity("AggEqOutputTask.Trigger")
                .WithCronSchedule(sAggEqOutputTaskExp)
                .Build();
                //计划执行
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            string sAggEnergyConsTaskExp = _configuration["ScheduledTask:AggEnergyConsTask"];
            if (!string.IsNullOrEmpty(sAggEnergyConsTaskExp))
            {
                //Create Job
                var job = JobBuilder
                    .Create(typeof(AggEnergyConsTask))
                    .WithIdentity("AggEnergyConsTask")
                    .Build();
                //Create Trigger
                var trigger = TriggerBuilder
                .Create()
                .WithIdentity("AggEnergyConsTask.Trigger")
                .WithCronSchedule(sAggEnergyConsTaskExp)
                .Build();
                //计划执行
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            await _scheduler.Start(cancellationToken);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await _scheduler?.Shutdown(cancellationToken);
        }
    }
}
