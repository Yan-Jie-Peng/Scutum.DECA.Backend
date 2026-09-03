namespace Scutum.Erp;

/// <summary>
/// 鼎捷网关统一调用结果。
/// </summary>
/// <typeparam name="T">成功时返回值的类型（本封装为 string 单号）。</typeparam>
public sealed class DigiwinCallResult<T>
{
    /// <summary>
    /// 是否成功：<c>Status.code == "0"</c> 且取到返回单号。
    /// </summary>
    public bool Success { get; init; }

    /// <summary>Status.code。</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Status.sqlcode。</summary>
    public string SqlCode { get; init; } = string.Empty;

    /// <summary>Status.description（业务拒绝原因）。</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>
    /// 成功时返回单号（FQC：qcf01；完工入库：sfu01）。
    /// </summary>
    public T ReturnValue { get; init; } = default!;

    /// <summary>原始响应报文（解析前原文，供排错/日志）。</summary>
    public string RawResponseXml { get; init; } = string.Empty;
}
