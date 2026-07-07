using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Scutum.Core;

/// <summary>
/// <see cref="AppSettingsKeys"/> 对应的强类型读取/写入扩展，集中维护默认值。
/// </summary>
public static class AppSettingsExtensions
{
    private static readonly object WriteLock = new();
    private const string AppsettingsFileName = "appsettings.json";
    private static readonly JsonLoadSettings JsonLoadSettings = new() { CommentHandling = CommentHandling.Ignore };

    #region Get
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

    #endregion

    #region Set

    /// <summary>写入关系型数据库连接字符串。</summary>
    public static void SetRdbmsConnectionString(this IConfiguration configuration, string? value) =>
        WriteAppSetting(configuration, AppSettingsKeys.RdbmsConnectionString, value);

    /// <summary>写入关系型数据库连接字符串（异步）。</summary>
    public static Task SetRdbmsConnectionStringAsync(this IConfiguration configuration, string? value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.RdbmsConnectionString, value, cancellationToken);

    /// <summary>写入数据库连接池大小。</summary>
    public static void SetPoolSize(this IConfiguration configuration, int value) =>
        WriteAppSetting(configuration, AppSettingsKeys.PoolSize, value);

    /// <summary>写入数据库连接池大小（异步）。</summary>
    public static Task SetPoolSizeAsync(this IConfiguration configuration, int value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.PoolSize, value, cancellationToken);

    /// <summary>写入 MQTT 端口。</summary>
    public static void SetMqttPort(this IConfiguration configuration, int value) =>
        WriteAppSetting(configuration, AppSettingsKeys.MqttPort, value);

    /// <summary>写入 MQTT 端口（异步）。</summary>
    public static Task SetMqttPortAsync(this IConfiguration configuration, int value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.MqttPort, value, cancellationToken);

    /// <summary>写入 MQTT 用户名。</summary>
    public static void SetMqttUserName(this IConfiguration configuration, string? value) =>
        WriteAppSetting(configuration, AppSettingsKeys.MqttUserName, value);

    /// <summary>写入 MQTT 用户名（异步）。</summary>
    public static Task SetMqttUserNameAsync(this IConfiguration configuration, string? value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.MqttUserName, value, cancellationToken);

    /// <summary>写入 MQTT 密码。</summary>
    public static void SetMqttPassword(this IConfiguration configuration, string? value) =>
        WriteAppSetting(configuration, AppSettingsKeys.MqttPassword, value);

    /// <summary>写入 MQTT 密码（异步）。</summary>
    public static Task SetMqttPasswordAsync(this IConfiguration configuration, string? value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.MqttPassword, value, cancellationToken);

    /// <summary>写入是否启用 Adapter 数据同步。</summary>
    public static void SetAdapterSyncEnabled(this IConfiguration configuration, bool value) =>
        WriteAppSetting(configuration, AppSettingsKeys.AdapterSyncEnabled, value);

    /// <summary>写入是否启用 Adapter 数据同步（异步）。</summary>
    public static Task SetAdapterSyncEnabledAsync(this IConfiguration configuration, bool value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.AdapterSyncEnabled, value, cancellationToken);

    /// <summary>写入 Adapter 中间库连接字符串。</summary>
    public static void SetAdapterDbConnectionString(this IConfiguration configuration, string? value) =>
        WriteAppSetting(configuration, AppSettingsKeys.AdapterDbConnectionString, value);

    /// <summary>写入 Adapter 中间库连接字符串（异步）。</summary>
    public static Task SetAdapterDbConnectionStringAsync(this IConfiguration configuration, string? value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.AdapterDbConnectionString, value, cancellationToken);

    /// <summary>写入 Adapter 事务最大重试次数。</summary>
    public static void SetAdapterTxMaxRetry(this IConfiguration configuration, int value) =>
        WriteAppSetting(configuration, AppSettingsKeys.AdapterTxMaxRetry, value);

    /// <summary>写入 Adapter 事务最大重试次数（异步）。</summary>
    public static Task SetAdapterTxMaxRetryAsync(this IConfiguration configuration, int value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.AdapterTxMaxRetry, value, cancellationToken);

    /// <summary>写入 Adapter 事务重试间隔（秒）。</summary>
    public static void SetAdapterTxRetryIntervalSec(this IConfiguration configuration, int value) =>
        WriteAppSetting(configuration, AppSettingsKeys.AdapterTxRetryIntervalSec, value);

    /// <summary>写入 Adapter 事务重试间隔（秒）（异步）。</summary>
    public static Task SetAdapterTxRetryIntervalSecAsync(this IConfiguration configuration, int value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.AdapterTxRetryIntervalSec, value, cancellationToken);

    /// <summary>写入 Adapter 默认站点 ID。</summary>
    public static void SetAdapterDefaultSiteId(this IConfiguration configuration, int value) =>
        WriteAppSetting(configuration, AppSettingsKeys.AdapterDefaultSiteId, value);

    /// <summary>写入 Adapter 默认站点 ID（异步）。</summary>
    public static Task SetAdapterDefaultSiteIdAsync(this IConfiguration configuration, int value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.AdapterDefaultSiteId, value, cancellationToken);

    /// <summary>写入 Adapter 默认库存分类编码。</summary>
    public static void SetAdapterDefaultInventoryClassCode(this IConfiguration configuration, string? value) =>
        WriteAppSetting(configuration, AppSettingsKeys.AdapterDefaultInventoryClassCode, value);

