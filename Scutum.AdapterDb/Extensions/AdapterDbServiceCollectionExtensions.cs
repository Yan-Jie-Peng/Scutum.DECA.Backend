using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Scutum.AdapterDb.Handlers;
using Scutum.AdapterDb.Jobs;
using Scutum.AdapterDb.Sync;
using Scutum.Core;

namespace Scutum.AdapterDb.Extensions;

public static class AdapterDbServiceCollectionExtensions
{
    public static IServiceCollection AddScutumAdapterDb(this IServiceCollection services, IConfiguration configuration)
    {
        var conn = configuration["AppSettings:AdapterDbConnectionString"];
        var enabled = configuration.GetValue("AppSettings:AdapterSyncEnabled", true);
        if (!enabled || string.IsNullOrWhiteSpace(conn))
            return services;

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

    public static bool IsAdapterDbEnabled(IConfiguration configuration)
    {
        var enabled = configuration.GetValue("AppSettings:AdapterSyncEnabled", true);
        var conn = configuration["AppSettings:AdapterDbConnectionString"];
        return enabled && !string.IsNullOrWhiteSpace(conn);
    }
}
