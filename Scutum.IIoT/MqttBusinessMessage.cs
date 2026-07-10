namespace Scutum.IIoT
{
    public enum MqttBusinessType
    {
        GetOrder = 1,
        StartWorkOrder = 2,
        CloseWorkOrder = 3,
    }

    /// <summary>
    /// MQTT 设备业务消息（GetOrder / OrderStatus），由订阅回调入队、MqttBusinessProcessor 消费。
    /// </summary>
    public class MqttBusinessMessage
    {
        public string EqCode { get; set; } = string.Empty;

        public MqttBusinessType BusinessType { get; set; }

        public DateTime ReceivedAt { get; set; }

        public int RetryCount { get; set; }
    }
}
