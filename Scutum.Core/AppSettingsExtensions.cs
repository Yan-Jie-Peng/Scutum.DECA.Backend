using Microsoft.Extensions.Configuration;

namespace Scutum.Core;

/// <summary>
/// <see cref="AppSettingsKeys"/> 对应的强类型读取扩展，集中维护默认值。
/// </summary>
public static class AppSettingsExtensions
{
    public static string? GetRdbmsConnectionString(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.RdbmsConnectionString];

    public static int GetPoolSize(this IConfiguration configuration)
    {
        var poolSize = configuration.GetValue(AppSettingsKeys.PoolSize, 0);
        return poolSize <= 0 ? 300 : poolSize;
    }

    public static int GetMqttPort(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.MqttPort, 0);

    public static string? GetMqttUserName(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.MqttUserName];

    public static string? GetMqttPassword(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.MqttPassword];

    public static bool IsAdapterSyncEnabled(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.AdapterSyncEnabled, true);

    public static string? GetAdapterDbConnectionString(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.AdapterDbConnectionString];

    public static int GetAdapterTxMaxRetry(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.AdapterTxMaxRetry, 5);

    public static int GetAdapterTxRetryIntervalSec(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.AdapterTxRetryIntervalSec, 300);

    public static int GetAdapterDefaultSiteId(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.AdapterDefaultSiteId, 1);

    public static string? GetAdapterDefaultInventoryClassCode(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.AdapterDefaultInventoryClassCode];

    public static string? GetAdapterDefaultInventoryTypeName(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.AdapterDefaultInventoryTypeName];

    public static int GetAdapterSystemUserId(this IConfiguration configuration)
    {
        var userId = configuration.GetValue(AppSettingsKeys.AdapterSystemUserId, 1);
        return userId > 0 ? userId : 1;
    }

    public static string? GetWebPath(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.WebPath];

    public static string? GetServerPath(this IConfiguration configuration) =>
        configuration[AppSettingsKeys.ServerPath];

    public static int GetLogRetainDays(this IConfiguration configuration) =>
        configuration.GetValue(AppSettingsKeys.LogRetainDays, 30);
}
