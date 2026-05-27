using System;
using Autofac;
using Autofac.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog.Web;
using Scutum.Api;

try
{
    WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

    builder.Logging.SetMinimumLevel(LogLevel.Error);

    builder.Host.UseNLog();

    builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

    var startup = new Startup(builder.Configuration);

    startup.ConfigureServices(builder.Services);

    builder.Host.ConfigureContainer<ContainerBuilder>(startup.ConfigureContainer);

    WebApplication app = builder.Build();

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
