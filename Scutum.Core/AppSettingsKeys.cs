namespace Scutum.Core;

/// <summary>
/// appsettings.json 中 AppSettings 节点的配置键。
/// </summary>
public static class AppSettingsKeys
{
    public const string Section = "AppSettings";

    public const string RdbmsType = "AppSettings:RdbmsType";
    public const string RdbmsConnectionString = "AppSettings:RdbmsConnectionString";

    public const string TsdbServer = "AppSettings:TsdbServer";
    public const string TsdbPort = "AppSettings:TsdbPort";
    public const string TsdbName = "AppSettings:TsdbName";
    public const string TsdbUser = "AppSettings:TsdbUser";
    public const string TsdbPassword = "AppSettings:TsdbPassword";

    public const string PoolSize = "AppSettings:PoolSize";

    public const string MqttPort = "AppSettings:MqttPort";
    public const string MqttUserName = "AppSettings:MqttUserName";
    public const string MqttPassword = "AppSettings:MqttPassword";

    public const string SshServer = "AppSettings:SshServer";
    public const string SshPort = "AppSettings:SshPort";
    public const string SshUserName = "AppSettings:SshUserName";
    public const string SshPassword = "AppSettings:SshPassword";

    public const string AdapterDbType = "AppSettings:AdapterDbType";
    public const string AdapterDbConnectionString = "AppSettings:AdapterDbConnectionString";
    public const string AdapterSyncEnabled = "AppSettings:AdapterSyncEnabled";
    public const string AdapterTxMaxRetry = "AppSettings:AdapterTxMaxRetry";
    public const string AdapterTxRetryIntervalSec = "AppSettings:AdapterTxRetryIntervalSec";
    public const string AdapterDefaultSiteId = "AppSettings:AdapterDefaultSiteId";
    public const string AdapterDefaultInventoryClassCode = "AppSettings:AdapterDefaultInventoryClassCode";
    public const string AdapterDefaultInventoryTypeName = "AppSettings:AdapterDefaultInventoryTypeName";
    public const string AdapterSystemUserId = "AppSettings:AdapterSystemUserId";

    public const string WebPath = "AppSettings:WebPath";
    public const string ServerPath = "AppSettings:ServerPath";
    public const string LogRetainDays = "AppSettings:LogRetainDays";
}
