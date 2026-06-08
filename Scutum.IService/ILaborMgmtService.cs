using System.Collections.Generic;
using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// 人员/产线排班与开结班服务
    /// </summary>
    public interface ILaborMgmtService
    {
        #region LineShiftSchedule

        void CreateLineShiftSchedule(LineShiftScheduleDto entity);

        void UpdateLineShiftSchedule(LineShiftScheduleDto entity);

        void DeleteLineShiftScheduleByID(int id);

        LineShiftScheduleDto GetLineShiftScheduleByID(int id);

        QueryResult<LineShiftScheduleDto> GetLineShiftScheduleList(QueryCondition queryCondition);

        List<EnumEntry<LineShiftRunStatus, int>> GetLineShiftRunStatusList();

        #endregion

        #region LineStartRecord

        int StartLine(LineStartRecordDto entity);

        void CreateLineStartRecord(LineStartRecordDto entity);

        void UpdateLineStartRecord(LineStartRecordDto entity);

        void DeleteLineStartRecordByID(int id);

        LineStartRecordDto GetLineStartRecordByID(int id);

        QueryResult<LineStartRecordDto> GetLineStartRecordList(QueryCondition queryCondition);

        LineStartRecordDto GetActiveLineStartByArea(int areaId, int workShiftId);

        #endregion

        #region LineEndRecord

        int EndLine(LineEndRecordDto entity);

        void CreateLineEndRecord(LineEndRecordDto entity);

        void UpdateLineEndRecord(LineEndRecordDto entity);

        void DeleteLineEndRecordByID(int id);

        LineEndRecordDto GetLineEndRecordByID(int id);

        QueryResult<LineEndRecordDto> GetLineEndRecordList(QueryCondition queryCondition);

        #endregion
    }
}
