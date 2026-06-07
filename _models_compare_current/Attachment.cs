using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 附件档案
/// </summary>
public partial class Attachment
{
    public int AttachmentId { get; set; }

    public string SourceType { get; set; }

    public int SourceId { get; set; }

    public string ServerPath { get; set; }

    public string FileType { get; set; }

    public string FileName { get; set; }

    public string FileMD5 { get; set; }

    /// <summary>
    /// 文件路径固定写死，文件名不允许重复
    /// </summary>
    public string ServerFileName { get; set; }

    public DateTime UploadDateTime { get; set; }

    public string Memo { get; set; }
}
