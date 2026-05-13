using Scutum.Core;

namespace Scutum.IIoT.NorthboundInterface
{
    /// <summary>
    /// 数据北向绑定接口
    /// </summary>
    public interface INorthboundInterface
    {
        /// <summary>
        /// 监听Tags
        /// </summary>
        List<Data.Dtos.TagDto> Tags { get; set; }

        /// <summary>
        /// 数据采集运行状态
        /// </summary>
        ServiceState CurrentState { get; }

        /// <summary>
        /// 数据采集启动时间
        /// </summary>
        DateTime StartDateTime { get; }

        /// <summary>
        /// 启动数采接口
        /// </summary>
        Task Startup();

        /// <summary>
        /// 关闭数采接口
        /// </summary>
        Task Shutdown();
    }
}
