namespace Scutum.AdapterDb.Models;

/// <summary>
/// 中间库交换记录通用字段。
/// </summary>
public interface IAdapterRecord
{
    /// <summary>中间库行主键</summary>
    int Id { get; set; }

    /// <summary>状态变更时间（UTC）</summary>
    DateTime RcdTimestamp { get; set; }

    /// <summary>处理状态，见 <see cref="AdapterRcdStatus"/></summary>
    int RcdStatus { get; set; }

    /// <summary>处理说明；Reject 时为错误信息</summary>
    string RcdInfo { get; set; }
}
