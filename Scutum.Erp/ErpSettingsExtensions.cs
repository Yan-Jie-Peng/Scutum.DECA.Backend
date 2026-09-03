using Microsoft.Extensions.Configuration;

namespace Scutum.Erp;

/// <summary>
/// 读取鼎捷 ERP 网关配置。
/// </summary>
public static class ErpSettingsExtensions
{
    /// <summary>
    /// 从配置读取 <see cref="DigiwinTiptopOptions"/>；未配置或超时无效时取默认 30。
    /// </summary>
    public static DigiwinTiptopOptions GetDigiwinTiptopOptions(this IConfiguration configuration)
    {
        var timeout = configuration.GetValue<int?>(ErpSettingsKeys.DigiwinTiptopTimeout);
        return new DigiwinTiptopOptions
        {
            Url = configuration[ErpSettingsKeys.DigiwinTiptopUrl],
            User = configuration[ErpSettingsKeys.DigiwinTiptopUser],
            Password = configuration[ErpSettingsKeys.DigiwinTiptopPassword],
            Application = configuration[ErpSettingsKeys.DigiwinTiptopApplication],
            Source = configuration[ErpSettingsKeys.DigiwinTiptopSource],
            Organization = configuration[ErpSettingsKeys.DigiwinTiptopOrganization],
            Locale = configuration[ErpSettingsKeys.DigiwinTiptopLocale],
            TimeoutSeconds = timeout is > 0 ? timeout.Value : 30
        };
    }
}
