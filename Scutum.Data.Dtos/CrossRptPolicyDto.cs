using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class CrossRptPolicyDto
    {
        public int CrossRptPolicyId { get; set; }

        public int AlarmPolicyId { get; set; }

        public int UserId { get; set; }

        public string UserCode { get; set; }

        public string UserName { get; set; }
    }
}
