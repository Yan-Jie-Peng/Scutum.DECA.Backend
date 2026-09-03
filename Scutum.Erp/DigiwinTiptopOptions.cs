namespace Scutum.Erp;

/// <summary>
/// 鼎捷 TIPTOPServiceGateWay 客户端配置。
/// </summary>
public sealed class DigiwinTiptopOptions
{
    /// <summary>
    /// WebService 网关地址（完整端点，需与 ERP 现场确认）。为空视为未启用。
    /// </summary>
    public string? Url { get; set; }

    /// <summary>Access/Authentication.user。</summary>
    public string? User { get; set; }

    /// <summary>Access/Authentication.password。</summary>
    public string? Password { get; set; }

    /// <summary>Access/Connection.application。</summary>
    public string? Application { get; set; }

    /// <summary>Access/Connection.source（MES 服务器地址标识）。</summary>
    public string? Source { get; set; }

    /// <summary>Access/Organization.name。</summary>
    public string? Organization { get; set; }

    /// <summary>Access/Locale.language。</summary>
    public string? Locale { get; set; }

    /// <summary>
    /// HTTP 超时秒数，默认 30。
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;
}
