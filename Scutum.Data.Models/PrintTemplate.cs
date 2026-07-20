using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class PrintTemplate
{
    public int PrintTemplateId { get; set; }

    public string PrintTemplateName { get; set; }

    public string DataSourceName { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<PrintHistory> PrintHistory { get; set; } = new List<PrintHistory>();

    public virtual ICollection<TemplateCustomField> TemplateCustomField { get; set; } = new List<TemplateCustomField>();
}
