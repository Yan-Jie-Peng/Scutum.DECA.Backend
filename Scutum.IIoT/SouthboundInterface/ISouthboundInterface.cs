using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Scutum.Core;

namespace Scutum.IIoT.SouthboundInterface
{
    /// <summary>
    /// 数据南向绑定接口
    /// </summary>
    public interface ISouthboundInterface
    {
        /// <summary>
        /// 监听Tags
        /// </summary>
        List<Data.Dtos.TagDto> MonitoredTags { get; set; }

        /// <summary>
        /// 数据采集运行状态
        /// </summary>
        ServiceState CurrentState { get; }

        /// <summary>
        /// 启动数据监听
        /// </summary>
        Task StartMonitor();

        /// <summary>
        /// 关闭数据监听
        /// </summary>
        Task StopMonitor();

        /// <summary>
        /// 同步读取tag值，不管是否在监控列表中
        /// </summary>
        /// <param name="tag"></param>
        /// <returns></returns>
        Data.Dtos.TagDto Read(Data.Dtos.TagDto tag);

        /// <summary>
        /// 同步批量读取tag值，不管是否在监控列表中
        /// </summary>
        /// <param name="tags"></param>
        /// <returns></returns>
        List<Data.Dtos.TagDto> ReadList(List<Data.Dtos.TagDto> tags);

        /// <summary>
        /// 同步写入tag值，不管是否在监控列表中
        /// </summary>
        /// <param name="tag"></param>
        /// <returns></returns>
        bool Write(Data.Dtos.TagDto tag);

        /// <summary>
        /// 同步批量写入tag值，不管是否在监控列表中
        /// </summary>
        /// <param name="tags"></param>
        /// <returns></returns>
        bool WriteList(List<Data.Dtos.TagDto> tags);

        /// <summary>
        /// Tag Value Changed事件
        /// </summary>
        event Events.TagValueChangedEventHandler? OnTagChanged;
    }
}
