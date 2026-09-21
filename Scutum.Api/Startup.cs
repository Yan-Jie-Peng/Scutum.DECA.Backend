using System;
using System.IO;
using System.Reflection;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Scutum.AdapterDb.Extensions;
using Scutum.Api.Profiles;
using Scutum.Erp;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace Scutum.Api
{
    /// <summary>应用程序启动配置。</summary>
    public class Startup
    {
        private readonly IConfiguration _Configuration;

        /// <summary>初始化启动配置。</summary>
        /// <param name="configuration">应用配置。</param>
        public Startup(IConfiguration configuration)
        {
            _Configuration = configuration;
        }

        /// <summary>注册依赖注入服务。</summary>
        /// <param name="services">服务集合。</param>
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            // 使用 AutoMapper 扫描 Profile（避免版本差异导致的重载匹配错误）
            services.AddAutoMapper(cfg => { }, typeof(AutoMapperProfiler).Assembly);
            services.AddMemoryCache(); // 注册内存缓存

            // 注册各项服务
            ConfigureServiceBuilder cfgServiceBuilder = new ConfigureServiceBuilder(services, _Configuration);
            // 注册系统服务
            cfgServiceBuilder.AddAppService();
            // 注册 MVC 扩展
            cfgServiceBuilder.AddControllerExtensions();
            // 注册 Swagger 生成
            cfgServiceBuilder.AddSwaggerGenerator();
            // 注册跨域访问服务
            cfgServiceBuilder.AddCors();
            // 注册性能监控
            cfgServiceBuilder.AddMiniProfiler();
            // 注册认证服务
            cfgServiceBuilder.AddJwtAuth();
            // 注册数据验证服务
            cfgServiceBuilder.AddFluentValidationService();
            // 注册 API 行为扩展
            cfgServiceBuilder.AddInvalidModelStateResponse();
            // 注册 DbContext
            cfgServiceBuilder.AddDbContext();
            // 注册 AdapterDb 中间库同步
            services.AddScutumAdapterDb(_Configuration);
            // 注册鼎捷 ERP 网关客户端
            services.AddScutumErp(_Configuration);
            // 注册 QuartzJob 定时任务
            cfgServiceBuilder.AddQuartzJob();
            // 注入数采服务
            services.AddHostedService<HostedService.DaqHostedService>();
        }

        /// <summary>配置 HTTP 请求管道。</summary>
        /// <param name="app">Web 应用程序。</param>
        public void Configure(WebApplication app)
        {
            // 启用路由 Endpoint 匹配
            app.UseRouting();

            // 配置静态资源映射-附件地址
            string basePath = AppContext.BaseDirectory;
            var filePath = Path.Combine(basePath, "Upload", "Attachment");
            if (!Directory.Exists(filePath))
                Directory.CreateDirectory(filePath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(filePath),
                RequestPath = "/Files"
            });
            // 配置静态资源映射-图标地址
            var iconPath = Path.Combine(basePath, "Upload", "Icon");
            if (!Directory.Exists(iconPath))
                Directory.CreateDirectory(iconPath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(iconPath),
                RequestPath = "/Icons"
            });
            // 配置静态资源映射-能源图片地址
            var energyImagePath = Path.Combine(basePath, "Upload", "EnergyImage");
            if (!Directory.Exists(energyImagePath))
                Directory.CreateDirectory(energyImagePath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(energyImagePath),
                RequestPath = "/EnergyImages"
            });
            // 更新包常见扩展名（如 .wgt）默认无 MIME，需显式注册才能被静态文件中间件提供
            var updatePackContentTypes = new FileExtensionContentTypeProvider();
            updatePackContentTypes.Mappings[".wgt"] = "application/octet-stream";
            // 配置静态资源映射-HMI更新地址
            var hmiUpdatePackPath = Path.Combine(basePath, "Upload", "Hmi");
            if (!Directory.Exists(hmiUpdatePackPath))
                Directory.CreateDirectory(hmiUpdatePackPath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(hmiUpdatePackPath),
                RequestPath = "/Hmi",
                ContentTypeProvider = updatePackContentTypes
            });
            // 配置静态资源映射-平板更新地址
            var padUpdatePackPath = Path.Combine(basePath, "Upload", "Pad");
            if (!Directory.Exists(padUpdatePackPath))
                Directory.CreateDirectory(padUpdatePackPath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(padUpdatePackPath),
                RequestPath = "/Pad",
                ContentTypeProvider = updatePackContentTypes
            });
            var tvUpdatePackPath = Path.Combine(basePath, "Upload", "TV");
            if (!Directory.Exists(tvUpdatePackPath))
                Directory.CreateDirectory(tvUpdatePackPath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(tvUpdatePackPath),
                RequestPath = "/TV",
                ContentTypeProvider = updatePackContentTypes
            });
            // 配置静态资源映射-APP 图片
            var appCardPath = Path.Combine(basePath, "Upload", "AppCard");
            if (!Directory.Exists(appCardPath))
                Directory.CreateDirectory(appCardPath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(appCardPath),
                RequestPath = "/Cards"
            });
            // 配置静态资源映射-看板卡片
            var dashboardCardPath = Path.Combine(basePath, "Upload", "DashboardCard");
            if (!Directory.Exists(dashboardCardPath))
                Directory.CreateDirectory(dashboardCardPath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(dashboardCardPath),
                RequestPath = "/Dashboards"
            });
            // 配置静态资源映射-默认图片
            var defaultImagePath = Path.Combine(basePath, "Upload", "DefaultImage");
            if (!Directory.Exists(defaultImagePath))
                Directory.CreateDirectory(defaultImagePath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(defaultImagePath),
                RequestPath = "/DefaultImage"
            });
            // 配置静态资源映射-Scada 文件地址
            var scadaPath = Path.Combine(basePath, "Upload", "Scada");
            if (!Directory.Exists(scadaPath))
                Directory.CreateDirectory(scadaPath);
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(scadaPath),
                RequestPath = "/Scada"
            });

            // 配置跨域资源共享
            app.UseCors("AllRequests");

            // AutoMapper 配置已在 ConfigureServices 中完成
            // （方案A：使用 services.AddAutoMapper(...) 扫描 Profile，避免在 Configure 中手动解析 MapperConfigurationExpression）

            // 配置中间件，将 Swagger 作为 JSON 端点
            app.UseSwagger();
            // 配置中间件，令 swagger-ui 指向 Swagger JSON 端点
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/UiSetting/swagger.json", "UiSetting");
                c.SwaggerEndpoint("/swagger/Alarming/swagger.json", "Alarming");
                c.SwaggerEndpoint("/swagger/Aps/swagger.json", "Aps");
                c.SwaggerEndpoint("/swagger/Dashboard/swagger.json", "Dashboard");
                c.SwaggerEndpoint("/swagger/DataViz/swagger.json", "DataViz");
                c.SwaggerEndpoint("/swagger/DigitalEntity/swagger.json", "DigitalEntity");
                c.SwaggerEndpoint("/swagger/FactoryModel/swagger.json", "FactoryModel");
                c.SwaggerEndpoint("/swagger/Iot/swagger.json", "Iot");
                c.SwaggerEndpoint("/swagger/MaintMgmt/swagger.json", "MaintMgmt");
                c.SwaggerEndpoint("/swagger/MasterData/swagger.json", "MasterData");
                c.SwaggerEndpoint("/swagger/RawMaterialMgmt/swagger.json", "RawMaterialMgmt");
                c.SwaggerEndpoint("/swagger/WorkInProgressMgmt/swagger.json", "WorkInProgressMgmt");
                c.SwaggerEndpoint("/swagger/FinishedGoodsMgmt/swagger.json", "FinishedGoodsMgmt");
                c.SwaggerEndpoint("/swagger/LaborMgmt/swagger.json", "LaborMgmt");                
                c.SwaggerEndpoint("/swagger/Msg/swagger.json", "Msg");
                c.SwaggerEndpoint("/swagger/OrderMgmt/swagger.json", "OrderMgmt");
                c.SwaggerEndpoint("/swagger/PerfAnalysis/swagger.json", "PerfAnalysis");
                c.SwaggerEndpoint("/swagger/ProcessMgmt/swagger.json", "ProcessMgmt");
                c.SwaggerEndpoint("/swagger/QualityMgmt/swagger.json", "QualityMgmt");
                c.SwaggerEndpoint("/swagger/Server/swagger.json", "Server");
                c.SwaggerEndpoint("/swagger/SystemMgmt/swagger.json", "SystemMgmt");
                c.SwaggerEndpoint("/swagger/ToolingMgmt/swagger.json", "ToolingMgmt");
                c.SwaggerEndpoint("/swagger/Reporting/swagger.json", "Reporting");
                c.IndexStream = () => GetType().GetTypeInfo().Assembly.GetManifestResourceStream("Scutum.Api.index.html");
                c.DefaultModelExpandDepth(2);
                c.DefaultModelRendering(ModelRendering.Model);
                c.DefaultModelsExpandDepth(-1);
                c.DisplayOperationId();
                c.DisplayRequestDuration();
                c.DocExpansion(DocExpansion.None);
                //c.EnableDeepLinking();
                //c.EnableFilter();
                //c.ShowExtensions();
                c.ConfigObject.AdditionalItems.Add("persistAuthorization", "true");
                c.RoutePrefix = "";
            });

            // 启用 MiniProfiler 性能监控
            app.UseMiniProfiler();
            // 转发相关头应用到当前请求的匹配字段
            app.UseForwardedHeaders(new ForwardedHeadersOptions
            {
                ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
            });

            // 将 HTTP 请求重定向到 HTTPS 中间件
            app.UseHttpsRedirection();

            // 配置认证中间件（应在 UseRouting 与 UseEndpoints 之间）
            app.UseAuthentication(); // 认证
            app.UseAuthorization(); // 授权

            // 配置终结点路由 Controller, Action => EndPoint
            app.MapControllers();
        }
    }
}
