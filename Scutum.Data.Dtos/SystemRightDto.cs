using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class SystemRightDto
    {
        public int SystemRightId { get; set; }
        public int SystemFunctionId { get; set; }
        public string SystemRightCode { get; set; }
        public string SystemRightName { get; set; }
        public string Description { get; set; }
    }
}
