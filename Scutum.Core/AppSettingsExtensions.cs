using Microsoft.Extensions.Configuration;

namespace Scutum.Core;

/// <summary>
/// <see cref="AppSettingsKeys"/> 对应的强类型读取扩展，集中维护默认值。
/// </summary>
public static class AppSettingsExtensions
{
    /// <summary>读取关系型数据库连接字符串。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>连接字符串；未配置时返回 <c>null</c>。</returns>
    public static string? GetRdbmsConnectionString(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.RdbmsConnectionString];

    /// <summary>读取数据库连接池大小，未配置或无效时默认 300。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>连接池大小。</returns>
    public static int GetPoolSize(this IConfiguration configuration)
    {
        var poolSize = configuration.GetValue(AppSettingsKeys.PoolSize, 0);
        return poolSize <= 0 ? 300 : poolSize;
    }

    /// <summary>读取 MQTT 端口。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>MQTT 端口。</returns>
    public static int GetMqttPort(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.MqttPort, 0);

    /// <summary>读取 MQTT 用户名。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>MQTT 用户名；未配置时返回 <c>null</c>。</returns>
    public static string? GetMqttUserName(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.MqttUserName];

    /// <summary>读取 MQTT 密码。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>MQTT 密码；未配置时返回 <c>null</c>。</returns>
    public static string? GetMqttPassword(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.MqttPassword];

    /// <summary>读取是否启用 Adapter 数据同步，默认 <c>true</c>。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>是否启用同步。</returns>
    public static bool IsAdapterSyncEnabled(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.AdapterSyncEnabled, true);

    /// <summary>读取 Adapter 中间库连接字符串。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>连接字符串；未配置时返回 <c>null</c>。</returns>
    public static string? GetAdapterDbConnectionString(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.AdapterDbConnectionString];

    /// <summary>读取 Adapter 事务最大重试次数，默认 5。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>最大重试次数。</returns>
    public static int GetAdapterTxMaxRetry(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.AdapterTxMaxRetry, 5);

    /// <summary>读取 Adapter 事务重试间隔（秒），默认 300。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>重试间隔秒数。</returns>
    public static int GetAdapterTxRetryIntervalSec(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.AdapterTxRetryIntervalSec, 300);

    /// <summary>读取 Adapter 默认站点 ID，默认 1。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>站点 ID。</returns>
    public static int GetAdapterDefaultSiteId(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.AdapterDefaultSiteId, 1);

    /// <summary>读取 Adapter 默认库存分类编码。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>库存分类编码；未配置时返回 <c>null</c>。</returns>
    public static string? GetAdapterDefaultInventoryClassCode(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.AdapterDefaultInventoryClassCode];

    /// <summary>读取 Adapter 默认库存类型名称。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>库存类型名称；未配置时返回 <c>null</c>。</returns>
    public static string? GetAdapterDefaultInventoryTypeName(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.AdapterDefaultInventoryTypeName];

    /// <summary>读取 Adapter 系统用户 ID，未配置或无效时默认 1。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>系统用户 ID。</returns>
    public static int GetAdapterSystemUserId(this IConfiguration configuration)
    {
        var userId = configuration.GetValue(AppSettingsKeys.AdapterSystemUserId, 1);
        return userId > 0 ? userId : 1;
    }

    /// <summary>读取 Web 静态资源路径。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>Web 路径；未配置时返回 <c>null</c>。</returns>
    public static string? GetWebPath(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.WebPath];

    /// <summary>读取服务端文件路径。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>服务端路径；未配置时返回 <c>null</c>。</returns>
    public static string? GetServerPath(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.ServerPath];

    /// <summary>读取日志保留天数，默认 30。</summary>
    /// <param name="configuration">应用配置。</param>
    /// <returns>日志保留天数。</returns>
    public static int GetLogRetainDays(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.LogRetainDays, 30);
}
