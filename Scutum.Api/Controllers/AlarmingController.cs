using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Scutum.Core;
using Scutum.Data.Dtos;
using Scutum.IService;

namespace Scutum.Api.Controllers
{
    /// <summary>
    /// 报警管理接口
    /// </summary>
    [ApiController]
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "Alarming")]
    public class AlarmingController : ControllerBase
    {
        private readonly IAlarmingService _Service;
         
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="service"></param>
        public AlarmingController(IAlarmingService service)
        {
            _Service = service; 
        }

        /// <summary>
        /// 创建
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult CreateAlarm(AlarmDto entity)
        {
            _Service.CreateAlarm(entity);
            //DataSupervisor.Instance.RestartAlarmMonitor();
            return ExecResult.Success();
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult UpdateAlarm(AlarmDto entity)
        {
            _Service.UpdateAlarm(entity);
            //DataSupervisor.Instance.RestartAlarmMonitor();
            return ExecResult.Success();
        }

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult DeleteAlarmById(int id)
        {
            _Service.DeleteAlarmById(id);
            //DataSupervisor.Instance.RestartAlarmMonitor();
            return ExecResult.Success();
        }

        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public ExecResult<AlarmDto> GetAlarmById(int id)
        {
            var result = _Service.GetAlarmById(id);
            return ExecResult.Success(result);
        }

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="queryCondition"></param>
        /// <returns></returns>
        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<ParamAlarmSettingDto>> GetParamAlarmSettingList(QueryCondition queryCondition)
        {
            var result = _Service.GetParamAlarmSettingList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<AndonAlarmSettingDto>> GetAndonAlarmSettingList(QueryCondition queryCondition)
        {
            var result = _Service.GetAndonAlarmSettingList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<AlarmStatusDto>> GetNewestAlarmStatusList(QueryCondition queryCondition)
        {
            var result = _Service.GetNewestAlarmStatusList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult<QueryResult<AndonTypeDto>> GetAndonTypeList(QueryCondition queryCondition)
        {
            var result = _Service.GetAndonTypeList(queryCondition);
            return ExecResult.Success(result);
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult TurnOffAndon(int alarmId)
        {
            _Service.TurnOffAndon(alarmId);
            //DataSupervisor.Instance.RestartAlarmMonitor();
            return ExecResult.Success();
        }

        [HttpPost]
        [AllowAnonymous]
        public ExecResult TurnOnAndon(int alarmId)
        {
            _Service.TurnOnAndon(alarmId);
            //DataSupervisor.Instance.RestartAlarmMonitor();
            return ExecResult.Success();
        }
    }
}
