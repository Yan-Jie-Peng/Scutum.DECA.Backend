namespace Scutum.IIoT
{
    public static class DataAcqLogger
    {
        private static NLog.Logger? _Logger;

        public static NLog.Logger Logger
        {
            get
            {
                if (_Logger == null)
                    _Logger = NLog.LogManager.GetLogger("DataAcqLogger");
                return _Logger;
            }
        }
    }
}
