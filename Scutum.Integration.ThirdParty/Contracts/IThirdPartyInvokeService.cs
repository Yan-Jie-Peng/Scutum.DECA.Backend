using Scutum.Integration.ThirdParty.Models;

namespace Scutum.Integration.ThirdParty.Contracts
{
    /// <summary>
    /// 第三方调用服务
    /// </summary>
    public interface IThirdPartyInvokeService
    {
        /// <summary>
        /// 依据调用者的名称
        /// </summary>
        /// <param name="callerFuncName"></param>
        /// <param name="jsonParams"></param>
        /// <returns></returns>
        Task<ThirdPartyInvokeResult> InvokeByCallerAsync(string callerFuncName,string jsonParams);
    }

}
