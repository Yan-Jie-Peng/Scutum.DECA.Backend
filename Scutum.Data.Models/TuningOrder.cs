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

    /// <summary>
    /// 创建Create，审核Review
    /// </summary>
    public int TuningOrderStatus { get; set; }

    public int CreatedBy { get; set; }

    /// <summary>
    /// 操作时间
    /// </summary>
    public DateTime CreatedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    public virtual User CreatedByNavigation { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual User ReviewedByNavigation { get; set; }

    public virtual Tooling Tooling { get; set; }

    public virtual ICollection<TuningParamItem> TuningParamItem { get; set; } = new List<TuningParamItem>();

    public virtual WorkCenter WorkCenter { get; set; }
}
