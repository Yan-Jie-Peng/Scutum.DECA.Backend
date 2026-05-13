using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class HaltExecPolicyDto
    {
        public int HaltExecPolicyId { get; set; }

        public int AlarmPolicyId { get; set; }

        public int TagId { get; set; }

        public string TagFullName { get; set; }

        public string TagValue { get; set; }
    }
}
