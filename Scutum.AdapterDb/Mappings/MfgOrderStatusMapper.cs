using Scutum.Core;
using Scutum.Data.Models;

namespace Scutum.AdapterDb.Mappings;

/// <summary>
/// 制造订单状态：第三方码表 ↔ ERP <see cref="ErpOrderStatus"/> / MES <see cref="MfgOrderStatus"/>。
/// </summary>
public static class MfgOrderStatusMapper
{
    private static readonly Dictionary<string, int> ErpMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Created"] = (int)ErpOrderStatus.Created,
        ["创建"] = (int)ErpOrderStatus.Created,
        ["1"] = (int)ErpOrderStatus.Created,
        ["Released"] = (int)ErpOrderStatus.Released,
        ["发行"] = (int)ErpOrderStatus.Released,
        ["2"] = (int)ErpOrderStatus.Released,
        // ERP 无 410；下达/Scheduled/410 记为发行
        ["Scheduled"] = (int)ErpOrderStatus.Released,
        ["下达"] = (int)ErpOrderStatus.Released,
        ["410"] = (int)ErpOrderStatus.Released,
        ["Prepared"] = (int)ErpOrderStatus.Prepared,
        ["备料"] = (int)ErpOrderStatus.Prepared,
        ["3"] = (int)ErpOrderStatus.Prepared,
        ["Issued"] = (int)ErpOrderStatus.Issued,
        ["发料"] = (int)ErpOrderStatus.Issued,
        ["4"] = (int)ErpOrderStatus.Issued,
        ["InProcess"] = (int)ErpOrderStatus.InProcess,
        ["进行"] = (int)ErpOrderStatus.InProcess,
        ["5"] = (int)ErpOrderStatus.InProcess,
        ["Completed"] = (int)ErpOrderStatus.Completed,
        ["完工"] = (int)ErpOrderStatus.Completed,
        ["6"] = (int)ErpOrderStatus.Completed,
        ["Stocked"] = (int)ErpOrderStatus.Stocked,
        ["入库"] = (int)ErpOrderStatus.Stocked,
        ["7"] = (int)ErpOrderStatus.Stocked,
        ["Closed"] = (int)ErpOrderStatus.Closed,
        ["关闭"] = (int)ErpOrderStatus.Closed,
        ["8"] = (int)ErpOrderStatus.Closed,
    };

    /// <summary>第三方状态 → ERP 整型状态（1–8）</summary>
    public static int ToErpStatus(string externalStatus)
    {
        if (string.IsNullOrWhiteSpace(externalStatus))
            return (int)ErpOrderStatus.Created;

        if (ErpMap.TryGetValue(externalStatus.Trim(), out var status))
            return status;

        if (int.TryParse(externalStatus, out var numeric) && Enum.IsDefined(typeof(ErpOrderStatus), numeric))
            return numeric;

        throw new InvalidOperationException($"无法映射制造订单 ERP 状态: {externalStatus}");
    }

    /// <summary>
    /// 入站按 ErpStatus 条件同步 MES 内部状态：
    /// 1–4 → Created；5–7 不修改；8 → Closed。
    /// </summary>
    public static void ApplyInboundMesStatus(MfgOrder order, int erpStatus)
    {
        switch (erpStatus)
        {
            case (int)ErpOrderStatus.Created:
            case (int)ErpOrderStatus.Released:
            case (int)ErpOrderStatus.Prepared:
            case (int)ErpOrderStatus.Issued:
                order.MfgOrderStatus = (int)MfgOrderStatus.Created;
                break;
            case (int)ErpOrderStatus.Closed:
                order.MfgOrderStatus = (int)MfgOrderStatus.Closed;
                break;
            // 5/6/7：不修改 MfgOrderStatus（新建默认 0，调用方应先保证初值或在此后依赖 Created）
            case (int)ErpOrderStatus.InProcess:
            case (int)ErpOrderStatus.Completed:
            case (int)ErpOrderStatus.Stocked:
                if (order.MfgOrderStatus == 0)
                    order.MfgOrderStatus = (int)MfgOrderStatus.Created;
                break;
        }
    }

    /// <summary>MES 状态 → 第三方字符串（枚举名）</summary>
    public static string ToExternalStatus(int mesStatus)
    {
        if (Enum.IsDefined(typeof(MfgOrderStatus), mesStatus))
            return ((MfgOrderStatus)mesStatus).ToString();
        return mesStatus.ToString();
    }
}
