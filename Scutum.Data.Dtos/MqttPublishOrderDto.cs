using System;
using System.Collections.Generic;

namespace Scutum.Data.Dtos;

/// <summary>
/// MQTT 工单下发载荷（字段可按设备协议扩展）
/// </summary>
public class MqttPublishOrderDto
{
    public List<string> ERPWorkOrderNo { get; set; } = new List<string>();
    public List<string> WorkOrderNo { get; set; } = new List<string>();
    public List<decimal> PlanQty { get; set; } = new List<decimal>();

    public List<string> DtStart { get; set; } = new List<string>();

    public List<string> DtEnd { get; set; } = new List<string>();

    public List<string> InventoryCode { get; set; } = new List<string>();

    public List<string> ProductName { get; set; } = new List<string>();

    public List<bool> GetOrder { get; set; } = new List<bool>();
    public string ts { get; set; }
}
