using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class EmployeeUser
{
    public int EmployeeUserId { get; set; }

    public int EmplId { get; set; }

    public int UserId { get; set; }

    public virtual Employee Empl { get; set; }

    public virtual User User { get; set; }
}
