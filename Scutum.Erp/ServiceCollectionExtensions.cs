using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Scutum.Erp;

/// <summary>
/// 鼎捷 ERP 网关 DI 注册扩展。
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 注册鼎捷 TIPTOPServiceGateWay 客户端；未配置网关地址（DigiwinTiptopUrl 为空）时不注册。
    /// </summary>
    public static IServiceCollection AddScutumErp(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetDigiwinTiptopOptions();
        if (string.IsNullOrWhiteSpace(options.Url))
            return services;

        services.AddSingleton(options);
        services.AddSingleton<IDigiwinGatewayClient, DigiwinGatewayClient>();
        return services;
    }
}
