using System;
using System.Collections.Generic;

namespace Scutum.Data.Models;

/// <summary>
/// 用户关注
/// </summary>
public partial class QuestionAttention
{
    public int QuestionAttentionId { get; set; }

    public int QuestionId { get; set; }

    public int UserId { get; set; }

    public virtual Question Question { get; set; }

    public virtual User User { get; set; }
}
