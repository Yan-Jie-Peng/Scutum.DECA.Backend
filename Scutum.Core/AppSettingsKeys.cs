namespace Scutum.Core;

/// <summary>
/// appsettings.json 中 AppSettings 节点的配置键。
/// </summary>
public static class AppSettingsKeys
{
    /// <summary>AppSettings 配置节名称。</summary>
    public const string Section = "AppSettings";

    /// <summary>关系型数据库类型。</summary>
    public const string RdbmsType = "AppSettings:RdbmsType";
    /// <summary>关系型数据库连接字符串。</summary>
    public const string RdbmsConnectionString = "AppSettings:RdbmsConnectionString";

    /// <summary>时序数据库服务器地址。</summary>
    public const string TsdbServer = "AppSettings:TsdbServer";
    /// <summary>时序数据库端口。</summary>
    public const string TsdbPort = "AppSettings:TsdbPort";
    /// <summary>时序数据库名称。</summary>
    public const string TsdbName = "AppSettings:TsdbName";
    /// <summary>时序数据库用户名。</summary>
    public const string TsdbUser = "AppSettings:TsdbUser";
    /// <summary>时序数据库密码。</summary>
    public const string TsdbPassword = "AppSettings:TsdbPassword";

    /// <summary>数据库连接池大小。</summary>
    public const string PoolSize = "AppSettings:PoolSize";

    /// <summary>MQTT 端口。</summary>
    public const string MqttPort = "AppSettings:MqttPort";
    /// <summary>MQTT 用户名。</summary>
    public const string MqttUserName = "AppSettings:MqttUserName";
    /// <summary>MQTT 密码。</summary>
    public const string MqttPassword = "AppSettings:MqttPassword";

    /// <summary>SSH 服务器地址。</summary>
    public const string SshServer = "AppSettings:SshServer";
    /// <summary>SSH 端口。</summary>
    public const string SshPort = "AppSettings:SshPort";
    /// <summary>SSH 用户名。</summary>
    public const string SshUserName = "AppSettings:SshUserName";
    /// <summary>SSH 密码。</summary>
    public const string SshPassword = "AppSettings:SshPassword";

    /// <summary>Adapter 中间库数据库类型。</summary>
    public const string AdapterDbType = "AppSettings:AdapterDbType";
    /// <summary>Adapter 中间库连接字符串。</summary>
    public const string AdapterDbConnectionString = "AppSettings:AdapterDbConnectionString";
    /// <summary>是否启用 Adapter 数据同步。</summary>
    public const string AdapterSyncEnabled = "AppSettings:AdapterSyncEnabled";
    /// <summary>Adapter 事务最大重试次数。</summary>
    public const string AdapterTxMaxRetry = "AppSettings:AdapterTxMaxRetry";
    /// <summary>Adapter 事务重试间隔（秒）。</summary>
    public const string AdapterTxRetryIntervalSec = "AppSettings:AdapterTxRetryIntervalSec";
    /// <summary>Adapter 默认站点 ID。</summary>
    public const string AdapterDefaultSiteId = "AppSettings:AdapterDefaultSiteId";
    /// <summary>Adapter 默认库存分类编码。</summary>
    public const string AdapterDefaultInventoryClassCode = "AppSettings:AdapterDefaultInventoryClassCode";
    /// <summary>Adapter 默认库存类型名称。</summary>
    public const string AdapterDefaultInventoryTypeName = "AppSettings:AdapterDefaultInventoryTypeName";
    /// <summary>Adapter 系统用户 ID。</summary>
    public const string AdapterSystemUserId = "AppSettings:AdapterSystemUserId";

    /// <summary>Web 静态资源路径。</summary>
    public const string WebPath = "AppSettings:WebPath";
    /// <summary>服务端文件路径。</summary>
    public const string ServerPath = "AppSettings:ServerPath";
    /// <summary>日志保留天数。</summary>
    public const string LogRetainDays = "AppSettings:LogRetainDays";
}
