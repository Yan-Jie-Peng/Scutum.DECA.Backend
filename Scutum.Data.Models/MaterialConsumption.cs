using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 耗料
/// </summary>
public partial class MaterialConsumption
{
    public int Id { get; set; }

    public int InventoryId { get; set; }

    public int MfgOrderId { get; set; }

    public string BatchNo { get; set; }

    public decimal ConsumedQty { get; set; }

    /// <summary>
    /// Manual手动/倒冲Backflush /IoT计数TimedIoT / 扫码扣料ScanRealtime
    /// </summary>
    public int ConsumptionMode { get; set; }

    public int ConsumedBy { get; set; }

    public DateTime ConsumedAt { get; set; }

    public string Memo { get; set; }

    public virtual User ConsumedByNavigation { get; set; }

    public virtual Inventory Inventory { get; set; }

    public virtual MfgOrder MfgOrder { get; set; }
}
