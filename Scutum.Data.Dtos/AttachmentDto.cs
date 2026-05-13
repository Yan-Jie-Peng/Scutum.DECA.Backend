using System;

namespace Scutum.Data.Dtos
{
    public partial class AttachmentDto
    {
        public int AttachmentId { get; set; }

        public string SourceType { get; set; }

        public int SourceId { get; set; }

        public string ServerPath { get; set; }

        public string FileType { get; set; }

        public string FileName { get; set; }

        public string FileMD5 { get; set; }

        public string ServerFileName { get; set; }

        public DateTime UploadDateTime { get; set; }

        public string Memo { get; set; }
    }
}
