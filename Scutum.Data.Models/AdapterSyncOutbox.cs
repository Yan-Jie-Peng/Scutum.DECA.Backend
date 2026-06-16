using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

public partial class AdapterSyncOutbox
{
    public int Id { get; set; }

    public string SourceType { get; set; }

    public int SourceId { get; set; }

    public string AdapterTable { get; set; }

    public int AdapterRowId { get; set; }

    public int SyncStatus { get; set; }

    public int RetryCount { get; set; }

    public string LastError { get; set; }

    public DateTime? NextRetryAt { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
