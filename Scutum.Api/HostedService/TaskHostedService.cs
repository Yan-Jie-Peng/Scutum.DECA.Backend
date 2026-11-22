using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Quartz;
using Quartz.Impl;
using Scutum.AdapterDb.Extensions;
using Scutum.AdapterDb.Jobs;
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

            string sAggFactTaskExp = _configuration["ScheduledTask:AggFactTask"];
            if (!string.IsNullOrEmpty(sAggFactTaskExp))
            {
                var job = JobBuilder
                    .Create(typeof(AggFactTask))
                    .WithIdentity("AggFactTask")
                    .Build();
                var trigger = TriggerBuilder
                    .Create()
                    .WithIdentity("AggFactTask.Trigger")
                    .WithCronSchedule(sAggFactTaskExp)
                    .Build();
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            string sAggIndicatorCubeTaskExp = _configuration["ScheduledTask:AggIndicatorCubeTask"];
            if (!string.IsNullOrEmpty(sAggIndicatorCubeTaskExp))
            {
                var job = JobBuilder
                    .Create(typeof(AggIndicatorCubeTask))
                    .WithIdentity("AggIndicatorCubeTask")
                    .Build();
                var trigger = TriggerBuilder
                    .Create()
                    .WithIdentity("AggIndicatorCubeTask.Trigger")
                    .WithCronSchedule(sAggIndicatorCubeTaskExp)
                    .Build();
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            string sAggWorkCenterAggTaskExp = _configuration["ScheduledTask:AggWorkCenterAggTask"];
            if (!string.IsNullOrEmpty(sAggWorkCenterAggTaskExp))
            {
                var job = JobBuilder
                    .Create(typeof(AggWorkCenterAggTask))
                    .WithIdentity("AggWorkCenterAggTask")
                    .Build();
                var trigger = TriggerBuilder
                    .Create()
                    .WithIdentity("AggWorkCenterAggTask.Trigger")
                    .WithCronSchedule(sAggWorkCenterAggTaskExp)
                    .Build();
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            string sPatrolInspPushTaskExp = _configuration["ScheduledTask:PatrolInspPushTask"] ?? "0 */1 * * * ?";
            if (!string.IsNullOrEmpty(sPatrolInspPushTaskExp))
            {
                var job = JobBuilder
                    .Create(typeof(PatrolInspPushTask))
                    .WithIdentity("PatrolInspPushTask")
                    .Build();
                var trigger = TriggerBuilder
                    .Create()
                    .WithIdentity("PatrolInspPushTask.Trigger")
                    .WithCronSchedule(sPatrolInspPushTaskExp)
                    .Build();
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            string sEqCycleOrderPushTaskExp = _configuration["ScheduledTask:EqCycleOrderPushTask"]?? "0 */1 * * * ?";
            if (!string.IsNullOrEmpty(sEqCycleOrderPushTaskExp))
            {
                var job = JobBuilder
                    .Create(typeof(EqCycleOrderPushTask))
                    .WithIdentity("EqCycleOrderPushTask")
                    .Build();
                var trigger = TriggerBuilder
                    .Create()
                    .WithIdentity("EqCycleOrderPushTask.Trigger")
                    .WithCronSchedule(sEqCycleOrderPushTaskExp)
                    .Build();
                await _scheduler.ScheduleJob(job, trigger, cancellationToken);
            }

            if (AdapterDbServiceCollectionExtensions.IsAdapterDbEnabled(_configuration))
            {
                await ScheduleAdapterJob<AdapterRxSyncJob>("AdapterRxSyncJob", _configuration["ScheduledTask:AdapterRxSyncJob"] ?? "0/30 * * * * ?", cancellationToken);
                await ScheduleAdapterJob<AdapterTxProduceJob>("AdapterTxProduceJob", _configuration["ScheduledTask:AdapterTxProduceJob"] ?? "0 */5 * * * ?", cancellationToken);
                await ScheduleAdapterJob<AdapterTxResultJob>("AdapterTxResultJob", _configuration["ScheduledTask:AdapterTxResultJob"] ?? "0 * * * * ?", cancellationToken);
                await ScheduleAdapterJob<AdapterTxRetryJob>("AdapterTxRetryJob", _configuration["ScheduledTask:AdapterTxRetryJob"] ?? "0 */5 * * * ?", cancellationToken);
            }

            await _scheduler.Start(cancellationToken);
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await _scheduler?.Shutdown(cancellationToken);
        }

        private async Task ScheduleAdapterJob<T>(string jobName, string cron, CancellationToken cancellationToken) where T : IJob
        {
            if (string.IsNullOrWhiteSpace(cron))
                return;

            var job = JobBuilder.Create(typeof(T)).WithIdentity(jobName).Build();
            var trigger = TriggerBuilder.Create()
                .WithIdentity(jobName + ".Trigger")
                .WithCronSchedule(cron)
                .Build();
            await _scheduler.ScheduleJob(job, trigger, cancellationToken);
        }
    }
}
