using Scutum.Data.Models;
using System.Collections.Generic;
using Scutum.IIoT.Helpers;

namespace Scutum.IIoT.SouthboundInterface
{
    /// <summary>
    /// 南向接口工厂
    /// 根据设备类型创建对应的南向接口实例
    /// </summary>
    public class SbiFactory
    {
        /// <summary>
        /// 创建南向接口（原有方法，保持向后兼容)
        /// </summary>
        /// <param name="sDeviceManufacturer">设备厂家</param>
        /// <param name="sDeviceModel">设备型号</param>
        /// <param name="sCommProtocol">通讯协议</param>
        /// <returns></returns>
        public ISouthboundInterface CreateSbi(string sDeviceManufacturer, string sDeviceModel, string sCommProtocol)
        {
            throw new NotImplementedException("请使用具体的 Create 方法");
        }

        /// <summary>
        /// 创建 Mqtt 客户端
        /// </summary>
        public static ISouthboundInterface CreateMqttClient(
            string vendorType,
            string ipAddress,
            int port,
            string topic,
            List<Data.Dtos.TagDto> tags,
            string userName,
            string password)
        {
            if (vendorType == "AdvanTech.Mqtt")
            {
                return new AdvantechMqttClientSbi(ipAddress, port, topic, tags, userName, password);
            }
            else if (vendorType == "LaoGou.Mqtt")
            {
                return new LaogouMqttClientSbi(ipAddress, port, topic, tags, userName, password);
            }
            else if (vendorType == "LaoMa.Mqtt")
            {
                return new LaomaMqttClientSbi(ipAddress, port, topic, tags, userName, password);
            }
            else if (vendorType == "LsXin.Mqtt")
            {
                return new LsxinMqttClientSbi(ipAddress, port, topic, tags, userName, password);
            }
            else
            {
                throw new ArgumentException($"不支持的 MQTT 厂商类型: {vendorType}", nameof(vendorType));
            }
        }

        /// <summary>
        /// 创建 ModbusTcp 客户端
        /// </summary>
        public static ISouthboundInterface CreateModbusTcpClient(
            string ipAddress,
            int port,
            List<Data.Dtos.TagDto> tags,
            int interval)
        {
            return new ModbusTcpSbi(ipAddress, port, tags, string.Empty, string.Empty, interval);
        }

        /// <summary>
        /// 创建 OpcUa 客户端
        /// </summary>
        public static ISouthboundInterface CreateOpcUaClient(
            string endpointUrl,
            string deviceName,
            string userName,
            string password,
            int interval)
        {
            return new OpcUaClientSbi(endpointUrl, deviceName, userName, password, interval);
        }
    }
}
