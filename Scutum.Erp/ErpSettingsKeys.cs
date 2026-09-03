namespace Scutum.Erp;

/// <summary>
/// appsettings.json 中鼎捷 ERP 网关配置键。
/// </summary>
public static class ErpSettingsKeys
{
    /// <summary>AppSettings 配置节名称（与主库配置同节）。</summary>
    public const string Section = "AppSettings";

    /// <summary>鼎捷 WebService 网关地址。</summary>
    public const string DigiwinTiptopUrl = "AppSettings:DigiwinTiptopUrl";

    /// <summary>认证用户名。</summary>
    public const string DigiwinTiptopUser = "AppSettings:DigiwinTiptopUser";

    /// <summary>认证密码。</summary>
    public const string DigiwinTiptopPassword = "AppSettings:DigiwinTiptopPassword";

    /// <summary>Connection.application。</summary>
    public const string DigiwinTiptopApplication = "AppSettings:DigiwinTiptopApplication";

    /// <summary>Connection.source（MES 服务器地址标识）。</summary>
    public const string DigiwinTiptopSource = "AppSettings:DigiwinTiptopSource";

    /// <summary>Organization.name。</summary>
    public const string DigiwinTiptopOrganization = "AppSettings:DigiwinTiptopOrganization";

    /// <summary>Locale.language。</summary>
    public const string DigiwinTiptopLocale = "AppSettings:DigiwinTiptopLocale";

    /// <summary>HTTP 超时秒数。</summary>
    public const string DigiwinTiptopTimeout = "AppSettings:DigiwinTiptopTimeout";
}
