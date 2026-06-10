namespace Scutum.AdapterDb;

/// <summary>
/// 主库 AdapterSyncOutbox 同步状态
/// </summary>
public enum AdapterSyncStatus
{
    Pending = 0,
    Synced = 1,
    Failed = 2,
    Retrying = 3
}
