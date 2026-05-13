using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class NetworkInfoDto
    {
        public string IPAddress { get; set; }

        public string SubNetMask { get; set; }

        public string Gateway { get; set; }

        public string IPv4 { get; set; }

        public string IPv6 { get; set; }

        public string SSId { get; set; }
    }
}
