namespace Scutum.AdapterDb;

/// <summary>
/// 中间库数据交互状态（与主库 RcdStatus Active/Inactive 不同）
/// </summary>
public enum AdapterRcdStatus
{
    None = 0,
    Accept = 1,
    Reject = 2
}
