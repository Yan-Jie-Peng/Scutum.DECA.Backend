using Newtonsoft.Json;
using Scutum.Core;

namespace Scutum.Api
{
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
        /// 返回成功结果（带数据）
        /// </summary>
        public static ExecResult Success(object data)
        {
            return new ExecResult
            {
                Status = ExecStatus.Success,
                Code = string.Empty,
                //Data = JsonConvert.SerializeObject(data),
                Data = data,
                ExCode = string.Empty,
                ExMsg = string.Empty,
                ExInnerMsg = string.Empty
            };
        }

        /// <summary>
        /// 返回成功结果（无数据）
        /// </summary>
        public static ExecResult Success()
        {
            return new ExecResult
            {
                Status = ExecStatus.Success,
                Code = string.Empty,
                Data = string.Empty,
                ExCode = string.Empty,
                ExMsg = string.Empty,
                ExInnerMsg = string.Empty
            };
        }

        /// <summary>
        /// 返回分页查询结果
        /// </summary>
        public static ExecResult Success<T>(QueryResult<T> qryResult)
        {
            return new ExecResult
            {
                Status = ExecStatus.Success,
                Code = string.Empty,
                Data = JsonConvert.SerializeObject(qryResult),
                ExCode = string.Empty,
                ExMsg = string.Empty,
                ExInnerMsg = string.Empty
            };
        }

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
