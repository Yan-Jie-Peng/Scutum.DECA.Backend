using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    public interface IScadaService
    {
        void CreateFrame(FrameDto entity);

        void UpdateFrame(FrameDto entity);

        void DeleteFrameById(int id);

        FrameDto GetFrameById(int id);

        QueryResult<FrameDto> GetFrameList(QueryCondition queryCondition);
    }
}
