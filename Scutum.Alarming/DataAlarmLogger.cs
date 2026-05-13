namespace Scutum.Alarming;

public static class DataAlarmLogger
{
    private static NLog.Logger? _logger;

    public static NLog.Logger Logger
    {
        get
        {
            if (_logger == null)
                _logger = NLog.LogManager.GetLogger("DataAlarmLogger");
            return _logger;
        }
    }
}
