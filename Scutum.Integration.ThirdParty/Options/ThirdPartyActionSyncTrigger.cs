namespace Scutum.Integration.ThirdParty.Options
{
    /// <summary>
    /// 将第三方 API 同步与指定 Controller Action 绑定
    /// </summary>
    public class ThirdPartyActionSyncTrigger
    {
        /// <summary>
        /// 路由中的 controller 名称（不含 Controller 后缀），如 OrderMgnt
        /// </summary>
        public string Controller { get; set; } = string.Empty;

        /// <summary>
        /// Action 方法名，如 CreateOrder
        /// </summary>
        public string Action { get; set; } = string.Empty;

        /// <summary>
        /// 在 Action 前或后触发
        /// </summary>
        public ThirdPartySyncTiming Timing { get; set; } = ThirdPartySyncTiming.After;
    }
}
