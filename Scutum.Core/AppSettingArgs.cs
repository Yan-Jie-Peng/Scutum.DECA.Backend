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

        public string AdapterDbType { get; set; }

        public string AdapterDbConnectionString { get; set; }

        public bool AdapterSyncEnabled { get; set; } = true;

        public int AdapterTxMaxRetry { get; set; } = 5;

        public int AdapterTxRetryIntervalSec { get; set; } = 300;

        /// <summary>
        /// 入站同步默认站点 Id，0 表示取主库第一个站点
        /// </summary>
        public int AdapterDefaultSiteId { get; set; }

        /// <summary>
        /// 入站存货同步默认物料分类编码
        /// </summary>
        public string AdapterDefaultInventoryClassCode { get; set; }

        /// <summary>
        /// 入站存货同步默认物料类型名称
        /// </summary>
        public string AdapterDefaultInventoryTypeName { get; set; }

        /// <summary>
        /// 自动创建业务记录时使用的系统用户 Id
        /// </summary>
        public int AdapterSystemUserId { get; set; } = 1;
    }
}