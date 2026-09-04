namespace Scutum.Data.Dtos;

/// <summary>
/// 服务端渲染标签 PDF 请求（本期：ProdCpltOrder）
/// </summary>
public class RenderLabelRequest
{
    public int PrintTemplateId { get; set; }

    /// <summary>
    /// 单据类型（OrderType 枚举值），本期应为 1011（ProdCpltOrder）
    /// </summary>
    public int OrderType { get; set; }

    /// <summary>
    /// 单据 ID（本期为 ProdCpltOrderId）
    /// </summary>
    public int OrderId { get; set; }

    /// <summary>
    /// 标签张数；本期固定为 1
    /// </summary>
    public int LabelCount { get; set; } = 1;

    /// <summary>
    /// 当前用户显示名（可选；缺省取登录用户名）
    /// </summary>
    public string CurrentUserName { get; set; }
}
