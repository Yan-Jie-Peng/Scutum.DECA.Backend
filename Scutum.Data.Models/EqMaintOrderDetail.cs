using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 设备保养单明细
/// </summary>
public partial class EqMaintOrderDetail
{
    public int EqMaintOrderDetailId { get; set; }

    public int EqMaintOrderId { get; set; }

    public int EqMaintSpecItemId { get; set; }

    public int MaintItemSn { get; set; }

    public string MaintItemName { get; set; }

    public bool DoneFlag { get; set; }

    public string Remark { get; set; }

    public virtual EqMaintOrder EqMaintOrder { get; set; }

    public virtual EqMaintSpecItem EqMaintSpecItem { get; set; }
}
