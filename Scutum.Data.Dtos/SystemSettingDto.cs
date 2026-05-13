using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class SystemSettingDto
    {
        public int KeyId { get; set; }
        public string KeyType { get; set; }
        public string KeyName { get; set; }
        public string KeyValue { get; set; }
        public string Description { get; set; }
    }
}
