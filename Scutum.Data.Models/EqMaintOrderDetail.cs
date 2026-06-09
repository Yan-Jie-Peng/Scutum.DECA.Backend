using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EqMaintOrderDetail
{
    public int EqMaintOrderDetailId { get; set; }

    public int EqMaintOrderId { get; set; }

    public int EqMaintItemId { get; set; }

    /// <summary>
    /// 是否完成
    /// </summary>
    public bool IsDone { get; set; }

    public string Remark { get; set; }

    public virtual EqMaintItem EqMaintItem { get; set; }

    public virtual EqMaintOrder EqMaintOrder { get; set; }
}
