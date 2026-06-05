using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 企业，EnterpriseID为CID
/// </summary>
public partial class Enterprise
{
    public int EnterpriseId { get; set; }

    public string EnterpriseCode { get; set; }

    public string EnterpriseName { get; set; }

    public string EnterpriseShortName { get; set; }

    public string EnterpriseLogo { get; set; }

    public string EnterpriseSlogan { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Site> Site { get; set; } = new List<Site>();
}
