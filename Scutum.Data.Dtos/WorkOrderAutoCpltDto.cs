using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class WorkOrderAutoCpltDto
    {

        public int WorkOrderId { get; set; }
        public DateTime LastestProductDateTime { get; set; }
        public DateTime? LastestCpltDateTime { get; set; }
        public decimal? CurrentCpltQty { get; set; }
        public DateTime CurrentDateTime { get; set; }
    }
}
