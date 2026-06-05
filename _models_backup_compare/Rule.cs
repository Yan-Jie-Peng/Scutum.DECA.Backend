using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class Rule
{
    public int RuleId { get; set; }

    public string RuleCode { get; set; }

    public string ConditionExpression { get; set; }

    public string ActionDefinition { get; set; }

    public int Priority { get; set; }

    public DateTime EffectiveTime { get; set; }

    public DateTime ExpireTime { get; set; }

    public string Memo { get; set; }
}
