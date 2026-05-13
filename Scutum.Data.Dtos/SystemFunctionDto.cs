using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public partial class SystemFunctionDto
    {
        public int SystemFunctionId { get; set; }

        public int SystemModuleId { get; set; }

        public string SystemModuleCode { get; set; }

        public string SystemModuleName { get; set; }

        public string SystemFunctionCode { get; set; }

        public string SystemFunctionName { get; set; }

        public string Description { get; set; }

        public IList<string> Rights { get; set; } = new List<string>();

        public virtual ICollection<SystemRightDto> SystemRight { get; set; } = new HashSet<SystemRightDto>();
    }
}
