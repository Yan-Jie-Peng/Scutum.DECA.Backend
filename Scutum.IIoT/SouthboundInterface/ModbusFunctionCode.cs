using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Scutum.IIoT.SouthboundInterface
{
    internal static class ModbusFunctionCode
    {
        #region 功能码

        public const byte ReadCoil = 0x01; // 读取线圈状态  寄存器PLC地址 00001 - 09999
        public const byte ReadInputDiscrete = 0x02; // 读取 可输入的离散量  寄存器PLC地址 10001 - 19999
        public const byte ReadRegister = 0x03; // 读取 保持寄存器  40001 - 49999
        public const byte ReadInputRegister = 0x04; // 读取 可输入寄存器  30001 - 39999
        public const byte WriteSingleCoil = 0x05; // 写单个 线圈  00001 - 09999
        public const byte WriteSingleRegister = 0x06; // 写单个 保持寄存器  40001 - 49999
        public const byte WriteMultiCoil = 0x0F;  // 写多个 线圈  00001 - 09999
        public const byte WriteMultiRegister = 0x10; // 写多个 保持寄存器  40001 - 49999
        public const byte SelectSlave = 0x11; //  查询从站状态信息  (串口通信使用)

        #endregion

        #region 异常码

        public const byte FunctionCodeNotSupport = 0x01;// 非法功能码
        public const byte DataAddressNotSupport = 0x02;// 非法数据地址
        public const byte DataValueNotSupport = 0x03;// 非法数据值
        public const byte DeviceNotWork = 0x04;// 从站设备异常
        public const byte LongTimeResponse = 0x05;// 请求需要更长时间才能进行处理请求
        public const byte DeviceBusy = 0x06;// 设备繁忙
        public const byte OddEvenError = 0x08;// 奇偶性错误
        public const byte GatewayNotSupport = 0x0A;// 网关错误
        public const byte GatewayDeviceResponseTimeout = 0x0B;// 网关设备响应失败

        #endregion

        public static string GetDescriptionByErrorCode(byte code)
        {
            switch (code)
            {
                case FunctionCodeNotSupport:
                    return "FunctionCodeNotSupport";
                case DataAddressNotSupport:
                    return "DataAddressNotSupport";
                case DataValueNotSupport:
                    return "DataValueNotSupport";
                case DeviceNotWork:
                    return "DeviceNotWork";
                case LongTimeResponse:
                    return "LongTimeResponse";
                case DeviceBusy:
                    return "DeviceBusy";
                case OddEvenError:
                    return "OddEvenError";
                case GatewayNotSupport:
                    return "GatewayNotSupport";
                case GatewayDeviceResponseTimeout:
                    return "GatewayDeviceResponseTimeout";
                default:
                    return "UnknownError";
            }
        }
    }
}
