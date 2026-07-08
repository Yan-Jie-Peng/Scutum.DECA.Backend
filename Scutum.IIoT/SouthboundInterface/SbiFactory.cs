using Microsoft.EntityFrameworkCore;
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
        /// 创建 Mqtt 客户端
        /// </summary>
        public static ISouthboundInterface CreateMqttClient(
            IDbContextFactory<ScutumContext> dbContextFactory,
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
                return new MqttClientSbi(dbContextFactory, ipAddress, port, topic, tags, userName, password);
            }
        }

        /// <summary>
        /// 创建内置 HMI 交互 Mqtt 客户端（连接本地 MqttServer，订阅设备上行主题）
        /// </summary>
        public static ISouthboundInterface CreateBuiltinHmiMqttClient(
            IDbContextFactory<ScutumContext> dbContextFactory,
            int port,
            string userName,
            string password)
        {
            return new MqttClientSbi(
                dbContextFactory,
                "127.0.0.1",
                port,
                "DECA/+/Publish/#",
                new List<Data.Dtos.TagDto>(),
                userName,
                password);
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
