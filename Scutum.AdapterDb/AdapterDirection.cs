namespace Scutum.AdapterDb;

/// <summary>
/// 中间库数据流向（相对于 MES 主库）。
/// </summary>
public enum AdapterDirection
{
    /// <summary>第三方 → MES（Rx / Ex 表）</summary>
    Inbound = 1,

    /// <summary>MES → 第三方（Tx 表）</summary>
    Outbound = 2
}
