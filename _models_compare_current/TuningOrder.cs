using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class TuningOrder
{
    public int TuningOrderId { get; set; }

    public int WorkCenterId { get; set; }

    public int? ToolingId { get; set; }

    public int? ProductId { get; set; }

    public string TuningOrderNo { get; set; }

    public DateTime TuningOrderDate { get; set; }

    public bool IsApproved { get; set; }

    public int OperateUserId { get; set; }

    /// <summary>
    /// 操作时间
    /// </summary>
    public DateTime OperateDateTime { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual Tooling Tooling { get; set; }

    public virtual ICollection<TuningParamItem> TuningParamItem { get; set; } = new List<TuningParamItem>();

    public virtual WorkCenter WorkCenter { get; set; }
}
