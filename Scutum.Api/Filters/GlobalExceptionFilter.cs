using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Parlot.Fluent;
using Scutum.Exceptions;

namespace Scutum.Api.Filters
{
    /// <summary>
    /// 全局异常过滤器
    /// 统一处理所有控制器方法抛出的异常，返回标准化的 ExecResult 格式
    /// </summary>
    public class GlobalExceptionFilter : IAsyncExceptionFilter
    {
        private readonly ILogger<GlobalExceptionFilter> _logger;

        public GlobalExceptionFilter(ILogger<GlobalExceptionFilter> logger)
        {
            _logger = logger;
        }

        public async Task OnExceptionAsync(ExceptionContext context)
        {
            Exception ex = context.Exception;

            // 记录异常日志
            _logger.LogError(ex, "请求处理异常: {Path}", context.HttpContext.Request.Path);

            // 根据不同的异常类型返回不同的状态码
            // 业务状态码 (Business Code)
            // 即使 HTTP 状态是 200，业务也可能失败。这是后端在 code 字段自定义的。
            // 约定俗成的规范：
            // 200 / 0 / SUCCESS: 业务处理完全成功。
            // 401 / 1001: 业务层面的未登录（如 Token 失效）。
            // 403 / 1003: 业务层面的无权限。
            // 500 / 9999: 业务层面的未知异常。
            // 其他自定义码: 如 2001(库存不足), 3005(密码错误) 等。
            var execResult = ex switch
            {
                // 业务异常 - 返回 Fail 状态
                BusinessException bizEx => new ExecResult
                {
                    Status = ExecStatus.Fail,
                    Code = bizEx.ErrorCode ?? string.Empty,
                    Data = string.Empty,
                    ExCode = bizEx.ErrorCode ?? "BusinessError",
                    ExMsg = bizEx.Message,
                    ExInnerMsg = bizEx.InnerException?.Message ?? ""
                },
                // 参数验证异常
                ArgumentException argEx => new ExecResult
                {
                    Status = ExecStatus.Fail,
                    Code = "ArgumentError",
                    Data = string.Empty,
                    ExCode = "ArgumentException",
                    ExMsg = argEx.Message,
                    ExInnerMsg = argEx.ParamName ?? ""
                },
                // 未授权
                UnauthorizedAccessException => new ExecResult
                {
                    Status = ExecStatus.Fail,
                    Code = "Unauthorized",
                    Data = string.Empty,
                    ExCode = "UnauthorizedAccess",
                    ExMsg = "未授权的访问",
                    ExInnerMsg = ""
                },
                // 其他异常 - 返回 Error 状态
                _ => new ExecResult
                {
                    Status = ExecStatus.Error,
                    Code = string.Empty,
                    Data = string.Empty,
                    ExCode = ex.GetType().Name,
                    ExMsg = ex.Message,
                    ExInnerMsg = ex.InnerException?.Message ?? ""
                }
            };

            // 设置 HTTP 状态码
            // 2xx (成功):
            // 200 OK: 请求成功，服务器正常返回数据。
            // 201 Created: 资源创建成功（常用于 POST）。
            // 204 No Content: 请求成功但无返回内容（常用于 DELETE）。
            // 3xx(重定向):
            // 301 / 302: 资源移动，通常需要前端自动跳转或重新请求。
            // 4xx(客户端错误):
            // 400 Bad Request: 参数错误（如必填项缺失、格式不对）。
            // 401 Unauthorized: 未登录或 Token 过期（前端通常需跳转登录页）。
            // 403 Forbidden: 无权限（已登录但角色不够，前端通常提示“无权访问”）。
            // 404 Not Found: 接口地址错误或资源不存在。
            // 429 Too Many Requests: 请求过于频繁（被限流）。
            // 5xx(服务端错误):
            // 500 Internal Server Error: 服务器代码报错（空指针、数据库异常等）。
            // 502 Bad Gateway: 网关错误（后端服务挂了或重启中）。
            // 503 Service Unavailable: 服务过载或维护中。
            // 504 Gateway Timeout: 后端处理超时。
            context.HttpContext.Response.StatusCode = execResult.Status switch
            {
                ExecStatus.Fail => 200,
                ExecStatus.Error => 500,
                _ => 200
            };

            context.Result = new JsonResult(execResult);
            context.ExceptionHandled = true;

            await Task.CompletedTask;
        }
    }
}
