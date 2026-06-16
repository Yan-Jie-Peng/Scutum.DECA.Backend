namespace Scutum.AdapterDb;

/// <summary>
/// 主库 <c>AdapterSyncOutbox</c> 出站同步跟踪状态。
/// </summary>
public enum AdapterSyncStatus
{
    /// <summary>已写入中间库，等待第三方处理</summary>
    Pending = 0,

    /// <summary>第三方已 Accept</summary>
    Synced = 1,

    /// <summary>第三方 Reject 或超时，等待补偿</summary>
    Failed = 2,

    /// <summary>重发中</summary>
    Retrying = 3
}
