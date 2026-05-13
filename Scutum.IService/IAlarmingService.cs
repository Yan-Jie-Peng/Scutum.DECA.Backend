using Scutum.Core;
using Scutum.Data.Dtos;

namespace Scutum.IService
{
    /// <summary>
    /// Alarming Service
    /// </summary>
    public interface IAlarmingService
    {
        void CreateAlarm(AlarmDto entity);

        void UpdateAlarm(AlarmDto entity);

        void DeleteAlarmById(int id);

        AlarmDto GetAlarmById(int id);

        QueryResult<ParamAlarmSettingDto> GetParamAlarmSettingList(QueryCondition queryCondition);

        QueryResult<AndonAlarmSettingDto> GetAndonAlarmSettingList(QueryCondition queryCondition);

        QueryResult<AlarmStatusDto> GetNewestAlarmStatusList(QueryCondition queryCondition);

        QueryResult<AndonTypeDto> GetAndonTypeList(QueryCondition queryCondition);

        void TurnOnAndon(int alarmId);

        void TurnOffAndon(int alarmId);
    }
}
