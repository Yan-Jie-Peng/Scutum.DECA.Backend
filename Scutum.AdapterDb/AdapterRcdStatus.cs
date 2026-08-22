namespace Scutum.AdapterDb;

/// <summary>
/// 中间库数据交互状态（与主库 RcdStatus Active/Inactive 不同）。
/// 第三方与 MES 通过 RcdStatus / RcdInfo 确认处理结果。
/// </summary>
public enum AdapterRcdStatus
{
    /// <summary>待处理</summary>
    None = 0,

    /// <summary>处理成功</summary>
    Accept = 1,

    /// <summary>处理失败，由写入方重发</summary>
    Reject = 2,

    /// <summary>再来一次</summary>
    Again = -1,
}
