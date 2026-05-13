using System;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using DevExpress.XtraReports.Web.Extensions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Web;
using Scutum.Api;
using Scutum.Api.Extensions;

try
{
    const string hslAuthorizationCode = "428d6a14-6a5c-4f25-9ded-cafd912570f9";

    if (!HslCommunication.Authorization.SetAuthorizationCode(hslAuthorizationCode))
    {
        Console.Error.WriteLine("HslCommunication 验证失败");
        Console.Error.WriteLine($"失败代码: {hslAuthorizationCode}");
        Environment.ExitCode = -1;
        return;
    }

    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
    // Register reporting services in an application's dependency injection container.
    builder.Services.AddDevExpressControls();
    builder.Services.ConfigureReportingServices(configurator => {
        if (builder.Environment.IsDevelopment())
        {
            configurator.UseDevelopmentMode();
        }
        configurator.ConfigureReportDesigner(designerConfigurator => {
        });
        configurator.ConfigureWebDocumentViewer(viewerConfigurator => {
            // Use cache for document generation and export.
            // This setting is necessary in asynchronous mode and when a report has interactive or drill down features.
            viewerConfigurator.UseCachedReportSourceBuilder();
        });
    });

    builder.Services.AddScoped<ReportStorageWebExtension, CustomReportStorageWebExtension>();

    builder.Logging.SetMinimumLevel(LogLevel.Error);

    builder.Host.UseNLog();

    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

    var startup = new Startup(builder.Configuration);

    startup.ConfigureServices(builder.Services);

    builder.Host.ConfigureContainer<ContainerBuilder>(startup.ConfigureContainer);

    WebApplication app = builder.Build();

    // Initialize reporting services.
    app.UseDevExpressControls();
    startup.Configure(app);

    app.Run();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Exception Msg: {ex.Message}");
    Console.Error.WriteLine($"Exception Name: {ex.GetType().FullName}");
    Console.Error.WriteLine($"Exception StackTrace: {ex.StackTrace}");

    if (ex.InnerException != null)
    {
        Console.Error.WriteLine($"InnerException Msg: {ex.InnerException.Message}");
    }

    Environment.ExitCode = 1;
    throw;
}
