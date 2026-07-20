using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// 打印模板
/// </summary>
public partial class PrintTemplateDto
{
    /// <summary>
    /// 打印模板主键 ID
    /// </summary>
    public int PrintTemplateId { get; set; }

    /// <summary>
    /// 打印模板名称
    /// </summary>
    public string PrintTemplateName { get; set; }

    /// <summary>
    /// 数据源名称
    /// </summary>
    public string DataSourceName { get; set; }

    /// <summary>
    /// 服务器路径
    /// </summary>
    public string ServerPath { get; set; }

    /// <summary>
    /// 文件类型
    /// </summary>
    public string FileType { get; set; }

    /// <summary>
    /// 文件名
    /// </summary>
    public string FileName { get; set; }

    /// <summary>
    /// 文件 MD5 校验值
    /// </summary>
    public string FileMD5 { get; set; }

    /// <summary>
    /// 服务器文件名
    /// </summary>
    public string ServerFileName { get; set; }

    /// <summary>
    /// 模板文件内容
    /// </summary>
    public byte[] TemplateFile { get; set; }

    /// <summary>
    /// 上传时间
    /// </summary>
    public DateTime? UploadDateTime { get; set; }

    /// <summary>
    /// 备注
    /// </summary>
    public string Memo { get; set; }

    /// <summary>
    /// 模板自定义字段
    /// </summary>
    public List<TemplateCustomFieldDto> TemplateCustomField { get; set; } = new List<TemplateCustomFieldDto>();
}

