using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// DbBackupPolicy,SmtpServer,etc
/// </summary>
public partial class SystemSetting
{
    public int KeyId { get; set; }

    public string KeyType { get; set; }

    public string KeyName { get; set; }

    public string KeyValue { get; set; }

    public string FormatString { get; set; }

    public string Description { get; set; }
}
