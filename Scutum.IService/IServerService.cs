using System.Threading.Tasks;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    public interface IServerService
    {
        Task<NetworkInfoDto> GetNetWorkInfo();

        Task SetNetWorkInfo(NetworkInfoDto networkInfo);
    }
}
