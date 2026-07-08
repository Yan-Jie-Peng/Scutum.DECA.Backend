using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.Data.Dtos
{
    public class MqttGetOrderDto
    {
        public List<int> GetOrder { get; set; } = new List<int>();
        public DateTime ts { get; set; }
    }
}
