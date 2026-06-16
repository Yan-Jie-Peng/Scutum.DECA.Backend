using System;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 附件档案
    /// </summary>
    public partial class AttachmentDto
    {
        /// <summary>
        /// 附件主键
        /// </summary>
        public int AttachmentId { get; set; }

        /// <summary>
        /// 来源类型
        /// </summary>
        public string SourceType { get; set; }

        /// <summary>
        /// 来源 ID
        /// </summary>
        public int SourceId { get; set; }

        /// <summary>
        /// 服务器存储路径
        /// </summary>
        public string ServerPath { get; set; }

        /// <summary>
        /// 文件类型
        /// </summary>
        public string FileType { get; set; }

        /// <summary>
        /// 文件名称
        /// </summary>
        public string FileName { get; set; }

        /// <summary>
        /// 文件 MD5 校验值
        /// </summary>
        public string FileMD5 { get; set; }

        /// <summary>
        /// 服务器文件名（文件路径固定写死，文件名不允许重复）
        /// </summary>
        public string ServerFileName { get; set; }

        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime UploadDateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Memo { get; set; }
    }
}
