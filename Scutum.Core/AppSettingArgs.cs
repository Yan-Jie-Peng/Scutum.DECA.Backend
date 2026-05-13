namespace Scutum.Core
{
    /// <summary>
    /// Application Setting的实名参数类
    /// </summary>
    public class AppSettingArgs
    {
        public string RdbmsType { get; set; }

        public string RdbmsConnectionString { get; set; }

        public string TsdbServer { get; set; }

        public int TsdbPort { get; set; }

        public string TsdbName { get; set; }

        public string TsdbUser { get; set; }

        public string TsdbPassword { get; set; }

        public int PoolSize { get; set; }

        public int MqttPort { get; set; }

        public string MqttUserName { get; set; }

        public string MqttPassword { get; set; }

        public string SshServer { get; set; }

        public int SshPort { get; set; }

        public string SshUserName { get; set; }

        public string SshPassword { get; set; }
    }
}