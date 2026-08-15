using Microsoft.EntityFrameworkCore;
using System.Linq;
using System;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.Data.Models;

namespace Scutum.IService
{
    /// <summary>
    /// 看板设定及看板的内容
    /// </summary>
    public interface IDashboardService
    {
        #region Dashboard

        void CreateDashboard(DashboardDto entity);

        void UpdateDashboard(DashboardDto entity);

        void DeleteDashboardById(int id);

        DashboardDto GetDashboardById(int id);

        QueryResult<DashboardDto> GetDashboardList(QueryCondition queryCondition);

        QueryResult<DashboardCardDto> GetDashboardCardList(QueryCondition queryCondition);

        #endregion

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
