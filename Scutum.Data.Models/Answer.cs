using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 问题回答
/// </summary>
public partial class Answer
{
    public int AnswerId { get; set; }

    public int QuestionId { get; set; }

    public string AnswerContent { get; set; }

    public int CreateBy { get; set; }

    public DateTime CreateAt { get; set; }

    public bool IsDelete { get; set; }

    /// <summary>
    /// 是否标准答案
    /// </summary>
    public bool IsStandardAnswer { get; set; }

    public string Memo { get; set; }

    public virtual User CreateByNavigation { get; set; }

    public virtual Question Question { get; set; }
}
