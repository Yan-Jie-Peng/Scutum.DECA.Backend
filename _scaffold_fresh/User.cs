using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 用户管理
/// </summary>
public partial class User
{
    public int UserId { get; set; }

    public string UserCode { get; set; }

    public string UserName { get; set; }

    public string Password { get; set; }

    public string Telephone { get; set; }

    public string MobilePhone { get; set; }

    public string EMail { get; set; }

    public bool IsEnable { get; set; }

    public bool IsDelete { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<AlarmMsgToUser> AlarmMsgToUser { get; set; } = new List<AlarmMsgToUser>();

    public virtual ICollection<CrossRptPolicy> CrossRptPolicy { get; set; } = new List<CrossRptPolicy>();

    public virtual ICollection<Employee> Employee { get; set; } = new List<Employee>();

    public virtual ICollection<LineEndRecord> LineEndRecord { get; set; } = new List<LineEndRecord>();

    public virtual ICollection<LineStartRecord> LineStartRecord { get; set; } = new List<LineStartRecord>();

    public virtual ICollection<MaterialConsumption> MaterialConsumption { get; set; } = new List<MaterialConsumption>();

    public virtual ICollection<MaterialRecive> MaterialRecive { get; set; } = new List<MaterialRecive>();

    public virtual ICollection<MaterialRequirement> MaterialRequirement { get; set; } = new List<MaterialRequirement>();

    public virtual ICollection<MaterialReturn> MaterialReturn { get; set; } = new List<MaterialReturn>();

    public virtual ICollection<ToolingSetupRecord> ToolingSetupRecord { get; set; } = new List<ToolingSetupRecord>();

    public virtual ICollection<ToolingStockRecord> ToolingStockRecord { get; set; } = new List<ToolingStockRecord>();

    public virtual ICollection<UiSetting> UiSetting { get; set; } = new List<UiSetting>();

    public virtual ICollection<UserRole> UserRole { get; set; } = new List<UserRole>();
}
