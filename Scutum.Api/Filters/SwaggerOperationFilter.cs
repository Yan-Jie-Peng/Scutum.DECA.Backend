using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Collections.Generic;
using System.Linq;

namespace Scutum.Api.Filters
{
    /// <summary>
    ///  Swagger 文档过滤器
    /// </summary>
    public class SwaggerOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation.Parameters == null)
            {
                operation.Parameters = new List<OpenApiParameter>();
            }
            int sw = context.ApiDescription.RelativePath.LastIndexOf("/");
            string name = context.ApiDescription.RelativePath.Substring(sw + 1, context.ApiDescription.RelativePath.Length - sw - 1);
            operation.OperationId = name;

            var hasAllowAnonymous = context.ApiDescription.CustomAttributes()
                .OfType<AllowAnonymousAttribute>()
                .Any();

            if (!hasAllowAnonymous)
            {
                operation.Security = new List<OpenApiSecurityRequirement>
                {
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme{
                                Reference = new OpenApiReference {
                                            Type = ReferenceType.SecurityScheme,
                                            Id = "oauth2"},
                                Description = "请输入带有Bearer的Token",
                                Name = "Authorization",
                                In = ParameterLocation.Header,
                                Type = SecuritySchemeType.ApiKey,
                                BearerFormat = "JWT",
                                Scheme = "Bearer"
                            },
                            new string[] {}
                        }
                    }
                };
            }
        }
    }
}
