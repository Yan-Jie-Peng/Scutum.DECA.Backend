using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public class MqttGetOrderDto
    {
        public List<int> GetOrder { get; set; } = new List<int>();
        public DateTime ts { get; set; }
    }
}
