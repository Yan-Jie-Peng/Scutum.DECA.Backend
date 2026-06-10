using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Bom
{
    public int BomId { get; set; }

    public int ProductId { get; set; }

    public string BomName { get; set; }

    /// <summary>
    /// 设计Design-审核Review-发布Release-废止Obsolete
    /// </summary>
    public int BomStatus { get; set; }

    public string BomDesignNo { get; set; }

    public string BomVersion { get; set; }

    public DateTime DesignedAt { get; set; }

    public int DesignedBy { get; set; }

    public DateTime? ReviewedAt { get; set; }

    public int? ReviewedBy { get; set; }

    public DateTime? ReleasedAt { get; set; }

    public int? ReleasedBy { get; set; }

    public DateTime? ObsoletedAt { get; set; }

    public int? ObsoletedBy { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<BomComponent> BomComponent { get; set; } = new List<BomComponent>();

    public virtual ICollection<BomOutput> BomOutput { get; set; } = new List<BomOutput>();

    public virtual User DesignedByNavigation { get; set; }

    public virtual User ObsoletedByNavigation { get; set; }

    public virtual Inventory Product { get; set; }

    public virtual User ReleasedByNavigation { get; set; }

    public virtual User ReviewedByNavigation { get; set; }
}
