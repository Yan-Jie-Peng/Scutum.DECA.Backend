using System.Collections.Generic;

namespace Scutum.Integration.ThirdParty.Options
{
    /// <summary>
    /// 第三方集成配置（地址、认证等由配置注入，业务编排可硬编码在 DLL 内）
    /// </summary>
    public class ThirdPartyOptions
    {
        public string BaseUrl { get; set; } = string.Empty;

        public string AppKey { get; set; } = string.Empty;

        public string AppSecret { get; set; } = string.Empty;

        public int TimeoutSeconds { get; set; } = 30;

        public int RetryCount { get; set; } = 3;

        public string WriteApiBaseUrl { get; set; } = string.Empty;

        public string WriteApiToken { get; set; } = string.Empty;

        /// <summary>
        /// 是否启用基于 IActionFilter 的 Controller 触发（关闭后仅定时任务等显式调用生效）
        /// </summary>
        public bool ActionSyncEnabled { get; set; } = true;

        /// <summary>
        /// 注册需要触发 <see cref="Contracts.IThirdPartySyncService.SyncByApiAsync"/> 的 Controller/Action
        /// </summary>
        public List<ThirdPartyActionSyncTrigger> ActionSyncTriggers { get; set; } = new();
    }
}
