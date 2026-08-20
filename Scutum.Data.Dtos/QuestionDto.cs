using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 问题管理（知识库）
/// </summary>
public partial class QuestionDto
{
    public int QuestionId { get; set; }

    public string TitleName { get; set; }

    public string QuestionDescription { get; set; }

    public bool IsPublic { get; set; }

    public bool IsEnable { get; set; }

    public int CreateBy { get; set; }

    public string CreateUserCode { get; set; }

    public string CreateUserName { get; set; }

    public DateTime CreateAt { get; set; }

    public string Memo { get; set; }

    public ICollection<AttachmentDto> Attachment { get; set; } = new List<AttachmentDto>();

    public ICollection<QuestionAttentionDto> QuestionAttention { get; set; } = new List<QuestionAttentionDto>();

    public ICollection<AnswerDto> Answer { get; set; } = new List<AnswerDto>();
}
