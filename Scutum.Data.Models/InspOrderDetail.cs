using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class InspOrderDetail
{
    public int InspOrderDetailId { get; set; }

    public int InspOrderId { get; set; }

    /// <summary>
    /// 检测序号
    /// </summary>
    public int InspSn { get; set; }

    /// <summary>
    /// 序列���
    /// </summary>
    public string InventorySn { get; set; }

    public int SipInspItemId { get; set; }

    public string InspItemValue { get; set; }

    /// <summary>
    /// 0，未检，1，合格，-1不合格，默认0
    /// </summary>
    public int InspResult { get; set; }

    public virtual InspOrder InspOrder { get; set; }

    public virtual SipInspItem SipInspItem { get; set; }
}
