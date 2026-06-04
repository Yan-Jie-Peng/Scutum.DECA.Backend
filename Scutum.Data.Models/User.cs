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

    public virtual ICollection<EmployeeUser> EmployeeUser { get; set; } = new List<EmployeeUser>();

    public virtual ICollection<MaterialCallTask> MaterialCallTaskDeliveredByNavigation { get; set; } = new List<MaterialCallTask>();

    public virtual ICollection<MaterialCallTask> MaterialCallTaskRequestedByNavigation { get; set; } = new List<MaterialCallTask>();

    public virtual ICollection<MaterialConsumption> MaterialConsumption { get; set; } = new List<MaterialConsumption>();

    public virtual ICollection<MaterialRecive> MaterialRecive { get; set; } = new List<MaterialRecive>();

    public virtual ICollection<MaterialRequirement> MaterialRequirement { get; set; } = new List<MaterialRequirement>();

    public virtual ICollection<MaterialReturn> MaterialReturn { get; set; } = new List<MaterialReturn>();

    public virtual ICollection<ToolingSetupRecord> ToolingSetupRecord { get; set; } = new List<ToolingSetupRecord>();

    public virtual ICollection<ToolingStockRecord> ToolingStockRecord { get; set; } = new List<ToolingStockRecord>();

    public virtual ICollection<UiSetting> UiSetting { get; set; } = new List<UiSetting>();

    public virtual ICollection<UserRole> UserRole { get; set; } = new List<UserRole>();
}
