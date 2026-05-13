using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class AppCardDto
    {
        public int AppCardId { get; set; }
        public string SystemModule { get; set; }
        public string AppCardName { get; set; }
        public int AppCardSN { get; set; }
        public string AppCardImage { get; set; }
        public string AppCardAddress { get; set; }
        public bool IsVisible { get; set; }
        public string Memo { get; set; }
    }
}
