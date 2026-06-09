using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备点检单明细
/// </summary>
public partial class EqInspOrderDetail
{
    public int EqInspOrderDetailId { get; set; }

    public int EqInspOrderId { get; set; }

    public int EqInspSpecItemId { get; set; }

    public int InspItemSn { get; set; }

    public string InspItemName { get; set; }

    public string ItemValue { get; set; }

    public int InspResult { get; set; }

    public string Remark { get; set; }

    public virtual EqInspOrder EqInspOrder { get; set; }

    public virtual EqInspSpecItem EqInspSpecItem { get; set; }
}
