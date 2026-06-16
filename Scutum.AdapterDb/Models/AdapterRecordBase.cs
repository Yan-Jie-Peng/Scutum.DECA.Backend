namespace Scutum.AdapterDb.Models;

/// <summary>
/// 中间库交换记录基类，所有 Ex/Rx/Tx 表均包含状态三元组。
/// </summary>
public abstract class AdapterRecordBase : IAdapterRecord
{
    /// <inheritdoc/>
    public int Id { get; set; }

    /// <inheritdoc/>
    public DateTime RcdTimestamp { get; set; }

    /// <inheritdoc/>
    public int RcdStatus { get; set; }

    /// <inheritdoc/>
    public string RcdInfo { get; set; } = string.Empty;
}
