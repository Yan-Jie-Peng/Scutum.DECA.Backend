using Scutum.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class LogDto
    {
        public DateTime Time { get; set; }

        public string Level { get; set; }

        public string Message { get; set; }

        public string Information { get; set; }

        public string Operator { get; set; }

        public string Method { get; set; }
    }
}
