using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Scutum.Erp;

/// <summary>
/// 鼎捷 ERP 网关 DI 注册扩展。
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 注册鼎捷 TIPTOPServiceGateWay 客户端。
    /// 网关地址（DigiwinTiptopUrl）未配置时仍注册客户端，保证依赖方可正常注入；
    /// 实际调用时由 <see cref="DigiwinGatewayClient"/> 抛出 <see cref="DigiwinGatewayException"/> 提示未配置。
    /// </summary>
    public static IServiceCollection AddScutumErp(this IServiceCollection services, IConfiguration configuration)
    {
        var options = configuration.GetDigiwinTiptopOptions();

        services.AddSingleton(options);
        services.AddSingleton<IDigiwinGatewayClient, DigiwinGatewayClient>();
        return services;
    }
}
