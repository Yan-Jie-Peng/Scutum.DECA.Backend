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
        ["1"] = (int)MfgOrderStatus.Created,
        ["Released"] = (int)MfgOrderStatus.Released,
        ["下达"] = (int)MfgOrderStatus.Released,
        ["2"] = (int)MfgOrderStatus.Released,
        ["Prepared"] = (int)MfgOrderStatus.Prepared,
        ["备料"] = (int)MfgOrderStatus.Prepared,
        ["3"] = (int)MfgOrderStatus.Prepared,
        ["Issued"] = (int)MfgOrderStatus.Issued,
        ["发料"] = (int)MfgOrderStatus.Issued,
        ["4"] = (int)MfgOrderStatus.Issued,
        ["Scheduled"] = (int)MfgOrderStatus.Scheduled,
        ["生产下达"] = (int)MfgOrderStatus.Scheduled,
        ["410"] = (int)MfgOrderStatus.Scheduled,
        ["InProcess"] = (int)MfgOrderStatus.InProcess,
        ["进行"] = (int)MfgOrderStatus.InProcess,
        ["5"] = (int)MfgOrderStatus.InProcess,
        ["Completed"] = (int)MfgOrderStatus.Completed,
        ["完工"] = (int)MfgOrderStatus.Completed,
        ["6"] = (int)MfgOrderStatus.Completed,
        ["Stocked"] = (int)MfgOrderStatus.Stocked,
        ["入库"] = (int)MfgOrderStatus.Stocked,
        ["7"] = (int)MfgOrderStatus.Stocked,
        ["Closed"] = (int)MfgOrderStatus.Closed,
        ["关闭"] = (int)MfgOrderStatus.Closed,
        ["8"] = (int)MfgOrderStatus.Closed,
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
