using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 数据采集监控状态
    /// </summary>
    public class DataAcqMonitorDto
    {
        /// <summary>
        /// 数据采集状态
        /// </summary>
        public int DataAcqStatus { get; set; }

        /// <summary>
        /// 上次提交标签数量
        /// </summary>
        public int LastCommitTagCount { get; set; }

        /// <summary>
        /// 上次提交时间
        /// </summary>
        public DateTime LastCommitDateTime { get; set; }

        /// <summary>
        /// IO 原始标签数量
        /// </summary>
        public int OriginalTagCount_IO { get; set; }

        /// <summary>
        /// 系统原始标签数量
        /// </summary>
        public int OriginalTagCount_Sys { get; set; }

        /// <summary>
        /// 用户原始标签数量
        /// </summary>
        public int OriginalTagCount_User { get; set; }

        /// <summary>
        /// 计算原始标签数量
        /// </summary>
        public int OriginalTagCount_Cal { get; set; }

        /// <summary>
        /// 缓冲区标签数量
        /// </summary>
        public int BufferTagCount { get; set; }

        /// <summary>
        /// 待处理标签数量
        /// </summary>
        public int PendingTagCount { get; set; }

        /// <summary>
        /// 南向接口（SBI）客户端监控列表
        /// </summary>
        public List<ClientMonitorDto> Sbis { get; set; } = new List<ClientMonitorDto>();

        /// <summary>
        /// 北向接口（NBI）服务端监控列表
        /// </summary>
        public List<ServerMonitorDto> Nbis { get; set; } = new List<ServerMonitorDto>();
    }

    /// <summary>
    /// 数据采集客户端监控
    /// </summary>
    public class ClientMonitorDto
    {
        /// <summary>
        /// 客户端类型
        /// </summary>
        public string ClientType { get; set; }

        /// <summary>
        /// 客户端主机地址
        /// </summary>
        public string ClientHost { get; set; }

        /// <summary>
        /// 运行状态
        /// </summary>
        public bool RunningStatus { get; set; }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool ConnectStatus { get; set; }

        /// <summary>
        /// 标签数量
        /// </summary>
        public int TagCount { get; set; }
    }

    /// <summary>
    /// 数据采集服务端监控
    /// </summary>
    public class ServerMonitorDto
    {
        /// <summary>
        /// 服务端类型
        /// </summary>
        public string ServerType { get; set; }

        /// <summary>
        /// 服务端端口
        /// </summary>
        public int ServerPort { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        /// 运行状态
        /// </summary>
        public bool RunningStatus { get; set; }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool ConnectStatus { get; set; }

        /// <summary>
        /// 已连接客户端列表
        /// </summary>
        public List<Client> Client { get; set; } = new List<Client>();
    }

    /// <summary>
    /// 数据采集连接客户端
    /// </summary>
    public class Client
    {
        /// <summary>
        /// 客户端 ID
        /// </summary>
        public string ClientId { get; set; }

        /// <summary>
        /// 连接状态
        /// </summary>
        public bool Status { get; set; }
    }
}
