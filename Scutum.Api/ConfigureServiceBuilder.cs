using System;
using System.IO;
using System.Linq;
using System.Reflection;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json.Serialization;
using Quartz;
using Scutum.Api.Extensions;
using Scutum.Api.Filters;
using Scutum.Api.HostedService;
using Scutum.Core;
using Scutum.Data.Models;
using Swashbuckle.AspNetCore.Filters;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Scutum.Api
{
    /// <summary>
    /// 配置服务构建器
    /// </summary>
    public class ConfigureServiceBuilder
    {
        private readonly IServiceCollection _Services;
        private readonly IConfiguration _Configuration;

        /// <summary>
        /// 构造函数注入服务和配置
        /// </summary>
        /// <param name="services"></param>
        /// <param name="configuration"></param>
        public ConfigureServiceBuilder(IServiceCollection services, IConfiguration configuration)
        {
            _Services = services;
            _Configuration = configuration;
        }

        /// <summary>
        /// 
        /// </summary>
        public void AddCors()
        {
            _Services.AddCors(options =>
            {
                options.AddPolicy("AllRequests", policy =>
                {
                    policy
                        .AllowAnyOrigin()//允许任何源
                        .AllowAnyMethod()//允许任何方式
                        .AllowAnyHeader();//允许任何头
                });

                //一般采用这种方式
                options.AddPolicy("LimitRequests", policy =>
                {
                    policy
                        .WithOrigins(_Configuration["Jwt:Audience"])//支持多个域名端口，注意端口号后不要带/斜杆：比如localhost:8000/，是错的
                        .AllowAnyHeader()//Ensures that the policy allows any header.
                        .AllowAnyMethod();
                });
            });
        }

        /// <summary>
        /// 添加EF数据库上下文（Factory 优先：Singleton Factory 供后台监督器，Scoped DbContext 供业务 Service）
        /// </summary>
        public void AddDbContext()
        {
            string sDefaultConnection = _Configuration.GetRdbmsConnectionString();
            void ConfigureOptions(DbContextOptionsBuilder options)
            {
                options.UseNpgsql(sDefaultConnection);
                options.UseLazyLoadingProxies();
                AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            }

            _Services.AddDbContextFactory<ScutumContext>(ConfigureOptions);
            _Services.AddScoped(sp =>
                sp.GetRequiredService<IDbContextFactory<ScutumContext>>().CreateDbContext());
        }

        /// <summary>
        /// 添加Jwt授权
        /// </summary>
        public void AddJwtAuth()
        {
            //添加jwt验证器
            _Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddCookie()
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,//是否验证Issuer
                    ValidateAudience = true,//是否验证Audience
                    ValidateLifetime = true,//是否验证失效时间
                    ValidateIssuerSigningKey = true,//是否验证SecurityKey
                    ValidAudience = _Configuration["Jwt:Audience"],//Audience，订阅人
                    ValidIssuer = _Configuration["Jwt:Issuer"],//Issuer，发行人
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_Configuration["Jwt:SecurityKey"])),
                    ClockSkew = TimeSpan.FromSeconds(30),//过期时间容错值，解决服务器端时间不同步问题（秒）
                    RequireExpirationTime = true,
                };
            });
        }

        /// <summary>
        /// 添加Mvc
        /// </summary>
        public void AddControllerExtensions()
        {
            _Services
            .AddControllers(options =>
            {
                options.EnableEndpointRouting = false;
                options.Filters.Add<GlobalExceptionFilter>(); //注入异常处理过滤器
                options.Filters.Add<GlobalAuthorizationFilter>();//注入身份验证过滤器
            })
            //.SetCompatibilityVersion(CompatibilityVersion.Version_3_0)
            //.AddFluentValidation()
            .AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new DefaultContractResolver();
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
                options.SerializerSettings.DateFormatHandling = Newtonsoft.Json.DateFormatHandling.MicrosoftDateFormat;
                options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss"; //设置时间格式
            });

            _Services.AddSwaggerGenNewtonsoftSupport();
        }

        /// <summary>
        /// 
        /// </summary>
        public void AddSwaggerGenerator()
        {
            _Services.AddScoped<SwaggerGenerator>();
            _Services.AddSwaggerGen(option =>
            {
                option.SwaggerDoc("UiSetting", new OpenApiInfo
                {
                    Title = "自定义列",
                    Version = "2.0",
                    Description = "自定义列相关接口"
                });
                option.SwaggerDoc("Alarming", new OpenApiInfo
                {
                    Title = "报警管理",
                    Version = "2.0",
                    Description = "报警管理相关接口"
                });
                option.SwaggerDoc("Aps", new OpenApiInfo
                {
                    Title = "排产排程",
                    Version = "2.0",
                    Description = "排产排程相关接口"
                });
                option.SwaggerDoc("Dashboard", new OpenApiInfo
                {
                    Title = "看板管理",
                    Version = "2.0",
                    Description = "看板管理相关接口"
                });
                option.SwaggerDoc("DataViz", new OpenApiInfo
                {
                    Title = "数据可视化",
                    Version = "2.0",
                    Description = "Area 下 WorkCenter / WorkOrder 可视化概要接口"
                });
                option.SwaggerDoc("DigitalEntity", new OpenApiInfo
                {
                    Title = "数字化模型",
                    Version = "2.0",
                    Description = "数字化模型相关接口"
                });
                option.SwaggerDoc("FactoryModel", new OpenApiInfo
                {
                    Title = "工厂模型",
                    Version = "1.0",
                    Description = "工厂模型相关接口"
                });
                option.SwaggerDoc("Iot", new OpenApiInfo
                {
                    Title = "数采管理",
                    Version = "2.0",
                    Description = "数采管理相关接口"
                });
                option.SwaggerDoc("MaintMgmt", new OpenApiInfo
                {
                    Title = "设备运维管理",
                    Version = "2.0",
                    Description = "设备运维管理相关接口"
                });
                option.SwaggerDoc("MasterData", new OpenApiInfo
                {
                    Title = "主数据",
                    Version = "2.0",
                    Description = "主数据相关接口"
                });
                option.SwaggerDoc("RawMaterialMgmt", new OpenApiInfo
                {
                    Title = "原材料管理",
                    Version = "2.0",
                    Description = "原材料管理相关接口"
                });
                option.SwaggerDoc("WorkInProgressMgmt", new OpenApiInfo
                {
                    Title = "在制品管理",
                    Version = "2.0",
                    Description = "在制品管理相关接口"
                });
                option.SwaggerDoc("FinishedGoodsMgmt", new OpenApiInfo
                {
                    Title = "成品管理",
                    Version = "2.0",
                    Description = "成品产出查询及 MO 钻取相关接口"
                });
                option.SwaggerDoc("LaborMgmt", new OpenApiInfo
                {
                    Title = "劳动力管理",
                    Version = "2.0",
                    Description = "劳动力管理相关接口"
                });
                option.SwaggerDoc("Msg", new OpenApiInfo
                {
                    Title = "消息管理",
                    Version = "2.0",
                    Description = "消息管理相关接口"
                });
                option.SwaggerDoc("OrderMgmt", new OpenApiInfo
                {
                    Title = "订单管理",
                    Version = "2.0",
                    Description = "订单管理相关接口"
                });
                option.SwaggerDoc("PerfAnalysis", new OpenApiInfo
                {
                    Title = "性能分析",
                    Version = "2.0",
                    Description = "性能分析相关接口"
                });
                option.SwaggerDoc("ProcessMgmt", new OpenApiInfo
                {
                    Title = "工艺管理",
                    Version = "2.0",
                    Description = "工艺管理相关接口"
                });
                option.SwaggerDoc("QualityMgmt", new OpenApiInfo
                {
                    Title = "质量管理",
                    Version = "2.0",
                    Description = "质量管理相关接口"
                });
                option.SwaggerDoc("Server", new OpenApiInfo
                {
                    Title = "系统服务",
                    Version = "2.0",
                    Description = "系统服务相关接口"
                });
                option.SwaggerDoc("SystemMgmt", new OpenApiInfo
                {
                    Title = "系统管理",
                    Version = "2.0",
                    Description = "系统管理相关接口"
                });
                option.SwaggerDoc("ToolingMgmt", new OpenApiInfo
                {
                    Title = "工装管理",
                    Version = "2.0",
                    Description = "工装管理相关接口"
                });
                option.SwaggerDoc("Reporting", new OpenApiInfo
                {
                    Title = "打印模板",
                    Version = "2.0",
                    Description = "打印模板相关接口"
                });

                //添加头部锁内容
                option.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
                {
                    Description = "请输入带有Bearer的Token",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    BearerFormat = "JWT",
                    Scheme = "Bearer"
                });

                //开启加权小锁
                option.OperationFilter<AddResponseHeadersFilter>();
                option.OperationFilter<AppendAuthorizeToSummaryOperationFilter>();

                //在header中添加token，传递到后台
                option.OperationFilter<SecurityRequirementsOperationFilter>();

                var basePath = AppContext.BaseDirectory;
                var xmlPath = Path.Combine(basePath, "Scutum.Api.xml");
                var xmlPathByDtos = Path.Combine(basePath, "Scutum.Data.Dtos.xml");
                var xmlPathByCore = Path.Combine(basePath, "Scutum.Core.xml");
                option.IncludeXmlComments(xmlPath, true);
                option.IncludeXmlComments(xmlPathByCore);
                option.IncludeXmlComments(xmlPathByDtos);
                option.OperationFilter<Filters.SwaggerOperationFilter>();

                //option.DescribeAllEnumsAsStrings(); //显示枚举值名称
                //sg.DescribeStringEnumsInCamelCase(); //驼峰命名法显示枚举值名称
            });
        }

        /// <summary>
        /// 
        /// </summary>
        public void AddMiniProfiler()
        {
            //注入MiniProfiler性能监测
            _Services.AddMiniProfiler(options =>
                options.RouteBasePath = "/profiler"
            ).AddEntityFramework();
        }

        /// <summary>
        /// 新增应用服务
        /// </summary>
        /// <remarks>
        /// 使用 Scrutor 自动扫描并注册所有 Service 实现
        /// - 自动匹配 XxxService 和 IXxxService
        /// - 所有服务使用 Scoped 生命周期
        /// - 新增服务无需手动注册，只需遵循命名约定即可
        /// </remarks>
        public void AddAppService()
        {
            _Services.AddApplicationServices();
        }

        /// <summary>
        /// 新增数据有效性验证
        /// </summary>
        /// <remarks>
        /// FluentValidation.AspNetCore 已废弃，使用新的注册方式：
        /// - FluentValidation.DependencyInjectionExtensions 提供 AddValidatorsFromAssembly 扩展方法
        /// - 自动扫描并注册所有实现 IValidator&lt;T&gt; 的验证器
        /// - 验证器可放在本程序集（如 Validations 目录）或 Scutum.Data.Dtos 等共享程序集中，会被自动发现
        /// - 若需在 MVC 中自动校验请求体，可取消注释 AddFluentValidationAutoValidation
        /// </remarks>
        public void AddFluentValidationService()
        {
            // 自动扫描并注册当前程序集中所有的验证器（含 Validations 目录下的验证器）
            _Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            // 启用自动验证（可选，启用后会对请求模型自动执行已注册的验证器）
            // _Services.AddFluentValidationAutoValidation();
            // _Services.AddFluentValidationClientsideAdapters();
        }

        /// <summary>
        /// 
        /// </summary>
        public void AddInvalidModelStateResponse()
        {
            _Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (context) =>
                {
                    var errors = context.ModelState
                        .Values
                        .SelectMany(x => x.Errors
                        .Select(p => p.ErrorMessage))
                        .ToList();

                    if (errors.Count > 0)
                    {
                        var result = new
                        {
                            success = false,
                            message = string.Join(",", errors.ToArray()),
                            status = 2,
                            result = ""
                        };
                        return new BadRequestObjectResult(result);
                    }
                    else
                    {
                        return new OkResult();
                    }
                };
            });
        }

        /// <summary>
        /// 注入 Quartz 扩展
        /// </summary>
        public void AddQuartzJob()
        {
            _Services.AddQuartz(q => q.UseMicrosoftDependencyInjectionJobFactory());

            _Services.AddTransient<Tasks.BackupDatabaseTask>();
            _Services.AddTransient<Tasks.CleanLogTask>();
            _Services.AddTransient<Tasks.AggEqStatusTask>();
            _Services.AddTransient<Tasks.AggFactTask>();
            _Services.AddTransient<Tasks.AggIndicatorCubeTask>();
            _Services.AddTransient<Tasks.AggWorkCenterAggTask>();
            _Services.AddTransient<Tasks.PatrolInspPushTask>();

            _Services.AddHostedService<TaskHostedService>();
        }
    }
}
