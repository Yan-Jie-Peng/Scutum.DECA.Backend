namespace Scutum.AdapterDb.Handlers;

/// <summary>入站行预处理结果：决定本轮是继续同步、延后，还是直接拒绝。</summary>
public readonly struct PreProcessResult
{
    public PreProcessAction Action { get; }
    public string? Reason { get; }

    private PreProcessResult(PreProcessAction action, string? reason)
    {
        Action = action;
        Reason = reason;
    }

    public static PreProcessResult Proceed { get; } = new(PreProcessAction.Proceed, null);

    public static PreProcessResult Defer { get; } = new(PreProcessAction.Defer, null);

    public static PreProcessResult Reject(string reason) => new(PreProcessAction.Reject, reason);
}

public enum PreProcessAction
{
    Proceed,
    Defer,
    Reject,
}
