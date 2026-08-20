namespace Scutum.Data.Dtos;

/// <summary>
/// 用户关注
/// </summary>
public partial class QuestionAttentionDto
{
    public int QuestionAttentionId { get; set; }

    public int QuestionId { get; set; }

    public int UserId { get; set; }

    public string UserCode { get; set; }

    public string UserName { get; set; }
}
