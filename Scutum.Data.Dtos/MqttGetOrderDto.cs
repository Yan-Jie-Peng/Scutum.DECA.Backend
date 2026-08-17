using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos
{
    public class MqttGetOrderDto
    {
        public List<string> GetOrder { get; set; } = new List<string>();
        public DateTime ts { get; set; }
    }
    public class MqttOrderStatusDto
    {
        public List<int> OrderStatus { get; set; } = new List<int>();
        public DateTime ts { get; set; }
    }
}
