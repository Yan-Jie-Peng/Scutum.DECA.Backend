using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 问题管理（知识库）
/// </summary>
public partial class Question
{
    public int QuestionId { get; set; }

    public string TitleName { get; set; }

    /// <summary>
    /// 前景色
    /// </summary>
    public string QuestionDescription { get; set; }

    public bool IsPublic { get; set; }

    public bool IsEnable { get; set; }

    public int CreateBy { get; set; }

    public DateTime CreateAt { get; set; }

    public string Memo { get; set; }

    public virtual ICollection<Answer> Answer { get; set; } = new List<Answer>();

    public virtual User CreateByNavigation { get; set; }

    public virtual ICollection<QuestionAttention> QuestionAttention { get; set; } = new List<QuestionAttention>();
}
