using System;
using System.Linq;
using Microsoft.Extensions.Options;
using Scutum.Integration.ThirdParty.Contracts;
using Scutum.Integration.ThirdParty.Options;

namespace Scutum.Integration.ThirdParty.Services
{
    /// <summary>
    /// 根据 <see cref="ThirdPartyOptions.ActionSyncTriggers"/> 判断是否触发同步
    /// </summary>
    public class ThirdPartyTriggerRegistry : IThirdPartyTriggerRegistry
    {
        private readonly IOptionsMonitor<ThirdPartyOptions> _options;

        public ThirdPartyTriggerRegistry(IOptionsMonitor<ThirdPartyOptions> options)
        {
            _options = options;
        }

        public bool ShouldSyncBefore(string controllerName, string actionName)
        {
            return Matches(controllerName, actionName, ThirdPartySyncTiming.Before);
        }

        public bool ShouldSyncAfter(string controllerName, string actionName)
        {
            return Matches(controllerName, actionName, ThirdPartySyncTiming.After);
        }

        private bool Matches(string controllerName, string actionName, ThirdPartySyncTiming timing)
        {
            var opts = _options.CurrentValue;
            if (!opts.ActionSyncEnabled)
                return false;

            var c = NormalizeController(controllerName);
            var a = NormalizeAction(actionName);
            if (string.IsNullOrEmpty(c) || string.IsNullOrEmpty(a))
                return false;

            var triggers = opts.ActionSyncTriggers;
            if (triggers == null || triggers.Count == 0)
                return false;

            return triggers.Any(t =>
                t != null
                && string.Equals(NormalizeController(t.Controller), c, StringComparison.OrdinalIgnoreCase)
                && string.Equals(NormalizeAction(t.Action), a, StringComparison.OrdinalIgnoreCase)
                && t.Timing == timing);
        }

        private static string NormalizeController(string? name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return string.Empty;
            var n = name.Trim();
            if (n.EndsWith("Controller", StringComparison.OrdinalIgnoreCase) && n.Length > "Controller".Length)
                n = n[..^"Controller".Length];
            return n;
        }

        private static string NormalizeAction(string? name)
        {
            return string.IsNullOrWhiteSpace(name) ? string.Empty : name.Trim();
        }
    }
}
