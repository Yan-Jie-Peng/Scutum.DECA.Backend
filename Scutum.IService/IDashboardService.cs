using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    public interface IDashboardService
    {
        #region SubtitleType

        void CreateSubtitleType(SubtitleTypeDto entity);

        void UpdateSubtitleType(SubtitleTypeDto entity);

        void DeleteSubtitleTypeById(int id);

        SubtitleTypeDto GetSubtitleTypeById(int id);

        QueryResult<SubtitleTypeDto> GetSubtitleTypeList(QueryCondition queryCondition);

        #endregion

        #region Subtitle

        void CreateSubtitle(SubtitleDto entity);

        void UpdateSubtitle(SubtitleDto entity);

        void DeleteSubtitleById(int id);

        SubtitleDto GetSubtitleById(int id);

        QueryResult<SubtitleDto> GetSubtitleList(QueryCondition queryCondition);

        #endregion
    }
}
