using System;

namespace Scutum.Data.Models;

/// <summary>
/// 主库出站同步跟踪表（DDL 见 Documents/DB Design/AdapterSyncOutbox.sql，未入库表时由 partial 映射）
/// </summary>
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
