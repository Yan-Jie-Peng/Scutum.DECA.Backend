using Microsoft.Extensions.DependencyInjection;
using Scutum.Rules;

namespace Scutum.Api.Extensions
{
    /// <summary>
    /// IServiceCollection 扩展方法
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// 自动扫描并注册所有应用服务
        /// 使用 Scrutor 库自动匹配 IXxxService 接口 XxxService 实现
        /// </summary>
        /// <param name="services">服务集合</param>
        /// <returns>服务集合</returns>
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // 获取 Service 程序集
            var serviceAssembly = typeof(Scutum.Service.MasterDataService).Assembly;

            // 使用 Scrutor 自动扫描并注册服务
            services.Scan(scan => scan
                // Service 程序集扫描
                .FromAssemblies(serviceAssembly)
                // 添加所有以 "Service" 结尾的类
                .AddClasses(classes => classes
                    .Where(type => type.Name.EndsWith("Service") && !type.IsAbstract))
                // 匹配对应的接口（MasterDataService -> IMasterDataService）
                .AsMatchingInterface()
                // 使用 Scoped 生命周期
                .WithScopedLifetime()
            );

            // 规则引擎
            services.AddSingleton<IRuleEngine, RuleEngineHost>();
            // 单独注册单例服务（不适合自动扫描的特殊服务）
            services.AddSingleton<Scutum.IIoT.DataSupervisor>();
            services.AddSingleton<Scutum.Alarming.DataSupervisor>();

            return services;
        }
    }
}
