using Scutum.Core;

namespace Scutum.Api
{
    /// <summary>
    /// 强类型 API 响应（Swagger / 前端代码生成可识别 Data 结构）
    /// </summary>
    public class ExecResult<T>
    {
        /// <summary>
        /// 调用状态
        /// </summary>
        public ExecStatus Status { get; set; }

        /// <summary>
        /// 解释调用结果，预留字段
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public T Data { get; set; }

        public string ExCode { get; set; }

        public string ExMsg { get; set; }

        public object ExInnerMsg { get; set; }

        public static ExecResult<T> Success(T data) => new()
        {
            Status = ExecStatus.Success,
            Code = string.Empty,
            Data = data,
            ExCode = string.Empty,
            ExMsg = string.Empty,
            ExInnerMsg = string.Empty
        };
    }

    /// <summary>
    /// 无数据或 object 类型 Data 的 API 响应（写操作、异常过滤器等）
    /// </summary>
    public class ExecResult
    {
        /// <summary>
        /// 调用状态
        /// </summary>
        public ExecStatus Status { get; set; }

        /// <summary>
        /// 解释调用结果，预留字段
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 返回的数据
        /// </summary>
        public object Data { get; set; }

        public string ExCode { get; set; }

        public string ExMsg { get; set; }

        public object ExInnerMsg { get; set; }

        /// <summary>
        /// 返回强类型成功结果
        /// </summary>
        public static ExecResult<T> Success<T>(T data) => ExecResult<T>.Success(data);

        /// <summary>
        /// 返回成功结果（无数据）
        /// </summary>
        public static ExecResult Success() => new()
        {
            Status = ExecStatus.Success,
            Code = string.Empty,
            Data = string.Empty,
            ExCode = string.Empty,
            ExMsg = string.Empty,
            ExInnerMsg = string.Empty
        };

        /// <summary>
        /// 返回成功结果（object Data，仅用于尚未迁移的接口）
        /// </summary>
        public static ExecResult Success(object data) => new()
        {
            Status = ExecStatus.Success,
            Code = string.Empty,
            Data = data,
            ExCode = string.Empty,
            ExMsg = string.Empty,
            ExInnerMsg = string.Empty
        };
    }

    /// <summary>
    /// 异常状态
    /// </summary>
    public enum ExecStatus
    {
        /// <summary>
        /// 成功
        /// </summary>
        Success = 200,

        /// <summary>
        /// 失败
        /// </summary>
        Fail = 400,

        /// <summary>
        /// 异常
        /// </summary>
        Error = 500
    }
}
