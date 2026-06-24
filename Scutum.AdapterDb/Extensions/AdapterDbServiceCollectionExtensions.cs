using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Scutum.AdapterDb.Handlers;
using Scutum.AdapterDb.Jobs;
using Scutum.AdapterDb.Sync;
using Scutum.Core;

namespace Scutum.AdapterDb.Extensions;

/// <summary>
/// AdapterDb 依赖注入扩展；<c>AdapterSyncEnabled=false</c> 或连接串为空时不注册。
/// </summary>
public static class AdapterDbServiceCollectionExtensions
{
    /// <summary>
    /// 注册中间库 DbContext、同步服务、入出站处理器与 Quartz Job 类型。
    /// </summary>
    public static IServiceCollection AddScutumAdapterDb(this IServiceCollection services, IConfiguration configuration)
    {
        var conn = configuration["AppSettings:AdapterDbConnectionString"];
        var enabled = configuration.GetValue("AppSettings:AdapterSyncEnabled", true);
        if (!enabled || string.IsNullOrWhiteSpace(conn))
            return services;

        // 与主库 ScutumContext 一致：允许 DateTimeKind.Unspecified 读写 timestamp without time zone
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        services.AddDbContextFactory<AdapterDbContext>(options => options.UseNpgsql(conn));

        services.AddScoped<AdapterLookupHelper>();
        services.AddScoped<AdapterSyncOutboxService>();
        services.AddScoped<AdapterRetryPolicy>();
        services.AddScoped<AdapterOutboundHelper>();
        services.AddScoped<AdapterSyncCoordinator>();

        services.AddScoped<IAdapterInboundHandler, ExInventoryInboundHandler>();
        services.AddScoped<IAdapterInboundHandler, RxMfgOrderInboundHandler>();
        services.AddScoped<IAdapterInboundHandler, RxMaterialInfoInboundHandler>();
        services.AddScoped<IAdapterInboundHandler, RxProductInfoInboundHandler>();
        services.AddScoped<IAdapterInboundHandler, RxIqcNotificationInboundHandler>();
        services.AddScoped<IAdapterInboundHandler, RxOqcNotificationInboundHandler>();

        services.AddScoped<IAdapterOutboundHandler, TxMfgOrderOutboundHandler>();
        services.AddScoped<IAdapterOutboundHandler, TxMaterialInfoOutboundHandler>();
        services.AddScoped<IAdapterOutboundHandler, TxProductInfoOutboundHandler>();
        services.AddScoped<IAdapterOutboundHandler, TxIqcResultOutboundHandler>();
        services.AddScoped<IAdapterOutboundHandler, TxOqcResultOutboundHandler>();

        services.AddTransient<AdapterRxSyncJob>();
        services.AddTransient<AdapterTxProduceJob>();
        services.AddTransient<AdapterTxResultJob>();
        services.AddTransient<AdapterTxRetryJob>();

        return services;
    }

    /// <summary>中间库同步是否已启用（配置开关 + 连接串）</summary>
    public static bool IsAdapterDbEnabled(IConfiguration configuration)
    {
        var enabled = configuration.GetValue("AppSettings:AdapterSyncEnabled", true);
        var conn = configuration["AppSettings:AdapterDbConnectionString"];
        return enabled && !string.IsNullOrWhiteSpace(conn);
    }
}