    /// <summary>写入 Adapter 默认库存分类编码（异步）。</summary>
    public static Task SetAdapterDefaultInventoryClassCodeAsync(this IConfiguration configuration, string? value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.AdapterDefaultInventoryClassCode, value, cancellationToken);

    /// <summary>写入 Adapter 默认库存类型名称。</summary>
    public static void SetAdapterDefaultInventoryTypeName(this IConfiguration configuration, string? value) =>
        WriteAppSetting(configuration, AppSettingsKeys.AdapterDefaultInventoryTypeName, value);

    /// <summary>写入 Adapter 默认库存类型名称（异步）。</summary>
    public static Task SetAdapterDefaultInventoryTypeNameAsync(this IConfiguration configuration, string? value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.AdapterDefaultInventoryTypeName, value, cancellationToken);

    /// <summary>写入 Adapter 系统用户 ID。</summary>
    public static void SetAdapterSystemUserId(this IConfiguration configuration, int value) =>
        WriteAppSetting(configuration, AppSettingsKeys.AdapterSystemUserId, value);

    /// <summary>写入 Adapter 系统用户 ID（异步）。</summary>
    public static Task SetAdapterSystemUserIdAsync(this IConfiguration configuration, int value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.AdapterSystemUserId, value, cancellationToken);

    /// <summary>写入 Web 静态资源路径。</summary>
    public static void SetWebPath(this IConfiguration configuration, string? value) =>
        WriteAppSetting(configuration, AppSettingsKeys.WebPath, value);

    /// <summary>写入 Web 静态资源路径（异步）。</summary>
    public static Task SetWebPathAsync(this IConfiguration configuration, string? value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.WebPath, value, cancellationToken);

    /// <summary>写入服务端文件路径。</summary>
    public static void SetServerPath(this IConfiguration configuration, string? value) =>
        WriteAppSetting(configuration, AppSettingsKeys.ServerPath, value);

    /// <summary>写入服务端文件路径（异步）。</summary>
    public static Task SetServerPathAsync(this IConfiguration configuration, string? value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.ServerPath, value, cancellationToken);

    /// <summary>写入日志保留天数。</summary>
    public static void SetLogRetainDays(this IConfiguration configuration, int value) =>
        WriteAppSetting(configuration, AppSettingsKeys.LogRetainDays, value);

    /// <summary>写入日志保留天数（异步）。</summary>
    public static Task SetLogRetainDaysAsync(this IConfiguration configuration, int value, CancellationToken cancellationToken = default) =>
        WriteAppSettingAsync(configuration, AppSettingsKeys.LogRetainDays, value, cancellationToken);

    #endregion

    #region Write helpers

    private static string GetAppsettingsFilePath() =>
        Path.Combine(AppContext.BaseDirectory, AppsettingsFileName);

    private static string GetPropertyName(string configKey)
    {
        var prefix = AppSettingsKeys.Section + ":";
        if (!configKey.StartsWith(prefix, StringComparison.Ordinal))
            throw new ArgumentException($"配置键必须位于 {AppSettingsKeys.Section} 节下: {configKey}", nameof(configKey));

        return configKey[prefix.Length..];
    }

    private static JObject LoadAppsettingsRoot(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"未找到配置文件 {AppsettingsFileName}", filePath);

        try
        {
            var json = File.ReadAllText(filePath);
            return JObject.Parse(json, JsonLoadSettings);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException($"配置文件 {AppsettingsFileName} 格式错误: {ex.Message}", ex);
        }
    }

    private static JObject GetOrCreateAppSettingsSection(JObject root)
    {
        if (root[AppSettingsKeys.Section] is not JObject section)
        {
            section = new JObject();
            root[AppSettingsKeys.Section] = section;
        }

        return section;
    }

    private static void WriteAppSetting(IConfiguration configuration, string configKey, JToken value)
    {
        var filePath = GetAppsettingsFilePath();
        lock (WriteLock)
        {
            var root = LoadAppsettingsRoot(filePath);
            var section = GetOrCreateAppSettingsSection(root);
            section[GetPropertyName(configKey)] = value;
            File.WriteAllText(filePath, root.ToString(Formatting.Indented));
        }

        ReloadConfiguration(configuration);
    }

    private static async Task WriteAppSettingAsync(
        IConfiguration configuration,
        string configKey,
        JToken value,
        CancellationToken cancellationToken)
    {
        var filePath = GetAppsettingsFilePath();
        string updatedJson;
        lock (WriteLock)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var root = LoadAppsettingsRoot(filePath);
            var section = GetOrCreateAppSettingsSection(root);
            section[GetPropertyName(configKey)] = value;
            updatedJson = root.ToString(Formatting.Indented);
        }

        await File.WriteAllTextAsync(filePath, updatedJson, cancellationToken).ConfigureAwait(false);
        ReloadConfiguration(configuration);
    }

    private static void WriteAppSetting<T>(IConfiguration configuration, string configKey, T value) =>
        WriteAppSetting(configuration, configKey, value is null ? JValue.CreateNull() : JToken.FromObject(value));

    private static Task WriteAppSettingAsync<T>(
        IConfiguration configuration,
        string configKey,
        T value,
        CancellationToken cancellationToken) =>
        WriteAppSettingAsync(configuration, configKey, value is null ? JValue.CreateNull() : JToken.FromObject(value), cancellationToken);

    private static void ReloadConfiguration(IConfiguration configuration)
    {
        if (configuration is IConfigurationRoot root)
            root.Reload();
    }

    #endregion
}
