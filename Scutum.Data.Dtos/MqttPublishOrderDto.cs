using System;

namespace Scutum.Data.Dtos;

/// <summary>
/// MQTT 工单下发载荷（字段可按设备协议扩展）
/// </summary>
public class MqttPublishOrderDto
{
    public int WorkOrderId { get; set; }

    public string WorkOrderNo { get; set; } = string.Empty;

    public string MfgOrderNo { get; set; } = string.Empty;

    public decimal Qty { get; set; }

    public DateTime PlanStartAt { get; set; }

    public DateTime PlanEndAt { get; set; }

    public string ProductCode { get; set; } = string.Empty;

    public string ProductName { get; set; } = string.Empty;
}
