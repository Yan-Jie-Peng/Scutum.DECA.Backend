using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    /// <summary>
    /// 网络Info
    /// </summary>
    public class NetworkInfoDto
    {
        /// <summary>
        /// IP 地址
        /// </summary>
        public string IPAddress { get; set; }

        /// <summary>
        /// SubNetMask
        /// </summary>
        public string SubNetMask { get; set; }

        /// <summary>
        /// Gateway
        /// </summary>
        public string Gateway { get; set; }

        /// <summary>
        /// IPv4
        /// </summary>
        public string IPv4 { get; set; }

        /// <summary>
        /// IPv6
        /// </summary>
        public string IPv6 { get; set; }

        /// <summary>
        /// SS标识
        /// </summary>
        public string SSId { get; set; }
    }
}
