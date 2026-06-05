using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Bom
{
    public int BomId { get; set; }

    public int ProductId { get; set; }

    public string BomCode { get; set; }

    public string BomName { get; set; }

    /// <summary>
    /// 设计Design-审核Review-发布Release-验证Validation-废止Obsolete
    /// </summary>
    public int BomStatus { get; set; }

    public string BomDesignNo { get; set; }

    public string BomVersion { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<BomComponent> BomComponent { get; set; } = new List<BomComponent>();

    public virtual ICollection<BomOutput> BomOutput { get; set; } = new List<BomOutput>();

    public virtual ICollection<BomSub> BomSub { get; set; } = new List<BomSub>();

    public virtual ICollection<BomTransRcd> BomTransRcd { get; set; } = new List<BomTransRcd>();

    public virtual Inventory Product { get; set; }
}
