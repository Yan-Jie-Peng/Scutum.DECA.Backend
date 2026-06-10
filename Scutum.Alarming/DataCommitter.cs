using System.Threading;
using Npgsql;
using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.Alarming;

/// <summary>
/// 将 <see cref="DataPool.PendingAlarmQueue"/> 批量写入时序表 <c>ts_alarm</c>（对齐 IIoT <see cref="Scutum.IIoT.DataCommitter"/> 批处理与刷盘语义）。
/// </summary>
public class DataCommitter
{
    private readonly SemaphoreSlim _alarmCommitGate = new(1, 1);

    private Task? _task;
    private static DataCommitter? _instance;
    private string _rdbmsConnectionString = string.Empty;

    public int PoolSize { get; set; }
    public int Interval { get; set; } = 1000;
    public bool IsRunning { get; set; }

    public static DataCommitter Instance
    {
        get { return _instance ??= new DataCommitter(); }
    }

    private DataCommitter()
    {
    }

    public void Configure(AppSettingArgs settings)
    {
        if (settings == null)
            throw new ArgumentNullException(nameof(settings));

        _rdbmsConnectionString = settings.RdbmsConnectionString ?? string.Empty;
        PoolSize = settings.PoolSize <= 0 ? 300 : settings.PoolSize;
    }

    public void Startup()
    {
        IsRunning = true;
        _task = Task.Run(async () => await DoWorkAsync().ConfigureAwait(false));
        DataAlarmLogger.Logger.Info("【AlarmDataCommitter】Start");
    }

    public void Shutdown()
    {
        IsRunning = false;
        try
        {
            if (_task != null)
                _task.Wait(TimeSpan.FromSeconds(120));
        }
        catch (Exception ex)
        {
            DataAlarmLogger.Logger.Error("【AlarmDataCommitter】Shutdown 等待后台任务: " + ex.Message);
        }

        DataAlarmLogger.Logger.Info("【AlarmDataCommitter】Stop");
    }

    /// <summary>
    /// 在清空 <see cref="DataPool"/> 前尽力排空待写入报警（与后台提交互斥）。
    /// </summary>
    public void FlushPendingAlarmsBeforeClear()
    {
        _alarmCommitGate.Wait();
        try
        {
            DrainPendingAlarmBatchesSync();
        }
        catch (Exception ex)
        {
            DataAlarmLogger.Logger.Error("【AlarmDataCommitter】FlushPendingAlarmsBeforeClear: " + ex.Message);
        }
        finally
        {
            _alarmCommitGate.Release();
        }
    }

    private async Task DoWorkAsync()
    {
        while (IsRunning)
        {
            await Task.Delay(Interval).ConfigureAwait(false);
            await CommitAlarmQueueAsync().ConfigureAwait(false);
        }

        while (!DataPool.Instance.PendingAlarmQueue.IsEmpty)
            await CommitAlarmQueueAsync().ConfigureAwait(false);
    }

    private async Task CommitAlarmQueueAsync()
    {
        await _alarmCommitGate.WaitAsync().ConfigureAwait(false);
        try
        {
            DrainPendingAlarmBatchesSync();
        }
        catch (Exception ex)
        {
            DataAlarmLogger.Logger.Error("【AlarmDataCommitter】Commit ts_alarm Exception:" + ex.Message);
        }
        finally
        {
            _alarmCommitGate.Release();
        }
    }

    private void DrainPendingAlarmBatchesSync()
    {
        var maxBatch = PoolSize > 0 ? PoolSize : 300;
        while (!DataPool.Instance.PendingAlarmQueue.IsEmpty)
        {
            var batch = new List<Data.Dtos.AlarmStatusDto>();
            for (var i = 0; i < maxBatch && DataPool.Instance.PendingAlarmQueue.TryDequeue(out var item); i++)
            {
                if (item != null)
                    batch.Add(item);
            }

            if (batch.Count == 0)
                break;

            ProcessAlarmBatch(batch);
        }
    }

    private void ProcessAlarmBatch(List<Data.Dtos.AlarmStatusDto> batch)
    {
        var rows = new List<ts_alarm>();
        try
        {
            foreach (var item in batch)
            {
                rows.Add(new ts_alarm
                {
                    alarmid = item.AlarmId,
                    alarmon = item.AlarmOn,
                    timestamp = item.AlarmDateTime,
                });
            }
        }
        catch (Exception ex)
        {
            DataAlarmLogger.Logger.Error("【AlarmDataCommitter】构建 ts_alarm 异常，回灌本批: " + ex.Message);
            RequeuePendingAlarms(batch);
            return;
        }

        if (rows.Count == 0)
            return;

        if (string.IsNullOrWhiteSpace(_rdbmsConnectionString))
        {
            DataAlarmLogger.Logger.Error("【AlarmDataCommitter】RdbmsConnectionString 未配置，回灌本批");
            RequeuePendingAlarms(batch);
            return;
        }

        try
        {
            using var connection = new NpgsqlConnection(_rdbmsConnectionString);
            connection.Open();

            using var writer = connection.BeginBinaryImport(
                "COPY ts_alarm (alarmid, alarmon, timestamp) FROM STDIN (FORMAT BINARY)");

            foreach (var row in rows)
            {
                writer.StartRow();
                writer.Write(row.alarmid);
                writer.Write(row.alarmon);
                writer.Write(row.timestamp.ToUniversalTime());
            }

            writer.Complete();
        }
        catch (Exception ex)
        {
            var inner = ex.InnerException != null ? " Inner: " + ex.InnerException.Message : string.Empty;
            DataAlarmLogger.Logger.Error("【AlarmDataCommitter】COPY ts_alarm 失败，回灌待提交队列: " + ex.Message + inner);
            RequeuePendingAlarms(batch);
        }
    }

    private static void RequeuePendingAlarms(List<Data.Dtos.AlarmStatusDto> alarms)
    {
        if (alarms == null || alarms.Count == 0)
            return;
        foreach (var a in alarms)
        {
            if (a != null)
                DataPool.Instance.PendingAlarmQueue.Enqueue(a);
        }
    }
}
