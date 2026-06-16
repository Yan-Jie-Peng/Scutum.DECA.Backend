using Scutum.Data.Dtos;

namespace Scutum.Alarming;

/// <summary>
/// 报警处理：按设定比对实时值与阈值，更新内存报警状态，并将待落库记录写入 <see cref="AlarmDataPool.PendingAlarmQueue"/>。
/// 实时值当前从 IIoT <see cref="Scutum.IIoT.DataPool"/> 快照读取（采集未启动时无数据）。
/// </summary>
public class AlarmProcessor
{
    private Task? _task;
    private int _interval = 1000;
    private static AlarmProcessor? _instance;

    private volatile bool _isRunning;

    public bool IsRunning { get => _isRunning; set => _isRunning = value; }
    public int Interval { get => _interval; set => _interval = value; }

    public static AlarmProcessor Instance
    {
        get { return _instance ??= new AlarmProcessor(); }
    }

    private AlarmProcessor()
    {
    }

    public void Startup()
    {
        if (_task == null || _task.IsCompleted)
            _task = new Task(DoWork);
        _isRunning = true;
        _task.Start();
        AlarmLogger.Logger.Info("【DataProcessor】Start");
    }

    public void Shutdown()
    {
        _isRunning = false;
        try
        {
            if (_task != null && !_task.IsCompleted)
                _task.Wait(TimeSpan.FromSeconds(30));
        }
        catch (Exception ex)
        {
            AlarmLogger.Logger.Error("【DataProcessor】Shutdown 等待后台任务异常: " + ex.Message);
        }

        AlarmLogger.Logger.Info("【DataProcessor】Stop");
    }

    private void DoWork()
    {
        while (_isRunning)
        {
            Thread.Sleep(_interval);
            try
            {
                lock (AlarmDataPool.LockObject)
                {
                    ProcessAlarmSettings();
                }
            }
            catch (Exception ex)
            {
                AlarmLogger.Logger.Error("【DataProcessor】DoWork Exception: " + ex.Message);
            }
        }
    }

    private void ProcessAlarmSettings()
    {
        foreach (var setting in AlarmDataPool.Instance.AlarmSettingList)
        {
            var status = AlarmDataPool.Instance.NewestAlarmList.FirstOrDefault(x => x.AlarmId == setting.AlarmId);
            if (status == null)
                continue;

            var tag = FindNewestTag(setting.TagId);
            var triggered = EvaluateThreshold(setting, tag?.RealtimeValue);

            var previous = status.AlarmOn;
            status.AlarmOn = triggered ? true : false;
            status.AlarmDateTime = DateTime.Now;

            if (previous != status.AlarmOn)
                AlarmDataPool.Instance.PendingAlarmQueue.Enqueue(CloneStatus(status));
        }
    }

    private static AlarmStatusDto CloneStatus(AlarmStatusDto s)
    {
        return new AlarmStatusDto
        {
            AlarmId = s.AlarmId,
            AlarmOn = s.AlarmOn,
            AlarmDateTime = s.AlarmDateTime,
        };
    }

    private static TagDto? FindNewestTag(int tagId)
    {
        return Scutum.IIoT.DataPool.Instance.NewestTagList.FirstOrDefault(t => t.TagId == tagId);
    }

    /// <summary>
    /// TODO: 根据 <see cref="AlarmSettingDto.CompareMethod"/> 与阈值解析规则实现完整判定。
    /// </summary>
    private static bool EvaluateThreshold(AlarmSettingDto setting, string? realtimeValue)
    {
        if (string.IsNullOrWhiteSpace(realtimeValue))
            return false;

        // 占位：后续按 CompareMethod 枚举实现 GT/LT/ EQ 等
        if (double.TryParse(realtimeValue.Trim(), System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var value) &&
            double.TryParse(setting.Threshold?.Trim(), System.Globalization.NumberStyles.Float,
                System.Globalization.CultureInfo.InvariantCulture, out var threshold))
        {
            // 临时默认：大于阈值则报警（仅为框架可运行示例）
            return value > threshold;
        }

        return false;
    }
}
