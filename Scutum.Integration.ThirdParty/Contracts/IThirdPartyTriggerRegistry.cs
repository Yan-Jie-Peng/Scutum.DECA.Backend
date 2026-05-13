namespace Scutum.Integration.ThirdParty.Contracts
{
    /// <summary>
    /// 判断 Controller Action 是否在第三方同步注册表中
    /// </summary>
    public interface IThirdPartyTriggerRegistry
    {
        /// <summary>
        /// 是否应在 Action 执行前触发 <see cref="IThirdPartySyncService.SyncByApiAsync"/>
        /// </summary>
        bool ShouldSyncBefore(string controllerName, string actionName);

        /// <summary>
        /// 是否应在 Action 执行后触发 <see cref="IThirdPartySyncService.SyncByApiAsync"/>
        /// </summary>
        bool ShouldSyncAfter(string controllerName, string actionName);
    }
}
