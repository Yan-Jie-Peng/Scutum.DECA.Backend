using Scutum.Core;

namespace Scutum.AdapterDb.Mappings;

/// <summary>
/// 制造订单状态：第三方码表 ↔ MES <see cref="MfgOrderStatus"/> 双向映射。
/// </summary>
public static class MfgOrderStatusMapper
{
    private static readonly Dictionary<string, int> DefaultMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Created"] = (int)MfgOrderStatus.Created,
        ["创建"] = (int)MfgOrderStatus.Created,
        ["100"] = (int)MfgOrderStatus.Created,
        ["Scheduled"] = (int)MfgOrderStatus.Scheduled,
        ["下达"] = (int)MfgOrderStatus.Scheduled,
        ["200"] = (int)MfgOrderStatus.Scheduled,
        ["InProcess"] = (int)MfgOrderStatus.InProcess,
        ["进行"] = (int)MfgOrderStatus.InProcess,
        ["210"] = (int)MfgOrderStatus.InProcess,
        ["Completed"] = (int)MfgOrderStatus.Completed,
        ["完工"] = (int)MfgOrderStatus.Completed,
        ["300"] = (int)MfgOrderStatus.Completed,
        ["Closed"] = (int)MfgOrderStatus.Closed,
        ["关闭"] = (int)MfgOrderStatus.Closed,
        ["400"] = (int)MfgOrderStatus.Closed,
    };

    /// <summary>第三方状态 → MES 整型状态</summary>
    public static int ToMesStatus(string externalStatus)
    {
        if (string.IsNullOrWhiteSpace(externalStatus))
            return (int)MfgOrderStatus.Created;

        if (DefaultMap.TryGetValue(externalStatus.Trim(), out var status))
            return status;

        if (int.TryParse(externalStatus, out var numeric) && Enum.IsDefined(typeof(MfgOrderStatus), numeric))
            return numeric;

        throw new InvalidOperationException($"无法映射制造订单状态: {externalStatus}");
    }

    /// <summary>MES 状态 → 第三方字符串（枚举名）</summary>
    public static string ToExternalStatus(int mesStatus)
    {
        if (Enum.IsDefined(typeof(MfgOrderStatus), mesStatus))
            return ((MfgOrderStatus)mesStatus).ToString();
        return mesStatus.ToString();
    }
}
