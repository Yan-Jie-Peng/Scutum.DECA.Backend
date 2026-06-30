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
            if (vendorType == "LaoMa.Mqtt")
            {
                return new LaomaMqttClientSbi(ipAddress, port, topic, tags, userName, password);
            }
            else
            {
                return new MqttClientSbi(ipAddress, port, topic, tags, userName, password);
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

    }
}
