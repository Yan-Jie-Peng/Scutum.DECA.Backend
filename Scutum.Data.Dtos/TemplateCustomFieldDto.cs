namespace Scutum.Data.Dtos;

/// <summary>
/// 模板自定义字段
/// </summary>
public partial class TemplateCustomFieldDto
{
    public int Id { get; set; }

    /// <summary>
    /// 打印模板
    /// </summary>
    public int PrintTemplateId { get; set; }

    /// <summary>
    /// 字段名
    /// </summary>
    public string FieldName { get; set; }

    /// <summary>
    /// 默认值
    /// </summary>
    public string DefaultValue { get; set; }
}
