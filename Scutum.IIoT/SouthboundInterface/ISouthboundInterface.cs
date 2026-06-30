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
        /// Tag Value Changed事件
        /// </summary>
        event Events.TagValueChangedEventHandler? OnTagChanged;
    }
}
