using System.Threading;
using System.Threading.Tasks;
using Scutum.Integration.ThirdParty.Models;

namespace Scutum.Integration.ThirdParty.Contracts
{
    /// <summary>
    /// 第三方同步统一入口
    /// </summary>
    public interface IThirdPartySyncService
    {
        Task<ThirdPartySyncResult> SyncByScheduleAsync(CancellationToken cancellationToken = default);

        Task<ThirdPartySyncResult> SyncByApiAsync(CancellationToken cancellationToken = default);
    }
}
